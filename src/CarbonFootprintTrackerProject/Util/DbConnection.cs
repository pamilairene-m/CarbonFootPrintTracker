using Microsoft.Data.SqlClient;
using System.Diagnostics.CodeAnalysis;

namespace CarbonFootprintTrackerProject.Util;
[ExcludeFromCodeCoverage]
public static class DbConnection
{
    public static SqlConnection CreateNewConnection()
    {
        string connStr = PropertyReader.GetConnectionString();
        return new SqlConnection(connStr);
    }
}