namespace CarbonFootprintTrackerProject.Exceptions;

public class CarbonTrackerException : Exception
{
    public CarbonTrackerException() : base() { }
    public CarbonTrackerException(string message) : base(message) { }
    public CarbonTrackerException(string message, Exception innerException) : base(message, innerException) { }
}