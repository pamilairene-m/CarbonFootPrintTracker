using NUnit.Framework;
using CarbonFootprintTrackerProject.Dao;
using CarbonFootprintTrackerProject.Entity;
using CarbonFootprintTrackerProject.Exceptions;
using CarbonFootprintTrackerProject.Services;

namespace CarbonFootprintTrackerProject.Tests;

[TestFixture]
public class CarbonTrackerTests
{
    private FakeCarbonTrackerDao _fakeDao = null!;
    private ICarbonTrackerService _service = null!;

    [SetUp]
    public void Setup()
    {
        _fakeDao = new FakeCarbonTrackerDao();
        _service = new CarbonTrackerServiceImpl(_fakeDao);

        _service.AddFacility(new Facility { FacilityName = "Chennai HQ", Location = "Chennai", FacilityType = "Office" });
        _service.AddActivityType(new ActivityType { TypeName = "Electricity", Unit = "kWh", Category = "Scope 2" });
        _service.AddEmissionFactor(new EmissionFactor { ActivityTypeId = 1, FactorYear = 2026, FactorValue = 0.82m, Source = "CEA" });
    }

    [Test]
    public void LogActivity_ValidData_CalculatesCo2eCorrectly()
    {
        var record = _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 1000m, "alice");

        Assert.That(record.EmissionFactorUsed, Is.EqualTo(0.82m));
        Assert.That(record.Co2eKg, Is.EqualTo(820.00m));
        Assert.That(record.Status, Is.EqualTo("Draft"));
    }

    [Test]
    public void LogActivity_MissingEmissionFactorForYear_ThrowsEmissionFactorNotFoundException_BR1()
    {
        Assert.Throws<EmissionFactorNotFoundException>(() =>
            _service.LogActivity(1, 1, new DateTime(2020, 1, 1), 100m, "alice"));
    }

    [Test]
    public void GetVerifiedRecordForReport_DraftOrSubmitted_ThrowsUnverifiedEntryException_BR2()
    {
        var record = _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 500m, "alice");
        Assert.Throws<UnverifiedEntryException>(() => _service.GetVerifiedRecordForReport(record.RecordId));

        _service.SubmitActivity(record.RecordId);
        Assert.Throws<UnverifiedEntryException>(() => _service.GetVerifiedRecordForReport(record.RecordId));
    }

    [Test]
    public void AddReductionTarget_BaselineYearNotEarlierThanTargetYear_ThrowsInvalidTargetYearException_BR3()
    {
        var sameYear = new ReductionTarget
        {
            ActivityTypeId = 1, TargetName = "Invalid Same Year",
            BaselineYear = 2026, TargetYear = 2026, BaselineCo2eKg = 1000m, TargetReductionPct = 10m
        };
        var earlierTarget = new ReductionTarget
        {
            ActivityTypeId = 1, TargetName = "Invalid Earlier Target",
            BaselineYear = 2026, TargetYear = 2024, BaselineCo2eKg = 1000m, TargetReductionPct = 10m
        };

        Assert.Throws<InvalidTargetYearException>(() => _service.AddReductionTarget(sameYear));
        Assert.Throws<InvalidTargetYearException>(() => _service.AddReductionTarget(earlierTarget));
    }

    [Test]
    public void VerifyActivity_SameUserAsEnteredBy_ThrowsSelfVerificationException_BR4()
    {
        var record = _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 200m, "alice");
        _service.SubmitActivity(record.RecordId);

        Assert.Throws<SelfVerificationException>(() => _service.VerifyActivity(record.RecordId, "alice"));
    }

    [Test]
    public void VerifyActivity_DifferentUser_TransitionsToVerifiedAndAllowsReport()
    {
        var record = _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 200m, "alice");
        _service.SubmitActivity(record.RecordId);
        _service.VerifyActivity(record.RecordId, "bob");

        var verified = _service.GetVerifiedRecordForReport(record.RecordId);
        Assert.That(verified.Status, Is.EqualTo("Verified"));
        Assert.That(verified.VerifiedBy, Is.EqualTo("bob"));
    }

    [Test]
    public void SubmitActivity_NonDraftRecord_ThrowsCarbonTrackerException()
    {
        var record = _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 100m, "alice");
        _service.SubmitActivity(record.RecordId);

        Assert.Throws<CarbonTrackerException>(() => _service.SubmitActivity(record.RecordId));
    }

    [Test]
    public void VerifyActivity_DraftRecord_ThrowsCarbonTrackerException()
    {
        var record = _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 100m, "alice");
        Assert.Throws<CarbonTrackerException>(() => _service.VerifyActivity(record.RecordId, "bob"));
    }

    [Test]
    public void CreateInitiative_ValidFacilityList_ReturnsNewId()
    {
        var initiative = new Initiative
        {
            InitiativeName = "Solar Rooftop",
            Description = "Install 50kW solar panels",
            StartDate = new DateTime(2026, 6, 1),
            EstimatedSavingKg = 15000m,
            Status = "Planned"
        };

        int id = _service.CreateInitiative(initiative, new List<int> { 1 });
        Assert.That(id, Is.GreaterThan(0));
    }

    [Test]
    public void CreateInitiative_NoFacilities_ThrowsCarbonTrackerException()
    {
        var initiative = new Initiative { InitiativeName = "Empty", StartDate = DateTime.Today };
        Assert.Throws<CarbonTrackerException>(() => _service.CreateInitiative(initiative, new List<int>()));
    }
     

    [Test]
    public void Entities_DefaultAndParameterizedConstructors_WorkProperly()
    {
        var f1 = new Facility();
        f1.FacilityId = 1;
        f1.FacilityName = "HQ";
        f1.Location = "Chennai";
        f1.FacilityType = "Office";

        var f2 = new Facility
        {
            FacilityId = 2,
            FacilityName = "Plant",
            Location = "Coimbatore",
            FacilityType = "Manufacturing"
        };
        Assert.That(f1.FacilityName, Is.EqualTo("HQ"));
        Assert.That(f2.Location, Is.EqualTo("Coimbatore"));

        var at1 = new ActivityType
        {
            ActivityTypeId = 1,
            TypeName = "Electricity",
            Unit = "kWh",
            Category = "Scope 2"
        };
        Assert.That(at1.Unit, Is.EqualTo("kWh"));

        var ef = new EmissionFactor
        {
            FactorId = 1,
            ActivityTypeId = 1,
            FactorYear = 2026,
            FactorValue = 0.72m,
            Source = "CEA"
        };
        Assert.That(ef.FactorYear, Is.EqualTo(2026));

        var rt = new ReductionTarget
        {
            TargetId = 1,
            ActivityTypeId = 1,
            TargetName = "Net Zero",
            BaselineYear = 2024,
            TargetYear = 2030,
            BaselineCo2eKg = 10000m,
            TargetReductionPct = 25m
        };
        Assert.That(rt.TargetYear, Is.EqualTo(2030));

        var init = new Initiative
        {
            InitiativeId = 1,
            InitiativeName = "Solar",
            Description = "Rooftop",
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddMonths(6),
            EstimatedSavingKg = 5000m,
            Status = "Active"
        };
        Assert.That(init.EstimatedSavingKg, Is.EqualTo(5000m));

        var link = new InitiativeFacility
        {
            InitiativeId = 1,
            FacilityId = 1,
            AssignedDate = DateTime.Today
        };
        Assert.That(link.FacilityId, Is.EqualTo(1));
    }

    [Test]
    public void Cover_Exception_And_Entity_Constructors_And_Properties()
    {
        // 1. Cover all CarbonTrackerException constructors
        var inner = new Exception("inner");
        var ex1 = new CarbonTrackerException();
        var ex2 = new CarbonTrackerException("msg");
        var ex3 = new CarbonTrackerException("msg", inner);
        Assert.That(ex1, Is.Not.Null);
        Assert.That(ex2.Message, Is.EqualTo("msg"));
        Assert.That(ex3.InnerException, Is.EqualTo(inner));

        // 2. Cover all ReductionTarget properties
        var rt = new ReductionTarget
        {
            TargetId = 1,
            ActivityTypeId = 1,
            TargetName = "Cut 20%",
            BaselineYear = 2024,
            TargetYear = 2030,
            BaselineCo2eKg = 5000m,
            TargetReductionPct = 20m
        };
        Assert.That(rt.TargetId, Is.EqualTo(1));
        Assert.That(rt.ActivityTypeId, Is.EqualTo(1));
        Assert.That(rt.TargetName, Is.EqualTo("Cut 20%"));
        Assert.That(rt.BaselineYear, Is.EqualTo(2024));
        Assert.That(rt.TargetYear, Is.EqualTo(2030));
        Assert.That(rt.BaselineCo2eKg, Is.EqualTo(5000m));
        Assert.That(rt.TargetReductionPct, Is.EqualTo(20m));

        // 3. Cover all ActivityRecord properties
        var now = DateTime.UtcNow;
        var ar = new ActivityRecord
        {
            RecordId = 10,
            FacilityId = 1,
            ActivityTypeId = 1,
            ActivityDate = now,
            Quantity = 100m,
            EmissionFactorUsed = 0.72m,
            Co2eKg = 72m,
            Status = "Verified",
            EnteredBy = "alice",
            VerifiedBy = "bob",
            CreatedAt = now
        };
        Assert.That(ar.RecordId, Is.EqualTo(10));
        Assert.That(ar.FacilityId, Is.EqualTo(1));
        Assert.That(ar.ActivityTypeId, Is.EqualTo(1));
        Assert.That(ar.ActivityDate, Is.EqualTo(now));
        Assert.That(ar.Quantity, Is.EqualTo(100m));
        Assert.That(ar.EmissionFactorUsed, Is.EqualTo(0.72m));
        Assert.That(ar.Co2eKg, Is.EqualTo(72m));
        Assert.That(ar.Status, Is.EqualTo("Verified"));
        Assert.That(ar.EnteredBy, Is.EqualTo("alice"));
        Assert.That(ar.VerifiedBy, Is.EqualTo("bob"));
        Assert.That(ar.CreatedAt, Is.EqualTo(now));
    }
    
 


       private class FakeCarbonTrackerDao : ICarbonTrackerDao
    {
        private readonly List<Facility> _facilities = new();
        private readonly List<ActivityType> _types = new();
        private readonly List<EmissionFactor> _factors = new();
        private readonly List<ActivityRecord> _records = new();
        private readonly List<ReductionTarget> _targets = new();
        private readonly List<Initiative> _initiatives = new();

        public int AddFacility(Facility f) { f.FacilityId = _facilities.Count + 1; _facilities.Add(f); return f.FacilityId; }
        public List<Facility> GetAllFacilities() => _facilities;
        public Facility? GetFacilityById(int id) => _facilities.FirstOrDefault(x => x.FacilityId == id);

        public int AddActivityType(ActivityType t) { t.ActivityTypeId = _types.Count + 1; _types.Add(t); return t.ActivityTypeId; }
        public List<ActivityType> GetAllActivityTypes() => _types;
        public ActivityType? GetActivityTypeById(int id) => _types.FirstOrDefault(x => x.ActivityTypeId == id);

        public int AddEmissionFactor(EmissionFactor e) { e.FactorId = _factors.Count + 1; _factors.Add(e); return e.FactorId; }
        public List<EmissionFactor> GetAllEmissionFactors() => _factors;
        public EmissionFactor? GetEmissionFactorByTypeAndYear(int typeId, int year) =>
            _factors.FirstOrDefault(x => x.ActivityTypeId == typeId && x.FactorYear == year);

        public int AddActivityRecord(ActivityRecord r) { r.RecordId = _records.Count + 1; _records.Add(r); return r.RecordId; }
        public List<ActivityRecord> GetAllActivityRecords() => _records;
        public ActivityRecord? GetActivityRecordById(int id) => _records.FirstOrDefault(x => x.RecordId == id);
        public bool UpdateActivityRecordStatus(int id, string status, string? verifiedBy, DateTime? verifiedAt)
        {
            var r = GetActivityRecordById(id);
            if (r == null) return false;
            r.Status = status; r.VerifiedBy = verifiedBy; r.VerifiedAt = verifiedAt;
            return true;
        }

        public int AddReductionTarget(ReductionTarget t) { t.TargetId = _targets.Count + 1; _targets.Add(t); return t.TargetId; }
        public List<ReductionTarget> GetAllReductionTargets() => _targets;

        public int AddInitiativeWithFacilities(Initiative i, List<int> facilityIds)
        {
            i.InitiativeId = _initiatives.Count + 1;
            _initiatives.Add(i);
            return i.InitiativeId;
        }
        public List<Initiative> GetAllInitiatives() => _initiatives;

        public List<string> GetEmissionsPerFacilityPerQuarter() => new();
        public List<string> GetTargetProgressReport() => new();
        public List<string> GetTopFiveEmissionSources() => new();
    }

    [Test]
    public void AddFacility_EmptyName_ThrowsCarbonTrackerException_TC08()
    {
        var invalid = new Facility { FacilityName = "   ", Location = "Chennai", FacilityType = "Office" };
        Assert.Throws<CarbonTrackerException>(() => _service.AddFacility(invalid));
    }

    [Test]
    public void LogActivity_ZeroOrNegativeQuantity_ThrowsCarbonTrackerException_TC08()
    {
        Assert.Throws<CarbonTrackerException>(() =>
            _service.LogActivity(1, 1, new DateTime(2026, 5, 10), 0m, "alice"));
        Assert.Throws<CarbonTrackerException>(() =>
            _service.LogActivity(1, 1, new DateTime(2026, 5, 10), -50m, "alice"));
    }

    [Test]
    public void LogActivity_NonExistentFacilityOrActivityType_ThrowsRecordNotFoundException_TC07()
    {
        Assert.Throws<RecordNotFoundException>(() =>
            _service.LogActivity(999, 1, new DateTime(2026, 5, 10), 100m, "alice"));
        Assert.Throws<RecordNotFoundException>(() =>
            _service.LogActivity(1, 999, new DateTime(2026, 5, 10), 100m, "alice"));
    }

    [Test]
    public void SubmitOrVerifyActivity_NonExistentRecordId_ThrowsRecordNotFoundException_TC07()
    {
        Assert.Throws<RecordNotFoundException>(() => _service.SubmitActivity(999));
        Assert.Throws<RecordNotFoundException>(() => _service.VerifyActivity(999, "bob"));
    }

    [Test]
    public void AddEmissionFactor_NonPositiveValueOrEmptySource_ThrowsCarbonTrackerException_TC08()
    {
        var badValue = new EmissionFactor { ActivityTypeId = 1, FactorYear = 2027, FactorValue = 0m, Source = "CEA" };
        var badSource = new EmissionFactor { ActivityTypeId = 1, FactorYear = 2027, FactorValue = 0.75m, Source = "" };

        Assert.Throws<CarbonTrackerException>(() => _service.AddEmissionFactor(badValue));
        Assert.Throws<CarbonTrackerException>(() => _service.AddEmissionFactor(badSource));
    }

    [Test]
    public void Reports_ReturnConfiguredResultsFromDao_TC06()
    {
        Assert.That(_service.GetEmissionsPerFacilityPerQuarter(), Is.Not.Null);
        Assert.That(_service.GetTargetProgressReport(), Is.Not.Null);
        Assert.That(_service.GetTopFiveEmissionSources(), Is.Not.Null);
    }
    [Test]
    public void AddReductionTarget_ValidYearRange_ReturnsNewId_BR3()
    {
        var validTarget = new ReductionTarget
        {
            ActivityTypeId = 1,
            TargetName = "Cut 20% by 2030",
            BaselineYear = 2024,
            TargetYear = 2030,
            BaselineCo2eKg = 10000m,
            TargetReductionPct = 20m
        };

        int id = _service.AddReductionTarget(validTarget);
        Assert.That(id, Is.GreaterThan(0));
    }

    [Test]
    public void AddEmissionFactor_NegativeValue_ThrowsCarbonTrackerException_TC08()
    {
        var negativeFactor = new EmissionFactor
        {
            ActivityTypeId = 1,
            FactorYear = 2027,
            FactorValue = -0.50m,
            Source = "CEA"
        };

        Assert.Throws<CarbonTrackerException>(() => _service.AddEmissionFactor(negativeFactor));
    }
}