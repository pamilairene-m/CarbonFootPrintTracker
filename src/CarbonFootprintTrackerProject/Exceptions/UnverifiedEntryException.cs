namespace CarbonFootprintTrackerProject.Exceptions;

public class UnverifiedEntryException : CarbonTrackerException
{
    public UnverifiedEntryException(string message) : base(message) { }
}