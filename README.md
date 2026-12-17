# Carbon Footprint & ESG Reporting Tracker

A console-based enterprise application built with **C# (.NET 10)**, **Microsoft SQL Server**, and **NUnit** to track organizational greenhouse gas (GHG) emissions across facilities, enforce ESG data verification workflows, manage reduction targets, and generate verified sustainability reports.

## Table of Contents

- [Solution Architecture](#solution-architecture)
- [Tech Stack & Prerequisites](#tech-stack--prerequisites)
- [Database Setup (SQL Server)](#database-setup-sql-server)
- [Configuration](#configuration)
- [Business Rules & Lifecycle](#business-rules--lifecycle)
- [How to Build, Test & Run](#how-to-build-test--run)
- [Console Menu Overview](#console-menu-overview)
- [NUnit Test Results](#nunit-test-results)
- [ER Diagram & Sample Data](#er-diagram--sample-data)
- [Screenshots](#screenshots)
- [Assumptions](#assumptions)
- [AI Assistant Disclosure](#ai-assistant-disclosure)

## Solution Architecture

The project follows a clean, layered architecture with strict separation of concerns:

```text
CarbonFootprintTrackerProject/
├── CarbonFootprintTrackerProject.slnx
├── SQL/
│   ├── 01_schema.sql          # Database, tables, constraints, and foreign keys
│   ├── 02_sample_data.sql     # Seed data for facilities, activity types, factors, and records
│   └── 03_views.sql           # vw_VerifiedEmissions view for reporting
├── src/CarbonFootprintTrackerProject/
│   ├── Entity/                # Domain models (Facility, ActivityType, EmissionFactor, ActivityRecord, ReductionTarget, Initiative, InitiativeFacility)
│   ├── Exceptions/            # Custom domain exceptions (BR1–BR4 & validation)
│   ├── Util/                  # PropertyReader (JSON config) & DbConnection factory
│   ├── Dao/                   # ICarbonTrackerDao & CarbonTrackerDaoImpl (ADO.NET / SQL Server)
│   ├── Services/              # ICarbonTrackerService & CarbonTrackerServiceImpl (Business logic & rules)
│   ├── Main/                  # MainModule (Interactive Console UI)
│   ├── Program.cs             # Application entry point
│   └── appsettings.json       # SQL Server connection string
└── tests/CarbonFootprintTrackerProject.Tests/
    └── CarbonTrackerTests.cs  # NUnit unit test suite using an in-memory fake DAO
```

## Tech Stack & Prerequisites

* **Runtime / SDK:** .NET 10 (`net10.0`) *(compatible with .NET 11 SDK building `net10.0`)*
* **Database:** Microsoft SQL Server (local instance or SQL Server Express)
* **Data Access:** `Microsoft.Data.SqlClient` (v8.0.0)
* **Configuration:** `Microsoft.Extensions.Configuration.Json` (v10.0.*)
* **Testing:** NUnit (via `dotnet test`)

## Database Setup (SQL Server)

1. Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance (`localhost` or `.`) using **Windows Authentication**.
2. Execute the scripts in the `SQL/` folder **in exact order**:
   1. `SQL/01_schema.sql` — Creates `CarbonFootprintDB` and all 7 relational tables with constraints.
   2. `SQL/02_sample_data.sql` — Inserts sample facilities, activity types, emission factors, activity records, reduction targets, and initiatives.
   3. `SQL/03_views.sql` — Creates the `vw_VerifiedEmissions` view exposing only `Verified` records.
3. Refresh **Databases** in Object Explorer (`F5`) to confirm `CarbonFootprintDB` is created.

## Configuration

Update `src/CarbonFootprintTrackerProject/appsettings.json` if your SQL Server instance name or authentication mode differs:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CarbonFootprintDB;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

The project file is configured with `CopyToOutputDirectory="PreserveNewest"`, so `appsettings.json` is automatically copied to the build output directory.

## Business Rules & Lifecycle

### Record Lifecycle

`Draft` -> `Submitted` -> `Verified`

### Enforced Business Rules

| Rule | Description | Exception Thrown |
| :--- | :--- | :--- |
| **BR1** | Every logged activity must use the emission factor matching the **exact year** of the activity date. | `EmissionFactorNotFoundException` |
| **BR2** | Only **`Verified`** activity records may appear in ESG reports (enforced in both service layer and `vw_VerifiedEmissions`). | `UnverifiedEntryException` |
| **BR3** | A reduction target's **baseline year** must be strictly earlier than its **target year** (`BaselineYear < TargetYear`). | `InvalidTargetYearException` |
| **BR4** | The user who enters an activity record (`EnteredBy`) **cannot** verify the same record (`VerifierName`). | `SelfVerificationException` |

Additional validation rules ensure positive quantities/emission factors, valid lifecycle transitions, and atomic SQL transactions when creating initiatives linked to multiple facilities.

## How to Build, Test & Run

Run all commands from the solution root directory (`D:\CarbonFootprintTrackerProject`):

### 1. Build the Solution

```powershell
dotnet build
```

### 2. Run NUnit Unit Tests

```powershell
dotnet test
```

### 3. Launch the Console Application

```powershell
dotnet run --project src/CarbonFootprintTrackerProject
```

## Console Menu Overview

| Option | Action |
| :--- | :--- |
| **1–2** | Add / List Facilities |
| **3–4** | Add / List Activity Types (Scope 1, 2, 3) |
| **5–6** | Add / List Yearly Emission Factors |
| **7–8** | Log / List Activity Records (`Draft`) |
| **9** | Submit Activity Record (`Draft` -> `Submitted`) |
| **10** | Verify Activity Record (`Submitted` -> `Verified`, enforces **BR4**) |
| **11** | Add Reduction Target (enforces **BR3**) |
| **12** | Create Sustainability Initiative with Multiple Facilities (Transactional) |
| **13** | View ESG Reports: **R1** (Emissions/Facility/Quarter), **R2** (Target Progress), **R3** (Top 5 Emission Sources) |
| **0** | Exit |

## NUnit Test Results

All unit tests run fast and independently against an in-memory `FakeCarbonTrackerDao`:

```text
Test summary: total: 20, failed: 0, succeeded: 20, skipped: 0
```

Covered test cases (mapping to TC01–TC08):

- **TC01 (BR1):** Exact-year emission factor calculation and `EmissionFactorNotFoundException` when missing
- **TC02 (BR2):** Blocking `Draft` and `Submitted` records from reporting (`UnverifiedEntryException`)
- **TC03 (BR3):** Accepting valid target years and rejecting `baseline_year >= target_year` (`InvalidTargetYearException`)
- **TC04 (BR4):** Allowing independent verification and blocking self-verification (`SelfVerificationException`)
- **TC05 (Core Logic):** Accurate `CO2e` calculation (`Quantity * EmissionFactorUsed`) and valid/invalid lifecycle transitions (`Draft` -> `Submitted` -> `Verified`)
- **TC06 (Reports):** Verifying R1, R2, and R3 report methods return expected data from the DAO
- **TC07 (Exceptions):** Throwing `RecordNotFoundException` for non-existent Facility, ActivityType, or ActivityRecord IDs
- **TC08 (Validation):** Rejecting empty facility names, zero/negative quantities, non-positive emission factors, empty sources, and empty initiative facility lists

## ER Diagram & Sample Data

- **ER Diagram:** Generated in SQL Server Management Studio (SSMS) Database Diagrams covering all 7 tables (`Facilities`, `ActivityTypes`, `EmissionFactors`, `ActivityRecords`, `ReductionTargets`, `Initiatives`, and `InitiativeFacilities`), including primary keys, foreign keys, 1:N relationships, and the M:N junction table (`InitiativeFacilities`).
- **Database Sample Data Verified:**
  - `Facilities`: 5 rows
  - `ActivityTypes`: 5 rows
  - `EmissionFactors`: 10 rows
  - `ReductionTargets`: 5 rows
  - `Initiatives`: 5 rows
  - `InitiativeFacilities`: 8 rows
  - `ActivityRecords`: 15 rows

## Screenshots

### ER Diagram
![ER Diagram](docs/er-diagram.png)

### Code Coverage Report (87% Line / 76% Branch)
![Code Coverage Report](docs/coverage-report.png)

## Assumptions

1. **Emission Factor Granularity:** Emission factors are unique per `(activity_type_id, factor_year)` combination, and activity dates must match an exact factor year (no fallback to prior years).
2. **User Identity:** Actor names (`entered_by`, `verified_by`) are entered as plain strings in the console menu since authentication/login was not required by the case study.
3. **Reduction Target Progress (R2):** Verified emissions are matched against reduction targets where `activity_year = target_year`. Targets set for future years without verified activity records display `0.00 kg` verified emissions until records for that year are logged and verified.
4. **Monetary / Decimal Precision:** All emission quantities, factors, and `CO2e` calculations use `decimal` in C# and `DECIMAL` in T-SQL to avoid floating-point rounding errors.

## AI Assistant Disclosure

An AI assistant was used during development to assist with boilerplate code structuring, NUnit test case expansion (`TC06`–`TC08`), T-SQL verification queries, and `README.md` documentation formatting. All architecture decisions, database objects, business rules (`BR1`–`BR4`), and test results were executed, verified, and understood directly by the author.