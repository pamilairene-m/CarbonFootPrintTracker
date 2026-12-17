using CarbonFootprintTrackerProject.Entity;


namespace CarbonFootprintTrackerProject.Dao;

public interface ICarbonTrackerDao
{
    int AddFacility(Facility facility);
    List<Facility> GetAllFacilities();
    Facility? GetFacilityById(int facilityId);

    int AddActivityType(ActivityType activityType);
    List<ActivityType> GetAllActivityTypes();
    ActivityType? GetActivityTypeById(int activityTypeId);

    int AddEmissionFactor(EmissionFactor factor);
    List<EmissionFactor> GetAllEmissionFactors();
    EmissionFactor? GetEmissionFactorByTypeAndYear(int activityTypeId, int year);

    int AddActivityRecord(ActivityRecord record);
    List<ActivityRecord> GetAllActivityRecords();
    ActivityRecord? GetActivityRecordById(int recordId);
    bool UpdateActivityRecordStatus(int recordId, string status, string? verifiedBy, DateTime? verifiedAt);

    int AddReductionTarget(ReductionTarget target);
    List<ReductionTarget> GetAllReductionTargets();

    int AddInitiativeWithFacilities(Initiative initiative, List<int> facilityIds);
    List<Initiative> GetAllInitiatives();

    List<string> GetEmissionsPerFacilityPerQuarter();
    List<string> GetTargetProgressReport();
    List<string> GetTopFiveEmissionSources();
}