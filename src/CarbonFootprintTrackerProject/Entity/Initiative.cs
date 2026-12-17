using System.Diagnostics.CodeAnalysis;
namespace CarbonFootprintTrackerProject.Entity;
[ExcludeFromCodeCoverage]

public class Initiative
{
    private int _initiativeId;
    private string _initiativeName = string.Empty;
    private string _description = string.Empty;
    private DateTime _startDate;
    private DateTime? _endDate;
    private decimal _estimatedSavingKg;
    private string _status = "Planned";

    public Initiative() { }

    public Initiative(
        int initiativeId, string initiativeName, string description,
        DateTime startDate, DateTime? endDate, decimal estimatedSavingKg, string status)
    {
        _initiativeId = initiativeId;
        _initiativeName = initiativeName;
        _description = description;
        _startDate = startDate;
        _endDate = endDate;
        _estimatedSavingKg = estimatedSavingKg;
        _status = status;
    }

    public int InitiativeId { get => _initiativeId; set => _initiativeId = value; }
    public string InitiativeName { get => _initiativeName; set => _initiativeName = value; }
    public string Description { get => _description; set => _description = value; }
    public DateTime StartDate { get => _startDate; set => _startDate = value; }
    public DateTime? EndDate { get => _endDate; set => _endDate = value; }
    public decimal EstimatedSavingKg { get => _estimatedSavingKg; set => _estimatedSavingKg = value; }
    public string Status { get => _status; set => _status = value; }
}