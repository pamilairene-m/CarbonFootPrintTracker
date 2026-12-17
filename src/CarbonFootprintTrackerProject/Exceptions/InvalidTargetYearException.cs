namespace CarbonFootprintTrackerProject.Exceptions;

public class InvalidTargetYearException : CarbonTrackerException
{
    public InvalidTargetYearException(string message) : base(message) { }
}