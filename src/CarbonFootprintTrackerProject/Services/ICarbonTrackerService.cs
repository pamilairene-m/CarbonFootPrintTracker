using CarbonFootprintTrackerProject.Entity;

namespace CarbonFootprintTrackerProject.Services;

public interface ICarbonTrackerService
{
    int AddFacility(Facility facility);
    List<Facility> GetAllFacilities();

    int AddActivityType(ActivityType activityType);
    List<ActivityType> GetAllActivityTypes();

    int AddEmissionFactor(EmissionFactor factor);
    List<EmissionFactor> GetAllEmissionFactors();

    ActivityRecord LogActivity(int facilityId, int activityTypeId, DateTime activityDate, decimal quantity, string enteredBy);
    List<ActivityRecord> GetAllActivityRecords();
    void SubmitActivity(int recordId);
    void VerifyActivity(int recordId, string verifierName);
    ActivityRecord GetVerifiedRecordForReport(int recordId);

    int AddReductionTarget(ReductionTarget target);
    List<ReductionTarget> GetAllReductionTargets();

    int CreateInitiative(Initiative initiative, List<int> facilityIds);
    List<Initiative> GetAllInitiatives();

    List<string> GetEmissionsPerFacilityPerQuarter();
    List<string> GetTargetProgressReport();
    List<string> GetTopFiveEmissionSources();
}