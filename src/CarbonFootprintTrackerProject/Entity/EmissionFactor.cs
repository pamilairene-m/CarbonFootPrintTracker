using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]

public class EmissionFactor
{
    private int _factorId;
    private int _activityTypeId;
    private int _factorYear;
    private decimal _factorValue;
    private string _source = string.Empty;

    public EmissionFactor() { }

    public EmissionFactor(int factorId, int activityTypeId, int factorYear, decimal factorValue, string source)
    {
        _factorId = factorId;
        _activityTypeId = activityTypeId;
        _factorYear = factorYear;
        _factorValue = factorValue;
        _source = source;
    }

    public int FactorId { get => _factorId; set => _factorId = value; }
    public int ActivityTypeId { get => _activityTypeId; set => _activityTypeId = value; }
    public int FactorYear { get => _factorYear; set => _factorYear = value; }
    public decimal FactorValue { get => _factorValue; set => _factorValue = value; }
    public string Source { get => _source; set => _source = value; }
}