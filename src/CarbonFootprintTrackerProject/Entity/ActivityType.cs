using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]

public class ActivityType
{
    private int _activityTypeId;
    private string _typeName = string.Empty;
    private string _unit = string.Empty;
    private string _category = string.Empty;

    public ActivityType() { }

    public ActivityType(int activityTypeId, string typeName, string unit, string category)
    {
        _activityTypeId = activityTypeId;
        _typeName = typeName;
        _unit = unit;
        _category = category;
    }

    public int ActivityTypeId { get => _activityTypeId; set => _activityTypeId = value; }
    public string TypeName { get => _typeName; set => _typeName = value; }
    public string Unit { get => _unit; set => _unit = value; }
    public string Category { get => _category; set => _category = value; }
}