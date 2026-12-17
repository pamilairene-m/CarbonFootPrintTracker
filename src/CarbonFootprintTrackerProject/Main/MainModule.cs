/*
using CarbonFootprintTrackerProject.Entity;
using CarbonFootprintTrackerProject.Exceptions;
using CarbonFootprintTrackerProject.Services;
using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Main;

[ExcludeFromCodeCoverage]
public class MainModule
{
    private readonly ICarbonTrackerService _service;

    public MainModule(ICarbonTrackerService? service = null)
    {
        _service = service ?? new CarbonTrackerServiceImpl();
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Select an option: ");
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": AddFacility(); break;
                    case "2": ListFacilities(); break;
                    case "3": AddActivityType(); break;
                    case "4": ListActivityTypes(); break;
                    case "5": AddEmissionFactor(); break;
                    case "6": ListEmissionFactors(); break;
                    case "7": LogActivity(); break;
                    case "8": ListActivityRecords(); break;
                    case "9": SubmitActivity(); break;
                    case "10": VerifyActivity(); break;
                    case "11": AddReductionTarget(); break;
                    case "12": CreateInitiative(); break;
                    case "13": ShowReports(); break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Exiting Carbon Footprint & ESG Reporting Tracker.");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
            catch (CarbonTrackerException ex)
            {
                Console.WriteLine($"[Business Rule / Validation Error] {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("[Input Error] Please enter a valid number or date.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[System Error] {ex.Message}");
            }

            if (!exit)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("================================================");
        Console.WriteLine("   Carbon Footprint & ESG Reporting Tracker");
        Console.WriteLine("================================================");
        Console.WriteLine(" 1. Add Facility");
        Console.WriteLine(" 2. List Facilities");
        Console.WriteLine(" 3. Add Activity Type");
        Console.WriteLine(" 4. List Activity Types");
        Console.WriteLine(" 5. Add Emission Factor");
        Console.WriteLine(" 6. List Emission Factors");
        Console.WriteLine(" 7. Log Activity Record (Draft)");
        Console.WriteLine(" 8. List Activity Records");
        Console.WriteLine(" 9. Submit Activity Record (Draft -> Submitted)");
        Console.WriteLine("10. Verify Activity Record (Submitted -> Verified)");
        Console.WriteLine("11. Add Reduction Target");
        Console.WriteLine("12. Create Initiative (with Facilities)");
        Console.WriteLine("13. View ESG Reports (R1, R2, R3)");
        Console.WriteLine(" 0. Exit");
        Console.WriteLine("================================================");
    }

    private void AddFacility()
    {
        Console.Write("Facility Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Location: ");
        string location = Console.ReadLine() ?? "";
        Console.Write("Facility Type (e.g., Office, Plant, Warehouse): ");
        string type = Console.ReadLine() ?? "";

        int id = _service.AddFacility(new Facility { FacilityName = name, Location = location, FacilityType = type });
        Console.WriteLine($"Facility added successfully with ID: {id}");
    }

    private void ListFacilities()
    {
        var list = _service.GetAllFacilities();
        Console.WriteLine($"--- Facilities ({list.Count}) ---");
        foreach (var f in list)
            Console.WriteLine($"ID: {f.FacilityId} | {f.FacilityName} | {f.Location} | {f.FacilityType}");
    }

    private void AddActivityType()
    {
        Console.Write("Type Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Unit (e.g., kWh, Liter, km): ");
        string unit = Console.ReadLine() ?? "";
        Console.Write("Category (Scope 1 / Scope 2 / Scope 3): ");
        string category = Console.ReadLine() ?? "";

        int id = _service.AddActivityType(new ActivityType { TypeName = name, Unit = unit, Category = category });
        Console.WriteLine($"Activity Type added successfully with ID: {id}");
    }

    private void ListActivityTypes()
    {
        var list = _service.GetAllActivityTypes();
        Console.WriteLine($"--- Activity Types ({list.Count}) ---");
        foreach (var t in list)
            Console.WriteLine($"ID: {t.ActivityTypeId} | {t.TypeName} ({t.Unit}) | {t.Category}");
    }

    private void AddEmissionFactor()
    {
        Console.Write("Activity Type ID: ");
        int typeId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Factor Year (e.g., 2026): ");
        int year = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Factor Value (kg CO2e per unit): ");
        decimal value = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Source: ");
        string source = Console.ReadLine() ?? "";

        int id = _service.AddEmissionFactor(new EmissionFactor
        {
            ActivityTypeId = typeId, FactorYear = year, FactorValue = value, Source = source
        });
        Console.WriteLine($"Emission Factor added successfully with ID: {id}");
    }

    private void ListEmissionFactors()
    {
        var list = _service.GetAllEmissionFactors();
        Console.WriteLine($"--- Emission Factors ({list.Count}) ---");
        foreach (var ef in list)
            Console.WriteLine($"ID: {ef.FactorId} | TypeID: {ef.ActivityTypeId} | Year: {ef.FactorYear} | Value: {ef.FactorValue} | Source: {ef.Source}");
    }

    private void LogActivity()
    {
        Console.Write("Facility ID: ");
        int facId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Activity Type ID: ");
        int typeId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Activity Date (yyyy-MM-dd): ");
        DateTime date = DateTime.Parse(Console.ReadLine() ?? "");
        Console.Write("Quantity: ");
        decimal qty = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Entered By (username): ");
        string enteredBy = Console.ReadLine() ?? "";

        var record = _service.LogActivity(facId, typeId, date, qty, enteredBy);
        Console.WriteLine($"Activity logged! Record ID: {record.RecordId} | Factor Used: {record.EmissionFactorUsed} | CO2e: {record.Co2eKg:N4} kg | Status: {record.Status}");
    }

    private void ListActivityRecords()
    {
        var list = _service.GetAllActivityRecords();
        Console.WriteLine($"--- Activity Records ({list.Count}) ---");
        foreach (var r in list)
            Console.WriteLine($"ID: {r.RecordId} | Fac:{r.FacilityId} | Type:{r.ActivityTypeId} | {r.ActivityDate:yyyy-MM-dd} | Qty:{r.Quantity} | CO2e:{r.Co2eKg:N2} kg | {r.Status} | By:{r.EnteredBy} | Ver:{r.VerifiedBy ?? "-"}");
    }

    private void SubmitActivity()
    {
        Console.Write("Record ID to Submit: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        _service.SubmitActivity(id);
        Console.WriteLine($"Record {id} status updated to Submitted.");
    }

    private void VerifyActivity()
    {
        Console.Write("Record ID to Verify: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Verifier Username: ");
        string verifier = Console.ReadLine() ?? "";
        _service.VerifyActivity(id, verifier);
        Console.WriteLine($"Record {id} verified successfully by {verifier}.");
    }

    private void AddReductionTarget()
    {
        Console.Write("Activity Type ID: ");
        int typeId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Target Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Baseline Year: ");
        int baseYear = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Target Year: ");
        int targetYear = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Baseline CO2e (kg): ");
        decimal baseCo2e = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Target Reduction % (e.g., 20): ");
        decimal pct = decimal.Parse(Console.ReadLine() ?? "0");

        int id = _service.AddReductionTarget(new ReductionTarget
        {
            ActivityTypeId = typeId, TargetName = name, BaselineYear = baseYear,
            TargetYear = targetYear, BaselineCo2eKg = baseCo2e, TargetReductionPct = pct
        });
        Console.WriteLine($"Reduction Target added with ID: {id}");
    }

    private void CreateInitiative()
    {
        Console.Write("Initiative Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Description: ");
        string desc = Console.ReadLine() ?? "";
        Console.Write("Start Date (yyyy-MM-dd): ");
        DateTime start = DateTime.Parse(Console.ReadLine() ?? "");
        Console.Write("Estimated Saving (kg CO2e): ");
        decimal saving = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Facility IDs (comma-separated, e.g., 1,2): ");
        string rawIds = Console.ReadLine() ?? "";

        var facilityIds = rawIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToList();

        int id = _service.CreateInitiative(new Initiative
        {
            InitiativeName = name, Description = desc, StartDate = start,
            EstimatedSavingKg = saving, Status = "Planned"
        }, facilityIds);

        Console.WriteLine($"Initiative created with ID: {id} and linked to {facilityIds.Count} facility(s).");
    }

    private void ShowReports()
    {
        Console.WriteLine("=== R1: Emissions per Facility per Quarter ===");
        foreach (var row in _service.GetEmissionsPerFacilityPerQuarter())
            Console.WriteLine("  " + row);

        Console.WriteLine("\n=== R2: Reduction Target Progress ===");
        foreach (var row in _service.GetTargetProgressReport())
            Console.WriteLine("  " + row);

        Console.WriteLine("\n=== R3: Top 5 Emission Sources ===");
        foreach (var row in _service.GetTopFiveEmissionSources())
            Console.WriteLine("  " + row);
    }
}*/

