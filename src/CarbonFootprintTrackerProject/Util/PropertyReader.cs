using Microsoft.Extensions.Configuration;
using System.Diagnostics.CodeAnalysis;

namespace CarbonFootprintTrackerProject.Util;
[ExcludeFromCodeCoverage]
public static class PropertyReader
{
    public static string GetConnectionString(string fileName = "appsettings.json", string key = "DefaultConnection")
    {
        IConfigurationRoot config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(fileName, optional: false, reloadOnChange: false)
            .Build();

        string? connectionString = config.GetConnectionString(key);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException($"Connection string '{key}' was not found in {fileName}.");
        }

        return connectionString;
    }
}