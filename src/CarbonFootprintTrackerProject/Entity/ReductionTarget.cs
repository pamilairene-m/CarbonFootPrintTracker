using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]

public class ReductionTarget
{
    private int _targetId;
    private int _activityTypeId;
    private string _targetName = string.Empty;
    private int _baselineYear;
    private int _targetYear;
    private decimal _baselineCo2eKg;
    private decimal _targetReductionPct;

    public ReductionTarget() { }

    public ReductionTarget(
        int targetId, int activityTypeId, string targetName,
        int baselineYear, int targetYear, decimal baselineCo2eKg, decimal targetReductionPct)
    {
        _targetId = targetId;
        _activityTypeId = activityTypeId;
        _targetName = targetName;
        _baselineYear = baselineYear;
        _targetYear = targetYear;
        _baselineCo2eKg = baselineCo2eKg;
        _targetReductionPct = targetReductionPct;
    }

    public int TargetId { get => _targetId; set => _targetId = value; }
    public int ActivityTypeId { get => _activityTypeId; set => _activityTypeId = value; }
    public string TargetName { get => _targetName; set => _targetName = value; }
    public int BaselineYear { get => _baselineYear; set => _baselineYear = value; }
    public int TargetYear { get => _targetYear; set => _targetYear = value; }
    public decimal BaselineCo2eKg { get => _baselineCo2eKg; set => _baselineCo2eKg = value; }
    public decimal TargetReductionPct { get => _targetReductionPct; set => _targetReductionPct = value; }
}