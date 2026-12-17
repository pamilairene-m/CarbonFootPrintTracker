namespace CarbonFootprintTrackerProject.Exceptions;

public class RecordNotFoundException : CarbonTrackerException
{
    public RecordNotFoundException(string message) : base(message) { }
}