namespace CarbonFootprintTrackerProject.Exceptions;

public class EmissionFactorNotFoundException : CarbonTrackerException
{
    public EmissionFactorNotFoundException(string message) : base(message) { }
}