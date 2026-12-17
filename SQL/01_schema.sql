CREATE DATABASE CarbonFootprintDB;
GO

USE CarbonFootprintDB;
GO

-- 1. Facilities (Master)
CREATE TABLE Facilities (
    facility_id    INT IDENTITY(1,1) PRIMARY KEY,
    facility_name  NVARCHAR(100) NOT NULL UNIQUE,
    location       NVARCHAR(150) NOT NULL,
    facility_type  NVARCHAR(50)  NOT NULL,
    created_at     DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

-- 2. ActivityTypes (Master)
CREATE TABLE ActivityTypes (
    activity_type_id INT IDENTITY(1,1) PRIMARY KEY,
    type_name        NVARCHAR(100) NOT NULL UNIQUE,
    unit             NVARCHAR(20)  NOT NULL,
    category         NVARCHAR(50)  NOT NULL -- e.g., Scope 1, Scope 2, Scope 3
);

-- 3. EmissionFactors (Master - unique per ActivityType + Year)
CREATE TABLE EmissionFactors (
    factor_id        INT IDENTITY(1,1) PRIMARY KEY,
    activity_type_id INT           NOT NULL,
    factor_year      INT           NOT NULL,
    factor_value     DECIMAL(18,6) NOT NULL CHECK (factor_value > 0),
    source           NVARCHAR(150) NOT NULL,
    CONSTRAINT FK_EmissionFactors_ActivityTypes
        FOREIGN KEY (activity_type_id) REFERENCES ActivityTypes(activity_type_id),
    CONSTRAINT UQ_EmissionFactors_TypeYear
        UNIQUE (activity_type_id, factor_year)
);

-- 4. ActivityRecords (Main Transaction Table)
CREATE TABLE ActivityRecords (
    record_id            INT IDENTITY(1,1) PRIMARY KEY,
    facility_id          INT           NOT NULL,
    activity_type_id     INT           NOT NULL,
    activity_date        DATE          NOT NULL,
    quantity             DECIMAL(18,4) NOT NULL CHECK (quantity > 0),
    emission_factor_used DECIMAL(18,6) NOT NULL,
    co2e_kg              DECIMAL(18,4) NOT NULL,
    status               NVARCHAR(20)  NOT NULL DEFAULT 'Draft'
                         CHECK (status IN ('Draft', 'Submitted', 'Verified')),
    entered_by           NVARCHAR(100) NOT NULL,
    verified_by          NVARCHAR(100) NULL,
    created_at           DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    verified_at          DATETIME2     NULL,
    CONSTRAINT FK_ActivityRecords_Facilities
        FOREIGN KEY (facility_id) REFERENCES Facilities(facility_id),
    CONSTRAINT FK_ActivityRecords_ActivityTypes
        FOREIGN KEY (activity_type_id) REFERENCES ActivityTypes(activity_type_id)
);

-- 5. ReductionTargets (Master)
CREATE TABLE ReductionTargets (
    target_id            INT IDENTITY(1,1) PRIMARY KEY,
    activity_type_id     INT           NOT NULL,
    target_name          NVARCHAR(150) NOT NULL UNIQUE,
    baseline_year        INT           NOT NULL,
    target_year          INT           NOT NULL,
    baseline_co2e_kg     DECIMAL(18,4) NOT NULL CHECK (baseline_co2e_kg > 0),
    target_reduction_pct DECIMAL(5,2)  NOT NULL CHECK (target_reduction_pct > 0 AND target_reduction_pct <= 100),
    CONSTRAINT FK_ReductionTargets_ActivityTypes
        FOREIGN KEY (activity_type_id) REFERENCES ActivityTypes(activity_type_id),
    CONSTRAINT CK_ReductionTargets_Years
        CHECK (baseline_year < target_year)
);

-- 6. Initiatives (Master)
CREATE TABLE Initiatives (
    initiative_id       INT IDENTITY(1,1) PRIMARY KEY,
    initiative_name     NVARCHAR(150) NOT NULL UNIQUE,
    description         NVARCHAR(500) NOT NULL,
    start_date          DATE          NOT NULL,
    end_date            DATE          NULL,
    estimated_saving_kg DECIMAL(18,4) NOT NULL DEFAULT 0 CHECK (estimated_saving_kg >= 0),
    status              NVARCHAR(30)  NOT NULL DEFAULT 'Planned'
                        CHECK (status IN ('Planned', 'Active', 'Completed'))
);

-- 7. InitiativeFacilities (Junction Table: M:N)
CREATE TABLE InitiativeFacilities (
    initiative_id INT  NOT NULL,
    facility_id   INT  NOT NULL,
    assigned_date DATE NOT NULL DEFAULT CAST(SYSDATETIME() AS DATE),
    CONSTRAINT PK_InitiativeFacilities PRIMARY KEY (initiative_id, facility_id),
    CONSTRAINT FK_IF_Initiatives FOREIGN KEY (initiative_id) REFERENCES Initiatives(initiative_id),
    CONSTRAINT FK_IF_Facilities  FOREIGN KEY (facility_id)   REFERENCES Facilities(facility_id)
);
GO

-- SQL View supporting R1, R2, R3 (enforces BR2: Verified only)
CREATE VIEW vw_VerifiedEmissions AS
SELECT
    ar.record_id,
    f.facility_id,
    f.facility_name,
    at.activity_type_id,
    at.type_name,
    at.category,
    at.unit,
    ar.activity_date,
    YEAR(ar.activity_date) AS activity_year,
    DATEPART(QUARTER, ar.activity_date) AS activity_quarter,
    ar.quantity,
    ar.emission_factor_used,
    ar.co2e_kg,
    ar.entered_by,
    ar.verified_by,
    ar.verified_at
FROM ActivityRecords ar
INNER JOIN Facilities f     ON ar.facility_id = f.facility_id
INNER JOIN ActivityTypes at ON ar.activity_type_id = at.activity_type_id
WHERE ar.status = 'Verified';
GO



USE CarbonFootprintDB;
GO

SELECT 'Facilities' AS TableName, COUNT(*) AS TotalRows FROM Facilities
UNION ALL
SELECT 'ActivityTypes', COUNT(*) FROM ActivityTypes
UNION ALL
SELECT 'EmissionFactors', COUNT(*) FROM EmissionFactors
UNION ALL
SELECT 'ReductionTargets', COUNT(*) FROM ReductionTargets
UNION ALL
SELECT 'Initiatives', COUNT(*) FROM Initiatives
UNION ALL
SELECT 'InitiativeFacilities', COUNT(*) FROM InitiativeFacilities
UNION ALL
SELECT 'ActivityRecords', COUNT(*) FROM ActivityRecords;
GO