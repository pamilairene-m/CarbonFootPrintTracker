using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]

public class Facility
{
    private int _facilityId;
    private string _facilityName = string.Empty;
    private string _location = string.Empty;
    private string _facilityType = string.Empty;
    private DateTime _createdAt;

    public Facility() { }

    public Facility(int facilityId, string facilityName, string location, string facilityType, DateTime createdAt)
    {
        _facilityId = facilityId;
        _facilityName = facilityName;
        _location = location;
        _facilityType = facilityType;
        _createdAt = createdAt;
    }

    public int FacilityId { get => _facilityId; set => _facilityId = value; }
    public string FacilityName { get => _facilityName; set => _facilityName = value; }
    public string Location { get => _location; set => _location = value; }
    public string FacilityType { get => _facilityType; set => _facilityType = value; }
    public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }
}