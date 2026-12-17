namespace CarbonFootprintTrackerProject.Exceptions;

public class SelfVerificationException : CarbonTrackerException
{
    public SelfVerificationException(string message) : base(message) { }
}