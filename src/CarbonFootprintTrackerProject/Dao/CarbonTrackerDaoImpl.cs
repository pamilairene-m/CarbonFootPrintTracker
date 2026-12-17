using Microsoft.Data.SqlClient;
using CarbonFootprintTrackerProject.Entity;
using CarbonFootprintTrackerProject.Util;
using System.Diagnostics.CodeAnalysis;

namespace CarbonFootprintTrackerProject.Dao;
[ExcludeFromCodeCoverage]
public class CarbonTrackerDaoImpl : ICarbonTrackerDao
{
    public int AddFacility(Facility facility)
    {
        const string sql = @"
            INSERT INTO Facilities (facility_name, location, facility_type)
            OUTPUT INSERTED.facility_id
            VALUES (@name, @location, @type);";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@name", facility.FacilityName);
        cmd.Parameters.AddWithValue("@location", facility.Location);
        cmd.Parameters.AddWithValue("@type", facility.FacilityType);

        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<Facility> GetAllFacilities()
    {
        var list = new List<Facility>();
        const string sql = "SELECT facility_id, facility_name, location, facility_type, created_at FROM Facilities ORDER BY facility_id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Facility(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetDateTime(4)));
        }
        return list;
    }

    public Facility? GetFacilityById(int facilityId)
    {
        const string sql = "SELECT facility_id, facility_name, location, facility_type, created_at FROM Facilities WHERE facility_id = @id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@id", facilityId);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new Facility(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetDateTime(4));
    }

    public int AddActivityType(ActivityType activityType)
    {
        const string sql = @"
            INSERT INTO ActivityTypes (type_name, unit, category)
            OUTPUT INSERTED.activity_type_id
            VALUES (@name, @unit, @category);";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@name", activityType.TypeName);
        cmd.Parameters.AddWithValue("@unit", activityType.Unit);
        cmd.Parameters.AddWithValue("@category", activityType.Category);

        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<ActivityType> GetAllActivityTypes()
    {
        var list = new List<ActivityType>();
        const string sql = "SELECT activity_type_id, type_name, unit, category FROM ActivityTypes ORDER BY activity_type_id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new ActivityType(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3)));
        }
        return list;
    }

    public ActivityType? GetActivityTypeById(int activityTypeId)
    {
        const string sql = "SELECT activity_type_id, type_name, unit, category FROM ActivityTypes WHERE activity_type_id = @id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@id", activityTypeId);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new ActivityType(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));
    }

    public int AddEmissionFactor(EmissionFactor factor)
    {
        const string sql = @"
            INSERT INTO EmissionFactors (activity_type_id, factor_year, factor_value, source)
            OUTPUT INSERTED.factor_id
            VALUES (@typeId, @year, @value, @source);";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@typeId", factor.ActivityTypeId);
        cmd.Parameters.AddWithValue("@year", factor.FactorYear);
        cmd.Parameters.AddWithValue("@value", factor.FactorValue);
        cmd.Parameters.AddWithValue("@source", factor.Source);

        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<EmissionFactor> GetAllEmissionFactors()
    {
        var list = new List<EmissionFactor>();
        const string sql = "SELECT factor_id, activity_type_id, factor_year, factor_value, source FROM EmissionFactors ORDER BY activity_type_id, factor_year;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new EmissionFactor(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetDecimal(3), r.GetString(4)));
        }
        return list;
    }

    public EmissionFactor? GetEmissionFactorByTypeAndYear(int activityTypeId, int year)
    {
        const string sql = @"
            SELECT factor_id, activity_type_id, factor_year, factor_value, source
            FROM EmissionFactors
            WHERE activity_type_id = @typeId AND factor_year = @year;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@typeId", activityTypeId);
        cmd.Parameters.AddWithValue("@year", year);

        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        if (!r.Read()) return null;

        return new EmissionFactor(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetDecimal(3), r.GetString(4));
    }

    public int AddActivityRecord(ActivityRecord record)
    {
        const string sql = @"
            INSERT INTO ActivityRecords
                (facility_id, activity_type_id, activity_date, quantity, emission_factor_used, co2e_kg, status, entered_by)
            OUTPUT INSERTED.record_id
            VALUES
                (@facilityId, @typeId, @date, @quantity, @factorUsed, @co2e, @status, @enteredBy);";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@facilityId", record.FacilityId);
        cmd.Parameters.AddWithValue("@typeId", record.ActivityTypeId);
        cmd.Parameters.AddWithValue("@date", record.ActivityDate.Date);
        cmd.Parameters.AddWithValue("@quantity", record.Quantity);
        cmd.Parameters.AddWithValue("@factorUsed", record.EmissionFactorUsed);
        cmd.Parameters.AddWithValue("@co2e", record.Co2eKg);
        cmd.Parameters.AddWithValue("@status", record.Status);
        cmd.Parameters.AddWithValue("@enteredBy", record.EnteredBy);

        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<ActivityRecord> GetAllActivityRecords()
    {
        var list = new List<ActivityRecord>();
        const string sql = @"
            SELECT record_id, facility_id, activity_type_id, activity_date, quantity,
                   emission_factor_used, co2e_kg, status, entered_by, verified_by, created_at, verified_at
            FROM ActivityRecords
            ORDER BY record_id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(MapActivityRecord(r));
        }
        return list;
    }

    public ActivityRecord? GetActivityRecordById(int recordId)
    {
        const string sql = @"
            SELECT record_id, facility_id, activity_type_id, activity_date, quantity,
                   emission_factor_used, co2e_kg, status, entered_by, verified_by, created_at, verified_at
            FROM ActivityRecords
            WHERE record_id = @id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@id", recordId);

        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        return r.Read() ? MapActivityRecord(r) : null;
    }

    public bool UpdateActivityRecordStatus(int recordId, string status, string? verifiedBy, DateTime? verifiedAt)
    {
        const string sql = @"
            UPDATE ActivityRecords
            SET status = @status,
                verified_by = @verifiedBy,
                verified_at = @verifiedAt
            WHERE record_id = @id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@id", recordId);
        cmd.Parameters.AddWithValue("@status", status);
        cmd.Parameters.AddWithValue("@verifiedBy", (object?)verifiedBy ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@verifiedAt", (object?)verifiedAt ?? DBNull.Value);

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public int AddReductionTarget(ReductionTarget target)
    {
        const string sql = @"
            INSERT INTO ReductionTargets
                (activity_type_id, target_name, baseline_year, target_year, baseline_co2e_kg, target_reduction_pct)
            OUTPUT INSERTED.target_id
            VALUES
                (@typeId, @name, @baseYear, @targetYear, @baseCo2e, @pct);";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        cmd.Parameters.AddWithValue("@typeId", target.ActivityTypeId);
        cmd.Parameters.AddWithValue("@name", target.TargetName);
        cmd.Parameters.AddWithValue("@baseYear", target.BaselineYear);
        cmd.Parameters.AddWithValue("@targetYear", target.TargetYear);
        cmd.Parameters.AddWithValue("@baseCo2e", target.BaselineCo2eKg);
        cmd.Parameters.AddWithValue("@pct", target.TargetReductionPct);

        conn.Open();
        return (int)cmd.ExecuteScalar()!;
    }

    public List<ReductionTarget> GetAllReductionTargets()
    {
        var list = new List<ReductionTarget>();
        const string sql = @"
            SELECT target_id, activity_type_id, target_name, baseline_year, target_year, baseline_co2e_kg, target_reduction_pct
            FROM ReductionTargets
            ORDER BY target_id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new ReductionTarget(
                r.GetInt32(0), r.GetInt32(1), r.GetString(2),
                r.GetInt32(3), r.GetInt32(4), r.GetDecimal(5), r.GetDecimal(6)));
        }
        return list;
    }

    public int AddInitiativeWithFacilities(Initiative initiative, List<int> facilityIds)
    {
        using SqlConnection conn = DbConnection.CreateNewConnection();
        conn.Open();
        using SqlTransaction tx = conn.BeginTransaction();

        try
        {
            const string initSql = @"
                INSERT INTO Initiatives (initiative_name, description, start_date, end_date, estimated_saving_kg, status)
                OUTPUT INSERTED.initiative_id
                VALUES (@name, @desc, @start, @end, @saving, @status);";

            int initiativeId;
            using (SqlCommand cmd = new(initSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@name", initiative.InitiativeName);
                cmd.Parameters.AddWithValue("@desc", initiative.Description);
                cmd.Parameters.AddWithValue("@start", initiative.StartDate.Date);
                cmd.Parameters.AddWithValue("@end", (object?)initiative.EndDate?.Date ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@saving", initiative.EstimatedSavingKg);
                cmd.Parameters.AddWithValue("@status", initiative.Status);
                initiativeId = (int)cmd.ExecuteScalar()!;
            }

            const string linkSql = @"
                INSERT INTO InitiativeFacilities (initiative_id, facility_id, assigned_date)
                VALUES (@initId, @facId, @assigned);";

            foreach (int facId in facilityIds)
            {
                using SqlCommand linkCmd = new(linkSql, conn, tx);
                linkCmd.Parameters.AddWithValue("@initId", initiativeId);
                linkCmd.Parameters.AddWithValue("@facId", facId);
                linkCmd.Parameters.AddWithValue("@assigned", DateTime.Today);
                linkCmd.ExecuteNonQuery();
            }

            tx.Commit();
            return initiativeId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<Initiative> GetAllInitiatives()
    {
        var list = new List<Initiative>();
        const string sql = @"
            SELECT initiative_id, initiative_name, description, start_date, end_date, estimated_saving_kg, status
            FROM Initiatives
            ORDER BY initiative_id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Initiative(
                r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetDateTime(3),
                r.IsDBNull(4) ? null : r.GetDateTime(4), r.GetDecimal(5), r.GetString(6)));
        }
        return list;
    }

    public List<string> GetEmissionsPerFacilityPerQuarter()
    {
        var rows = new List<string>();
        const string sql = @"
            SELECT facility_name, activity_year, activity_quarter, SUM(co2e_kg) AS total_co2e_kg
            FROM vw_VerifiedEmissions
            GROUP BY facility_name, activity_year, activity_quarter
            ORDER BY activity_year, activity_quarter, facility_name;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            rows.Add($"{r.GetString(0)} | {r.GetInt32(1)} Q{r.GetInt32(2)} | {r.GetDecimal(3):N2} kg CO2e");
        }
        return rows;
    }

    public List<string> GetTargetProgressReport()
    {
        var rows = new List<string>();
        const string sql = @"
            SELECT rt.target_name, at.type_name, rt.baseline_co2e_kg,
                   ROUND(rt.baseline_co2e_kg * (1 - rt.target_reduction_pct / 100.0), 4) AS target_co2e_kg,
                   ISNULL(SUM(v.co2e_kg), 0) AS current_verified_co2e_kg
            FROM ReductionTargets rt
            INNER JOIN ActivityTypes at ON rt.activity_type_id = at.activity_type_id
            LEFT JOIN vw_VerifiedEmissions v
                   ON v.activity_type_id = rt.activity_type_id
                  AND v.activity_year = rt.target_year
            GROUP BY rt.target_id, rt.target_name, at.type_name, rt.baseline_co2e_kg, rt.target_reduction_pct
            ORDER BY rt.target_id;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            rows.Add($"{r.GetString(0)} ({r.GetString(1)}) | Baseline: {r.GetDecimal(2):N2} | Goal: {r.GetDecimal(3):N2} | Verified: {r.GetDecimal(4):N2} kg");
        }
        return rows;
    }

    public List<string> GetTopFiveEmissionSources()
    {
        var rows = new List<string>();
        const string sql = @"
            SELECT TOP 5 facility_name, type_name, SUM(co2e_kg) AS total_co2e_kg
            FROM vw_VerifiedEmissions
            GROUP BY facility_name, type_name
            ORDER BY total_co2e_kg DESC;";

        using SqlConnection conn = DbConnection.CreateNewConnection();
        using SqlCommand cmd = new(sql, conn);
        conn.Open();
        using SqlDataReader r = cmd.ExecuteReader();
        while (r.Read())
        {
            rows.Add($"{r.GetString(0)} - {r.GetString(1)} | {r.GetDecimal(2):N2} kg CO2e");
        }
        return rows;
    }

    private static ActivityRecord MapActivityRecord(SqlDataReader r) => new(
        r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetDateTime(3),
        r.GetDecimal(4), r.GetDecimal(5), r.GetDecimal(6), r.GetString(7),
        r.GetString(8), r.IsDBNull(9) ? null : r.GetString(9),
        r.GetDateTime(10), r.IsDBNull(11) ? null : r.GetDateTime(11));
}