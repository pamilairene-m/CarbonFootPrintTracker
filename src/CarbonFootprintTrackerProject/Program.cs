using CarbonFootprintTrackerProject.Main;
using System.Diagnostics.CodeAnalysis;

namespace CarbonFootprintTrackerProject;

[ExcludeFromCodeCoverage]
public class Program
{
    public static void Main(string[] args)
    {
        var app = new MainModule();
        app.Run();
    }
}