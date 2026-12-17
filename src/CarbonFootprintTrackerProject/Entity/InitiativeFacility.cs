using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]

public class InitiativeFacility
{
    private int _initiativeId;
    private int _facilityId;
    private DateTime _assignedDate;

    public InitiativeFacility() { }

    public InitiativeFacility(int initiativeId, int facilityId, DateTime assignedDate)
    {
        _initiativeId = initiativeId;
        _facilityId = facilityId;
        _assignedDate = assignedDate;
    }

    public int InitiativeId { get => _initiativeId; set => _initiativeId = value; }
    public int FacilityId { get => _facilityId; set => _facilityId = value; }
    public DateTime AssignedDate { get => _assignedDate; set => _assignedDate = value; }
}