using CarbonFootprintTrackerProject.Entity;
using CarbonFootprintTrackerProject.Exceptions;
using CarbonFootprintTrackerProject.Services;
using System.Diagnostics.CodeAnalysis;

namespace CarbonFootprintTrackerProject.Main;

[ExcludeFromCodeCoverage]
public class MainModule
{
    private readonly ICarbonTrackerService _service;

    public MainModule(ICarbonTrackerService? service = null)
    {
        _service = service ?? new CarbonTrackerServiceImpl();
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            PrintMenu();
            Console.Write("Select an option: ");
            string? choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": AddFacility(); break;
                    case "2": ListFacilities(); break;
                    case "3": AddActivityType(); break;
                    case "4": ListActivityTypes(); break;
                    case "5": AddEmissionFactor(); break;
                    case "6": ListEmissionFactors(); break;
                    case "7": LogActivity(); break;
                    case "8": ListActivityRecords(); break;
                    case "9": SubmitActivity(); break;
                    case "10": VerifyActivity(); break;
                    case "11": AddReductionTarget(); break;
                    case "12": CreateInitiative(); break;
                    case "13": ShowReports(); break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Exiting Carbon Footprint & ESG Reporting Tracker.");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
            catch (CarbonTrackerException ex)
            {
                Console.WriteLine($"[Business Rule / Validation Error] {ex.Message}");
            }
            catch (FormatException)
            {
                Console.WriteLine("[Input Error] Please enter a valid number or date.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[System Error] {ex.Message}");
            }

            if (!exit)
            {
                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    private static void PrintMenu()
    {
        Console.Clear();
        Console.WriteLine("================================================");
        Console.WriteLine("   Carbon Footprint & ESG Reporting Tracker");
        Console.WriteLine("================================================");
        Console.WriteLine(" 1. Add Facility");
        Console.WriteLine(" 2. List Facilities");
        Console.WriteLine(" 3. Add Activity Type");
        Console.WriteLine(" 4. List Activity Types");
        Console.WriteLine(" 5. Add Emission Factor");
        Console.WriteLine(" 6. List Emission Factors");
        Console.WriteLine(" 7. Log Activity Record (Draft)");
        Console.WriteLine(" 8. List Activity Records");
        Console.WriteLine(" 9. Submit Activity Record (Draft -> Submitted)");
        Console.WriteLine("10. Verify Activity Record (Submitted -> Verified)");
        Console.WriteLine("11. Add Reduction Target");
        Console.WriteLine("12. Create Initiative (with Facilities)");
        Console.WriteLine("13. View ESG Reports (R1, R2, R3)");
        Console.WriteLine(" 0. Exit");
        Console.WriteLine("================================================");
    }

    private void AddFacility()
    {
        Console.Write("Facility Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Location: ");
        string location = Console.ReadLine() ?? "";
        Console.Write("Facility Type (e.g., Office, Plant, Warehouse): ");
        string type = Console.ReadLine() ?? "";

        int id = _service.AddFacility(new Facility { FacilityName = name, Location = location, FacilityType = type });
        Console.WriteLine($"Facility added successfully with ID: {id}");
    }

    private void ListFacilities()
    {
        var list = _service.GetAllFacilities();
        Console.WriteLine($"--- Facilities ({list.Count}) ---");
        foreach (var f in list)
            Console.WriteLine($"ID: {f.FacilityId} | {f.FacilityName} | {f.Location} | {f.FacilityType}");
    }

    private void AddActivityType()
    {
        Console.Write("Type Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Unit (e.g., kWh, Liter, km): ");
        string unit = Console.ReadLine() ?? "";
        Console.Write("Category (Scope 1 / Scope 2 / Scope 3): ");
        string category = Console.ReadLine() ?? "";

        int id = _service.AddActivityType(new ActivityType { TypeName = name, Unit = unit, Category = category });
        Console.WriteLine($"Activity Type added successfully with ID: {id}");
    }

    private void ListActivityTypes()
    {
        var list = _service.GetAllActivityTypes();
        Console.WriteLine($"--- Activity Types ({list.Count}) ---");
        foreach (var t in list)
            Console.WriteLine($"ID: {t.ActivityTypeId} | {t.TypeName} ({t.Unit}) | {t.Category}");
    }

    private void AddEmissionFactor()
    {
        ListActivityTypes();
        Console.WriteLine();

        Console.Write("Activity Type ID: ");
        int typeId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Factor Year (e.g., 2026): ");
        int year = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Factor Value (kg CO2e per unit): ");
        decimal value = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Source: ");
        string source = Console.ReadLine() ?? "";

        int id = _service.AddEmissionFactor(new EmissionFactor
        {
            ActivityTypeId = typeId, FactorYear = year, FactorValue = value, Source = source
        });
        Console.WriteLine($"Emission Factor added successfully with ID: {id}");
    }

    private void ListEmissionFactors()
    {
        var list = _service.GetAllEmissionFactors();
        Console.WriteLine($"--- Emission Factors ({list.Count}) ---");
        foreach (var ef in list)
            Console.WriteLine($"ID: {ef.FactorId} | TypeID: {ef.ActivityTypeId} | Year: {ef.FactorYear} | Value: {ef.FactorValue} | Source: {ef.Source}");
    }

    private void LogActivity()
    {
        ListFacilities();
        Console.WriteLine();
        Console.Write("Facility ID: ");
        int facId = int.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine();
        ListActivityTypes();
        Console.WriteLine();
        Console.Write("Activity Type ID: ");
        int typeId = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Activity Date (yyyy-MM-dd): ");
        DateTime date = DateTime.Parse(Console.ReadLine() ?? "");
        Console.Write("Quantity: ");
        decimal qty = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Entered By (username): ");
        string enteredBy = Console.ReadLine() ?? "";

        var record = _service.LogActivity(facId, typeId, date, qty, enteredBy);
        Console.WriteLine($"Activity logged! Record ID: {record.RecordId} | Factor Used: {record.EmissionFactorUsed} | CO2e: {record.Co2eKg:N4} kg | Status: {record.Status}");
    }

    private void ListActivityRecords()
    {
        var list = _service.GetAllActivityRecords();
        Console.WriteLine($"--- Activity Records ({list.Count}) ---");
        foreach (var r in list)
            Console.WriteLine($"ID: {r.RecordId} | Fac:{r.FacilityId} | Type:{r.ActivityTypeId} | {r.ActivityDate:yyyy-MM-dd} | Qty:{r.Quantity} | CO2e:{r.Co2eKg:N2} kg | {r.Status} | By:{r.EnteredBy} | Ver:{r.VerifiedBy ?? "-"}");
    }

    private void SubmitActivity()
    {
        var draftRecords = _service.GetAllActivityRecords()
            .Where(r => r.Status.Equals("Draft", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (draftRecords.Count == 0)
        {
            Console.WriteLine("No Draft activity records found to submit.");
            return;
        }

        Console.WriteLine($"--- Draft Activity Records ({draftRecords.Count}) ---");
        foreach (var r in draftRecords)
            Console.WriteLine($"ID: {r.RecordId} | Fac:{r.FacilityId} | Type:{r.ActivityTypeId} | {r.ActivityDate:yyyy-MM-dd} | Qty:{r.Quantity} | By:{r.EnteredBy}");
        Console.WriteLine();

        Console.Write("Record ID to Submit: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        _service.SubmitActivity(id);
        Console.WriteLine($"Record {id} status updated to Submitted.");
    }

    private void VerifyActivity()
    {
        var submittedRecords = _service.GetAllActivityRecords()
            .Where(r => r.Status.Equals("Submitted", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (submittedRecords.Count == 0)
        {
            Console.WriteLine("No Submitted activity records found to verify.");
            return;
        }

        Console.WriteLine($"--- Submitted Activity Records ({submittedRecords.Count}) ---");
        foreach (var r in submittedRecords)
            Console.WriteLine($"ID: {r.RecordId} | Fac:{r.FacilityId} | Type:{r.ActivityTypeId} | {r.ActivityDate:yyyy-MM-dd} | Qty:{r.Quantity} | Entered By:{r.EnteredBy}");
        Console.WriteLine();

        Console.Write("Record ID to Verify: ");
        int id = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Verifier Username (must be different from Entered By): ");
        string verifier = Console.ReadLine() ?? "";
        _service.VerifyActivity(id, verifier);
        Console.WriteLine($"Record {id} verified successfully by {verifier}.");
    }

    private void AddReductionTarget()
    {
        ListActivityTypes();
        Console.WriteLine();

        Console.Write("Activity Type ID: ");
        int typeId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Target Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Baseline Year: ");
        int baseYear = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Target Year: ");
        int targetYear = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Baseline CO2e (kg): ");
        decimal baseCo2e = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Target Reduction % (e.g., 20): ");
        decimal pct = decimal.Parse(Console.ReadLine() ?? "0");

        int id = _service.AddReductionTarget(new ReductionTarget
        {
            ActivityTypeId = typeId, TargetName = name, BaselineYear = baseYear,
            TargetYear = targetYear, BaselineCo2eKg = baseCo2e, TargetReductionPct = pct
        });
        Console.WriteLine($"Reduction Target added with ID: {id}");
    }

    private void CreateInitiative()
    {
        Console.Write("Initiative Name: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Description: ");
        string desc = Console.ReadLine() ?? "";
        Console.Write("Start Date (yyyy-MM-dd): ");
        DateTime start = DateTime.Parse(Console.ReadLine() ?? "");
        Console.Write("Estimated Saving (kg CO2e): ");
        decimal saving = decimal.Parse(Console.ReadLine() ?? "0");

        Console.WriteLine();
        ListFacilities();
        Console.WriteLine();

        Console.Write("Facility IDs (comma-separated, e.g., 1,2): ");
        string rawIds = Console.ReadLine() ?? "";

        var facilityIds = rawIds
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(int.Parse)
            .ToList();

        int id = _service.CreateInitiative(new Initiative
        {
            InitiativeName = name, Description = desc, StartDate = start,
            EstimatedSavingKg = saving, Status = "Planned"
        }, facilityIds);

        Console.WriteLine($"Initiative created with ID: {id} and linked to {facilityIds.Count} facility(s).");
    }

    private void ShowReports()
    {
        Console.WriteLine("=== R1: Emissions per Facility per Quarter ===");
        foreach (var row in _service.GetEmissionsPerFacilityPerQuarter())
            Console.WriteLine("  " + row);

        Console.WriteLine("\n=== R2: Reduction Target Progress ===");
        foreach (var row in _service.GetTargetProgressReport())
            Console.WriteLine("  " + row);

        Console.WriteLine("\n=== R3: Top 5 Emission Sources ===");
        foreach (var row in _service.GetTopFiveEmissionSources())
            Console.WriteLine("  " + row);
    }
}