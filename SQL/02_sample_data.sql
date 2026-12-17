USE CarbonFootprintDB;
GO

-- Facilities (5 rows)
INSERT INTO Facilities (facility_name, location, facility_type) VALUES
('Chennai Tech Park',     'Chennai, TN',      'Office'),
('Coimbatore Plant A',    'Coimbatore, TN',   'Manufacturing'),
('Bengaluru Data Center', 'Bengaluru, KA',    'Data Center'),
('Pune Logistics Hub',    'Pune, MH',         'Warehouse'),
('Hyderabad Campus',      'Hyderabad, TS',    'Office');

-- ActivityTypes (5 rows)
INSERT INTO ActivityTypes (type_name, unit, category) VALUES
('Grid Electricity',  'kWh',   'Scope 2'),
('Diesel Generator',  'L',     'Scope 1'),
('Natural Gas',       'm3',    'Scope 1'),
('Business Flights',  'km',    'Scope 3'),
('Refrigerant Leak',  'kg',    'Scope 1');

-- EmissionFactors (10 rows: 2024 & 2025 for each type)
INSERT INTO EmissionFactors (activity_type_id, factor_year, factor_value, source) VALUES
(1, 2024, 0.716000, 'CEA Grid Baseline 2024'),
(1, 2025, 0.680000, 'CEA Grid Baseline 2025'),
(2, 2024, 2.680000, 'GHG Protocol 2024'),
(2, 2025, 2.680000, 'GHG Protocol 2025'),
(3, 2024, 2.020000, 'IPCC 2024'),
(3, 2025, 2.000000, 'IPCC 2025'),
(4, 2024, 0.158000, 'DEFRA 2024'),
(4, 2025, 0.150000, 'DEFRA 2025'),
(5, 2024, 1430.000000, 'IPCC AR5 2024'),
(5, 2025, 1430.000000, 'IPCC AR5 2025');

-- ReductionTargets (5 rows)
INSERT INTO ReductionTargets (activity_type_id, target_name, baseline_year, target_year, baseline_co2e_kg, target_reduction_pct) VALUES
(1, 'Cut Grid Electricity 20%', 2024, 2026, 25000.0000, 20.00),
(2, 'Reduce Diesel Backup 30%', 2024, 2026, 10000.0000, 30.00),
(3, 'Lower Natural Gas 15%',    2024, 2027,  5000.0000, 15.00),
(4, 'Trim Flight Emissions 25%',2024, 2026,  3000.0000, 25.00),
(5, 'Zero Refrigerant Leaks',   2024, 2028,  4000.0000, 50.00);

-- Initiatives (5 rows)
INSERT INTO Initiatives (initiative_name, description, start_date, end_date, estimated_saving_kg, status) VALUES
('Rooftop Solar Phase 1',  'Install 200kW solar panels',             '2025-01-10', '2025-12-31', 12000.0000, 'Active'),
('LED Retrofit Program',   'Replace fluorescent lighting with LEDs', '2025-02-01', '2025-08-30',  3500.0000, 'Completed'),
('EV Fleet Transition',    'Replace diesel vans with EVs',           '2025-03-15', '2026-06-30',  6000.0000, 'Active'),
('Smart HVAC Controls',    'Deploy automated thermostat scheduling', '2025-04-01', NULL,          4200.0000, 'Planned'),
('Virtual-First Travel',   'Replace short-haul flights with calls',  '2025-01-01', '2025-12-31',  1800.0000, 'Active');

-- InitiativeFacilities (Junction table)
INSERT INTO InitiativeFacilities (initiative_id, facility_id, assigned_date) VALUES
(1, 1, '2025-01-10'),
(1, 2, '2025-01-15'),
(2, 1, '2025-02-01'),
(2, 5, '2025-02-05'),
(3, 4, '2025-03-15'),
(4, 3, '2025-04-01'),
(5, 1, '2025-01-01'),
(5, 5, '2025-01-01');

-- ActivityRecords (15 rows: mix of Verified, Submitted, Draft)
INSERT INTO ActivityRecords (facility_id, activity_type_id, activity_date, quantity, emission_factor_used, co2e_kg, status, entered_by, verified_by, verified_at) VALUES
(1, 1, '2024-02-15', 10000, 0.716000, 7160.0000, 'Verified',  'clerk_anita', 'verifier_raj', '2024-02-20'),
(1, 1, '2025-02-15', 10000, 0.680000, 6800.0000, 'Verified',  'clerk_anita', 'verifier_raj', '2025-02-20'),
(2, 1, '2025-01-20', 12000, 0.680000, 8160.0000, 'Verified',  'clerk_anita', 'verifier_raj', '2025-01-25'),
(2, 2, '2025-03-10',  1500, 2.680000, 4020.0000, 'Verified',  'clerk_karthik', 'verifier_raj', '2025-03-12'),
(3, 1, '2025-04-05', 18000, 0.680000, 12240.0000,'Verified',  'clerk_anita', 'verifier_maya', '2025-04-08'),
(3, 5, '2025-05-12',     2, 1430.000000, 2860.0000, 'Verified','clerk_karthik', 'verifier_maya', '2025-05-15'),
(4, 2, '2025-02-28',  2000, 2.680000, 5360.0000, 'Verified',  'clerk_karthik', 'verifier_raj', '2025-03-03'),
(4, 3, '2025-03-18',   800, 2.000000, 1600.0000, 'Verified',  'clerk_anita', 'verifier_maya', '2025-03-22'),
(5, 1, '2025-01-30',  8000, 0.680000, 5440.0000, 'Verified',  'clerk_anita', 'verifier_raj', '2025-02-02'),
(5, 4, '2025-04-20',  5000, 0.150000,  750.0000, 'Verified',  'clerk_karthik', 'verifier_maya', '2025-04-24'),
(1, 4, '2025-05-01',  4000, 0.150000,  600.0000, 'Verified',  'clerk_anita', 'verifier_raj', '2025-05-03'),
(2, 3, '2025-06-10',  1000, 2.000000, 2000.0000, 'Verified',  'clerk_karthik', 'verifier_maya', '2025-06-12'),
(3, 2, '2025-06-15',   500, 2.680000, 1340.0000, 'Submitted', 'clerk_anita', NULL, NULL),
(4, 1, '2025-06-20',  5000, 0.680000, 3400.0000, 'Draft',     'clerk_karthik', NULL, NULL),
(5, 2, '2025-06-25',   300, 2.680000,  804.0000, 'Submitted', 'clerk_anita', NULL, NULL);
GO