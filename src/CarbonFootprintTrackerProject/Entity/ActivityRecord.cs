
using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]
public class ActivityRecord
{
    private int _recordId;
    private int _facilityId;
    private int _activityTypeId;
    private DateTime _activityDate;
    private decimal _quantity;
    private decimal _emissionFactorUsed;
    private decimal _co2eKg;
    private string _status = "Draft";
    private string _enteredBy = string.Empty;
    private string? _verifiedBy;
    private DateTime _createdAt;
    private DateTime? _verifiedAt;

    public ActivityRecord() { }

    public ActivityRecord(
        int recordId, int facilityId, int activityTypeId, DateTime activityDate,
        decimal quantity, decimal emissionFactorUsed, decimal co2eKg,
        string status, string enteredBy, string? verifiedBy,
        DateTime createdAt, DateTime? verifiedAt)
    {
        _recordId = recordId;
        _facilityId = facilityId;
        _activityTypeId = activityTypeId;
        _activityDate = activityDate;
        _quantity = quantity;
        _emissionFactorUsed = emissionFactorUsed;
        _co2eKg = co2eKg;
        _status = status;
        _enteredBy = enteredBy;
        _verifiedBy = verifiedBy;
        _createdAt = createdAt;
        _verifiedAt = verifiedAt;
    }

    public int RecordId { get => _recordId; set => _recordId = value; }
    public int FacilityId { get => _facilityId; set => _facilityId = value; }
    public int ActivityTypeId { get => _activityTypeId; set => _activityTypeId = value; }
    public DateTime ActivityDate { get => _activityDate; set => _activityDate = value; }
    public decimal Quantity { get => _quantity; set => _quantity = value; }
    public decimal EmissionFactorUsed { get => _emissionFactorUsed; set => _emissionFactorUsed = value; }
    public decimal Co2eKg { get => _co2eKg; set => _co2eKg = value; }
    public string Status { get => _status; set => _status = value; }
    public string EnteredBy { get => _enteredBy; set => _enteredBy = value; }
    public string? VerifiedBy { get => _verifiedBy; set => _verifiedBy = value; }
    public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }
    public DateTime? VerifiedAt { get => _verifiedAt; set => _verifiedAt = value; }
}