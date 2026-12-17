using CarbonFootprintTrackerProject.Dao;
using CarbonFootprintTrackerProject.Entity;
using CarbonFootprintTrackerProject.Exceptions;

namespace CarbonFootprintTrackerProject.Services;

public class CarbonTrackerServiceImpl : ICarbonTrackerService
{
    private readonly ICarbonTrackerDao _dao;

    public CarbonTrackerServiceImpl(ICarbonTrackerDao? dao = null)
    {
        _dao = dao ?? new CarbonTrackerDaoImpl();
    }

    public int AddFacility(Facility facility)
    {
        if (string.IsNullOrWhiteSpace(facility.FacilityName) ||
            string.IsNullOrWhiteSpace(facility.Location) ||
            string.IsNullOrWhiteSpace(facility.FacilityType))
        {
            throw new CarbonTrackerException("Facility name, location, and type are required.");
        }

        return _dao.AddFacility(facility);
    }

    public List<Facility> GetAllFacilities() => _dao.GetAllFacilities();

    public int AddActivityType(ActivityType activityType)
    {
        if (string.IsNullOrWhiteSpace(activityType.TypeName) ||
            string.IsNullOrWhiteSpace(activityType.Unit) ||
            string.IsNullOrWhiteSpace(activityType.Category))
        {
            throw new CarbonTrackerException("Activity type name, unit, and category are required.");
        }

        return _dao.AddActivityType(activityType);
    }

    public List<ActivityType> GetAllActivityTypes() => _dao.GetAllActivityTypes();

    public int AddEmissionFactor(EmissionFactor factor)
    {
        if (_dao.GetActivityTypeById(factor.ActivityTypeId) == null)
            throw new RecordNotFoundException($"Activity type ID {factor.ActivityTypeId} not found.");

        if (factor.FactorValue <= 0)
            throw new CarbonTrackerException("Emission factor value must be greater than zero.");

        if (string.IsNullOrWhiteSpace(factor.Source))
            throw new CarbonTrackerException("Emission factor source is required.");

        return _dao.AddEmissionFactor(factor);
    }

    public List<EmissionFactor> GetAllEmissionFactors() => _dao.GetAllEmissionFactors();

    public ActivityRecord LogActivity(int facilityId, int activityTypeId, DateTime activityDate, decimal quantity, string enteredBy)
    {
        if (_dao.GetFacilityById(facilityId) == null)
            throw new RecordNotFoundException($"Facility ID {facilityId} not found.");

        if (_dao.GetActivityTypeById(activityTypeId) == null)
            throw new RecordNotFoundException($"Activity type ID {activityTypeId} not found.");

        if (quantity <= 0)
            throw new CarbonTrackerException("Activity quantity must be greater than zero.");

        if (string.IsNullOrWhiteSpace(enteredBy))
            throw new CarbonTrackerException("Entered by username is required.");

        int year = activityDate.Year;
        EmissionFactor? factor = _dao.GetEmissionFactorByTypeAndYear(activityTypeId, year);
        if (factor == null)
        {
            throw new EmissionFactorNotFoundException(
                $"BR1 violation: No emission factor found for ActivityType ID {activityTypeId} in year {year}.");
        }

        decimal co2eKg = Math.Round(quantity * factor.FactorValue, 4);

        var record = new ActivityRecord
        {
            FacilityId = facilityId,
            ActivityTypeId = activityTypeId,
            ActivityDate = activityDate,
            Quantity = quantity,
            EmissionFactorUsed = factor.FactorValue,
            Co2eKg = co2eKg,
            Status = "Draft",
            EnteredBy = enteredBy.Trim(),
            CreatedAt = DateTime.Now
        };

        record.RecordId = _dao.AddActivityRecord(record);
        return record;
    }

    public List<ActivityRecord> GetAllActivityRecords() => _dao.GetAllActivityRecords();

    public void SubmitActivity(int recordId)
    {
        ActivityRecord? record = _dao.GetActivityRecordById(recordId)
            ?? throw new RecordNotFoundException($"Activity record ID {recordId} not found.");

        if (!string.Equals(record.Status, "Draft", StringComparison.OrdinalIgnoreCase))
            throw new CarbonTrackerException($"Only Draft records can be submitted. Current status: {record.Status}.");

        _dao.UpdateActivityRecordStatus(recordId, "Submitted", null, null);
    }

    public void VerifyActivity(int recordId, string verifierName)
    {
        if (string.IsNullOrWhiteSpace(verifierName))
            throw new CarbonTrackerException("Verifier name is required.");

        ActivityRecord? record = _dao.GetActivityRecordById(recordId)
            ?? throw new RecordNotFoundException($"Activity record ID {recordId} not found.");

        if (!string.Equals(record.Status, "Submitted", StringComparison.OrdinalIgnoreCase))
            throw new CarbonTrackerException($"Only Submitted records can be verified. Current status: {record.Status}.");

        if (string.Equals(record.EnteredBy.Trim(), verifierName.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new SelfVerificationException(
                $"BR4 violation: '{verifierName}' entered record {recordId} and cannot verify it.");
        }

        _dao.UpdateActivityRecordStatus(recordId, "Verified", verifierName.Trim(), DateTime.Now);
    }

    public ActivityRecord GetVerifiedRecordForReport(int recordId)
    {
        ActivityRecord? record = _dao.GetActivityRecordById(recordId)
            ?? throw new RecordNotFoundException($"Activity record ID {recordId} not found.");

        if (!string.Equals(record.Status, "Verified", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnverifiedEntryException(
                $"BR2 violation: Record {recordId} is '{record.Status}' and cannot appear in reports until Verified.");
        }

        return record;
    }

    public int AddReductionTarget(ReductionTarget target)
    {
        if (_dao.GetActivityTypeById(target.ActivityTypeId) == null)
            throw new RecordNotFoundException($"Activity type ID {target.ActivityTypeId} not found.");

        if (string.IsNullOrWhiteSpace(target.TargetName))
            throw new CarbonTrackerException("Target name is required.");

        if (target.BaselineYear >= target.TargetYear)
        {
            throw new InvalidTargetYearException(
                $"BR3 violation: Baseline year ({target.BaselineYear}) must be earlier than target year ({target.TargetYear}).");
        }

        if (target.BaselineCo2eKg <= 0 || target.TargetReductionPct <= 0 || target.TargetReductionPct > 100)
            throw new CarbonTrackerException("Baseline CO2e must be positive and reduction percentage must be between 0 and 100.");

        return _dao.AddReductionTarget(target);
    }

    public List<ReductionTarget> GetAllReductionTargets() => _dao.GetAllReductionTargets();

    public int CreateInitiative(Initiative initiative, List<int> facilityIds)
    {
        if (string.IsNullOrWhiteSpace(initiative.InitiativeName))
            throw new CarbonTrackerException("Initiative name is required.");

        if (facilityIds == null || facilityIds.Count == 0)
            throw new CarbonTrackerException("At least one facility must be linked to the initiative.");

        foreach (int facId in facilityIds)
        {
            if (_dao.GetFacilityById(facId) == null)
                throw new RecordNotFoundException($"Facility ID {facId} not found.");
        }

        return _dao.AddInitiativeWithFacilities(initiative, facilityIds);
    }

    public List<Initiative> GetAllInitiatives() => _dao.GetAllInitiatives();

    public List<string> GetEmissionsPerFacilityPerQuarter() => _dao.GetEmissionsPerFacilityPerQuarter();
    public List<string> GetTargetProgressReport() => _dao.GetTargetProgressReport();
    public List<string> GetTopFiveEmissionSources() => _dao.GetTopFiveEmissionSources();
}