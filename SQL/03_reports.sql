USE CarbonFootprintDB;
GO

-- R1: Emissions per facility per quarter (Verified entries only)
SELECT
    facility_name,
    activity_year,
    activity_quarter,
    SUM(co2e_kg) AS total_co2e_kg
FROM vw_VerifiedEmissions
GROUP BY facility_name, activity_year, activity_quarter
ORDER BY activity_year, activity_quarter, facility_name;

-- R2: Progress against each reduction target (Verified entries only)
SELECT
    rt.target_id,
    rt.target_name,
    at.type_name,
    rt.baseline_year,
    rt.target_year,
    rt.baseline_co2e_kg,
    rt.target_reduction_pct,
    ROUND(rt.baseline_co2e_kg * (1 - rt.target_reduction_pct / 100.0), 4) AS target_co2e_kg,
    ISNULL(SUM(v.co2e_kg), 0) AS current_verified_co2e_kg,
    ROUND(rt.baseline_co2e_kg - ISNULL(SUM(v.co2e_kg), 0), 4) AS reduction_achieved_kg
FROM ReductionTargets rt
INNER JOIN ActivityTypes at ON rt.activity_type_id = at.activity_type_id
LEFT JOIN vw_VerifiedEmissions v
       ON v.activity_type_id = rt.activity_type_id
      AND v.activity_year = rt.target_year
GROUP BY rt.target_id, rt.target_name, at.type_name, rt.baseline_year,
         rt.target_year, rt.baseline_co2e_kg, rt.target_reduction_pct
ORDER BY rt.target_id;

-- R3: Five biggest emission sources (Verified entries only)
SELECT TOP 5
    facility_name,
    type_name,
    SUM(co2e_kg) AS total_co2e_kg
FROM vw_VerifiedEmissions
GROUP BY facility_name, type_name
ORDER BY total_co2e_kg DESC;