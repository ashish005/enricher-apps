using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core.Enums;
using TMS.DomainEntities;
using TMS.DomainEntities.Reference;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using Tms.BAL.Seed;
using Tms.Infra.Persistence;

namespace Tms.BAL.Services;

/// <summary>Launch-country reference data (Phase 3.1). Ids are ai-extension-aligned placeholders until branch sync supplies real ids.</summary>
public sealed record LaunchCountry(int Id, string Code, string Name, string DefaultTimeZoneId, string CurrencyCode, string MetricUnit);

public static class LaunchCountries
{
    public static readonly IReadOnlyList<LaunchCountry> All =
    [
        new(1, "IN", "India", "Asia/Kolkata", "INR", "km"),
        new(2, "US", "United States", "America/New_York", "USD", "mi"),
        new(3, "GB", "United Kingdom", "Europe/London", "GBP", "km"),
        new(4, "DE", "Germany", "Europe/Berlin", "EUR", "km"),
        new(5, "FR", "France", "Europe/Paris", "EUR", "km"),
    ];

    public static LaunchCountry? ById(int id) => All.FirstOrDefault(c => c.Id == id);
}

public interface ITenantSeedService
{
    /// <summary>System-wide country reference seed (idempotent by Code).</summary>
    Task EnsureCountryReferenceAsync(CancellationToken ct = default);

    /// <summary>
    /// Idempotent per-branch seed: EV global masters + the branch country's Tier C set
    /// (+ demo data when Seed__DemoEnabled). Stamps OrgBranch.SeedAppliedAt/SeedStatus.
    /// Runs under system-for-tenant context; every query is explicitly org-scoped.
    /// </summary>
    Task SeedBranchAsync(Guid orgId, Guid branchId, int countryId, CancellationToken ct = default);
}

/// <summary>
/// Automatic tenant onboarding seed (automation-first). Wave 1 is EV-only across all
/// launch countries (decided 2026-12-13): Electricity fuel, electric Bike/Scooter/Car,
/// placeholder EV models, EV inspection heads, rental + lease demo plans. ICE rows
/// arrive later as additive catalog updates — seed methods never overwrite org edits;
/// natural-key upsert only inserts missing rows (orgs rename/retire their own copies).
/// </summary>
public sealed class TenantSeedService(
    AppDbContext db,
    IConfiguration configuration,
    ILogger<TenantSeedService> logger) : ITenantSeedService
{
    private Guid _orgId;

    public async Task EnsureCountryReferenceAsync(CancellationToken ct = default)
    {
        foreach (var c in LaunchCountries.All)
        {
            var row = await db.Countries.FirstOrDefaultAsync(x => x.Code == c.Code, ct);
            if (row is null)
            {
                db.Countries.Add(new Country
                {
                    Id = c.Id,
                    Code = c.Code,
                    Name = c.Name,
                    DefaultTimeZoneId = c.DefaultTimeZoneId,
                    CurrencyCode = c.CurrencyCode,
                    MetricUnit = c.MetricUnit,
                });
            }
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedBranchAsync(Guid orgId, Guid branchId, int countryId, CancellationToken ct = default)
    {
        if (!configuration.GetValue("Seed__Enabled", true))
        {
            logger.LogDebug("Seeding disabled by configuration (Seed__Enabled=false)");
            return;
        }

        _orgId = orgId;
        var branch = await db.OrgBranches.FirstOrDefaultAsync(b => b.Id == branchId, ct);
        if (branch is null)
        {
            logger.LogWarning("Seed skipped: branch {BranchId} not found", branchId);
            return;
        }

        var country = LaunchCountries.ById(countryId)
            ?? (await db.Countries.AsNoTracking().FirstOrDefaultAsync(c => c.Id == countryId, ct) is { } row
                ? new LaunchCountry(row.Id, row.Code, row.Name, row.DefaultTimeZoneId, row.CurrencyCode, row.MetricUnit)
                : null);
        if (country is null)
        {
            logger.LogWarning("Seed deferred: unknown country {CountryId} for branch {BranchId}", countryId, branchId);
            branch.SeedStatus = "UnknownCountry";
            await db.SaveChangesAsync(ct);
            return;
        }

        try
        {
            var models = await SeedGlobalEvMastersAsync(ct);
            await SeedCountryMastersAsync(country, ct);
            if (configuration.GetValue("Seed__DemoEnabled", false))
                await SeedDemoPlansAsync(models, country, ct);
            await db.SaveChangesAsync(ct);

            branch.SeedAppliedAt = DateTimeOffset.UtcNow;
            branch.SeedStatus = "Seeded";
            await db.SaveChangesAsync(ct);
            logger.LogInformation("Seeded branch {BranchId} (country {Country})", branchId, country.Code);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seed failed for branch {BranchId}; will retry next cycle", branchId);
            branch.SeedStatus = "SeedFailed";
            await db.SaveChangesAsync(ct);
            throw;
        }
    }

    // ---------- Tier G: EV-only global catalog ----------

    private sealed record SeededModels(int ElectricityFuelId, IReadOnlyList<VehicleModel> Models);

    private async Task<SeededModels> SeedGlobalEvMastersAsync(CancellationToken ct)
    {
        var electricity = await EnsureAsync<FuelType>(q => q.Where(x => x.Name == "Electricity"),
            () => new FuelType { OrgUnitId = _orgId, Name = "Electricity" }, ct);

        var manufacturer = await EnsureAsync<VehicleManufacturer>(q => q.Where(x => x.Name == "Generic"),
            () => new VehicleManufacturer { OrgUnitId = _orgId, Name = "Generic" }, ct);

        await EnsureAsync<InsuranceType>(q => q.Where(x => x.Name == "Comprehensive"),
            () => new InsuranceType { OrgUnitId = _orgId, Name = "Comprehensive" }, ct);
        await EnsureAsync<InsuranceType>(q => q.Where(x => x.Name == "Third Party"),
            () => new InsuranceType { OrgUnitId = _orgId, Name = "Third Party" }, ct);
        await EnsureAsync<ContractType>(q => q.Where(x => x.Name == "Owned"),
            () => new ContractType { OrgUnitId = _orgId, Name = "Owned" }, ct);
        await EnsureAsync<ContractType>(q => q.Where(x => x.Name == "Leased"),
            () => new ContractType { OrgUnitId = _orgId, Name = "Leased" }, ct);

        foreach (var unit in new[] { "km", "pc", "hr" })
            await EnsureAsync<MetricUnitType>(q => q.Where(x => x.Name == unit),
                () => new MetricUnitType { OrgUnitId = _orgId, Name = unit }, ct);

        foreach (var name in new[] { "Scheduled Ride", "Airport Transfer" })
            await EnsureAsync<RideBookingType>(q => q.Where(x => x.Name == name),
                () => new RideBookingType { OrgUnitId = _orgId, Name = name }, ct);

        await EnsureAsync<TransportShift>(q => q.Where(x => x.Name == "Day Shift"),
            () => new TransportShift { OrgUnitId = _orgId, Name = "Day Shift", StartFrom = new TimeSpan(6, 0, 0), EndTime = new TimeSpan(14, 0, 0) }, ct);
        await EnsureAsync<TransportShift>(q => q.Where(x => x.Name == "Night Shift"),
            () => new TransportShift { OrgUnitId = _orgId, Name = "Night Shift", StartFrom = new TimeSpan(22, 0, 0), EndTime = new TimeSpan(6, 0, 0) }, ct);

        var models = new List<VehicleModel>();
        foreach (var typeName in new[] { "Electric Bike", "Electric Scooter", "Electric Car" })
        {
            var vehicleType = await EnsureAsync<VehicleType>(q => q.Where(x => x.Name == typeName),
                () => new VehicleType { OrgUnitId = _orgId, Name = typeName, MasterType = "VehicleType" }, ct);
            var model = await EnsureAsync<VehicleModel>(q => q.Where(x => x.Name == typeName),
                () => new VehicleModel
                {
                    OrgUnitId = _orgId,
                    Name = typeName,
                    ManufactureId = manufacturer.Id,
                    VehicleTypeId = vehicleType.Id,
                    FuelTypeId = electricity.Id,
                }, ct);
            models.Add(model);

            foreach (var country in LaunchCountries.All)
                await EnsureAsync<VehicleModelCountryAvailability>(
                    q => q.Where(x => x.VehicleModelId == model.Id && x.CountryId == country.Id),
                    () => new VehicleModelCountryAvailability { OrgUnitId = _orgId, VehicleModelId = model.Id, CountryId = country.Id, IsAvailable = true }, ct);
        }

        await SeedTripSheetHeadsAsync(ct);
        await SeedEvInspectionHeadsAsync(electricity.Id, ct);
        await SeedDefaultPayoutPlansAsync(ct);

        await db.SaveChangesAsync(ct);
        return new SeededModels(electricity.Id, models);
    }

    private async Task SeedTripSheetHeadsAsync(CancellationToken ct)
    {
        var receiptType = await EnsureAsync<TripSheetLineType>(q => q.Where(x => x.Name == "Receipt"),
            () => new TripSheetLineType { OrgUnitId = _orgId, Name = "Receipt" }, ct);
        var expenseType = await EnsureAsync<TripSheetLineType>(q => q.Where(x => x.Name == "Expense"),
            () => new TripSheetLineType { OrgUnitId = _orgId, Name = "Expense" }, ct);

        await EnsureAsync<TripSheetLineHead>(q => q.Where(x => x.Name == "Trip Receipt"),
            () => new TripSheetLineHead { OrgUnitId = _orgId, Name = "Trip Receipt", TripSheetLineTypeId = receiptType.Id, IsBookingReceipt = true, NeedApproval = true, NeedBill = true, DefaultPaymentMethod = PaymentMethod.Cash }, ct);
        await EnsureAsync<TripSheetLineHead>(q => q.Where(x => x.Name == "Charging Cost"),
            () => new TripSheetLineHead { OrgUnitId = _orgId, Name = "Charging Cost", TripSheetLineTypeId = expenseType.Id, IsExpenseHead = true, IsLedgerRequired = true, DefaultPaymentMethod = PaymentMethod.EnricherAiPay }, ct);
        await EnsureAsync<TripSheetLineHead>(q => q.Where(x => x.Name == "Maintenance"),
            () => new TripSheetLineHead { OrgUnitId = _orgId, Name = "Maintenance", TripSheetLineTypeId = expenseType.Id, IsExpenseHead = true, DefaultPaymentMethod = PaymentMethod.EnricherAiPay }, ct);
        await EnsureAsync<TripSheetLineHead>(q => q.Where(x => x.Name == "Other Expense"),
            () => new TripSheetLineHead { OrgUnitId = _orgId, Name = "Other Expense", TripSheetLineTypeId = expenseType.Id, IsExpenseHead = true }, ct);
    }

    private async Task SeedEvInspectionHeadsAsync(int electricityFuelTypeId, CancellationToken ct)
    {
        var evHeads = new[]
        {
            ("Battery State of Health", 6),
            ("Charging Port & Cable", 6),
            ("Tyres & Brakes", 6),
            ("Lights & Indicators", 6),
            ("Body & Glass", 12),
            ("Suspension & Steering", 12),
        };
        foreach (var (name, months) in evHeads)
        {
            var head = await EnsureAsync<VehicleInspectionHead>(q => q.Where(x => x.Name == name && !x.CertificateRequired),
                () => new VehicleInspectionHead { OrgUnitId = _orgId, Name = name, RecurringMonths = months }, ct);
            await EnsureAsync<InspectionHeadFuelType>(
                q => q.Where(x => x.VehicleInspectionHeadId == head.Id && x.FuelTypeId == electricityFuelTypeId),
                () => new InspectionHeadFuelType { OrgUnitId = _orgId, VehicleInspectionHeadId = head.Id, FuelTypeId = electricityFuelTypeId }, ct);
        }
    }

    private async Task SeedDefaultPayoutPlansAsync(CancellationToken ct)
    {
        var salary = await EnsureAsync<DriverPayoutHead>(q => q.Where(x => x.Name == "Fixed Salary"),
            () => new DriverPayoutHead { OrgUnitId = _orgId, Name = "Fixed Salary" }, ct);
        var perKm = await EnsureAsync<DriverPayoutHead>(q => q.Where(x => x.Name == "Per Km Incentive"),
            () => new DriverPayoutHead { OrgUnitId = _orgId, Name = "Per Km Incentive" }, ct);
        var perBooking = await EnsureAsync<DriverPayoutHead>(q => q.Where(x => x.Name == "Booking Incentive"),
            () => new DriverPayoutHead { OrgUnitId = _orgId, Name = "Booking Incentive" }, ct);

        var driverPlan = await EnsureAsync<DriverPayoutPlan>(q => q.Where(x => x.Name == "Default Driver Plan"),
            () => new DriverPayoutPlan { OrgUnitId = _orgId, Name = "Default Driver Plan", IsDefault = true, PayoutFrequency = PayoutFrequencyEnum.Monthly, PayoutDay = 1 }, ct);
        await EnsurePlanHeadAsync<DriverPayoutPlanHead>(driverPlan.Id, salary.Id, PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly, ct);
        await EnsurePlanHeadAsync<DriverPayoutPlanHead>(driverPlan.Id, perKm.Id, PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly, ct);
        await EnsurePlanHeadAsync<DriverPayoutPlanHead>(driverPlan.Id, perBooking.Id, PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly, ct);

        var leaseShare = await EnsureAsync<VehiclePayoutHead>(q => q.Where(x => x.Name == "Lease Share"),
            () => new VehiclePayoutHead { OrgUnitId = _orgId, Name = "Lease Share" }, ct);
        var revenueShare = await EnsureAsync<VehiclePayoutHead>(q => q.Where(x => x.Name == "Revenue Share"),
            () => new VehiclePayoutHead { OrgUnitId = _orgId, Name = "Revenue Share" }, ct);

        var vehiclePlan = await EnsureAsync<VehiclePayoutPlan>(q => q.Where(x => x.Name == "Default Vehicle Plan"),
            () => new VehiclePayoutPlan { OrgUnitId = _orgId, Name = "Default Vehicle Plan", IsDefault = true }, ct);
        await EnsurePlanHeadAsync<VehiclePayoutPlanHead>(vehiclePlan.Id, leaseShare.Id, PayoutBasisEnum.LeaseShare, PayoutFrequencyEnum.Monthly, ct);
        await EnsurePlanHeadAsync<VehiclePayoutPlanHead>(vehiclePlan.Id, revenueShare.Id, PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly, ct);
    }

    private async Task EnsurePlanHeadAsync<T>(int planId, int headId, PayoutBasisEnum basis, PayoutFrequencyEnum frequency, CancellationToken ct)
        where T : Shared.Core.Domains.OrgEntityAudit, new()
    {
        var query = SeedHelper.ForOrg<T>(db, _orgId);
        // PlanId/HeadId exist on both plan-head entities; match on the pair via reflection-free dynamic check.
        var existing = typeof(T) == typeof(DriverPayoutPlanHead)
            ? await db.Set<DriverPayoutPlanHead>().AnyAsync(x => x.OrgUnitId == _orgId && x.PlanId == planId && x.HeadId == headId, ct)
            : await db.Set<VehiclePayoutPlanHead>().AnyAsync(x => x.OrgUnitId == _orgId && x.PlanId == planId && x.HeadId == headId, ct);
        if (existing) return;

        T entity = new() { OrgUnitId = _orgId };
        if (entity is DriverPayoutPlanHead d) { d.PlanId = planId; d.HeadId = headId; d.BasedOn = basis; d.Frequency = frequency; }
        else if (entity is VehiclePayoutPlanHead v) { v.PlanId = planId; v.HeadId = headId; v.BasedOn = basis; v.Frequency = frequency; }
        db.Add(entity);
    }

    // ---------- Tier C: per-country masters ----------

    private async Task SeedCountryMastersAsync(LaunchCountry country, CancellationToken ct)
    {
        var data = CountrySeedData.For(country.Code);
        foreach (var license in data.LicenseTypes)
            await EnsureAsync<LicenseType>(q => q.Where(x => x.Name == license && x.CountryId == country.Id),
                () => new LicenseType { OrgUnitId = _orgId, CountryId = country.Id, Name = license }, ct);

        foreach (var (code, name, category, required) in data.Documents)
            await EnsureAsync<DocumentType>(q => q.Where(x => x.Code == code && x.CountryCode == country.Code),
                () => new DocumentType
                {
                    OrgUnitId = _orgId,
                    Code = code,
                    Name = name,
                    Category = category,
                    CountryCode = country.Code,
                    IsRequired = required,
                    VerificationMethod = VerificationMethod.ApiLookup,
                }, ct);

        foreach (var (certName, authority, headName, months) in data.Certificates)
        {
            var certType = await EnsureAsync<VehicleCertificateType>(q => q.Where(x => x.Name == certName && x.CountryId == country.Id),
                () => new VehicleCertificateType { OrgUnitId = _orgId, CountryId = country.Id, Name = certName, AuthorityName = authority, IsDocumentRequired = true }, ct);
            await EnsureAsync<VehicleInspectionHead>(q => q.Where(x => x.Name == headName && x.CertificateRequired),
                () => new VehicleInspectionHead
                {
                    OrgUnitId = _orgId,
                    Name = headName,
                    CertificateRequired = true,
                    RecurringMonths = months,
                    CertificateTypeId = certType.Id,
                    CountryId = country.Id,
                }, ct);
        }

        foreach (var insurer in data.Insurers)
            await EnsureAsync<InsuranceCompany>(q => q.Where(x => x.Name == insurer && x.CountryId == country.Id),
                () => new InsuranceCompany { OrgUnitId = _orgId, CountryId = country.Id, Name = insurer }, ct);
    }

    // ---------- Tier O: demo plans (env-gated) ----------

    private async Task SeedDemoPlansAsync(SeededModels models, LaunchCountry country, CancellationToken ct)
    {
        var dailyRates = new Dictionary<string, decimal>
        {
            ["INR"] = 499m, ["USD"] = 11m, ["GBP"] = 9m, ["EUR"] = 10m,
        };
        var baseDaily = dailyRates.GetValueOrDefault(country.CurrencyCode, 10m);

        foreach (var model in models.Models)
        {
            var daily = baseDaily * (model.Name.Contains("Car") ? 5m : model.Name.Contains("Bike") ? 1.4m : 1m);
            await EnsureRentalPlanAsync(model.Id, RentalPlanType.Daily, 1, daily, country, ct);
            await EnsureRentalPlanAsync(model.Id, RentalPlanType.Weekly, 7, daily * 6, country, ct);
            await EnsureRentalPlanAsync(model.Id, RentalPlanType.Monthly, 30, daily * 20, country, ct);
            await EnsureAsync<RentalPlan>(
                q => q.Where(x => x.VehicleModelId == model.Id && x.PlanType == RentalPlanType.Lease),
                () => new RentalPlan
                {
                    OrgUnitId = _orgId,
                    VehicleModelId = model.Id,
                    PlanType = RentalPlanType.Lease,
                    Duration = 12,
                    Rate = daily * 20,
                    SecurityDeposit = daily * 10,
                    CurrencyCode = country.CurrencyCode,
                    EnergyIncluded = true,
                    IncludesMaintenance = true,
                    IncludesInsurance = true,
                    MinLeaseMonths = 6,
                    MaxLeaseMonths = 24,
                    InstallmentGenerationMode = InstallmentGenerationMode.Rolling,
                    LateFeeRatePerDay = daily * 0.05m,
                    LateFeeGraceDays = 2,
                }, ct);
        }
    }

    private async Task EnsureRentalPlanAsync(int modelId, RentalPlanType type, int durationDays, decimal rate, LaunchCountry country, CancellationToken ct)
    {
        await EnsureAsync<RentalPlan>(
            q => q.Where(x => x.VehicleModelId == modelId && x.PlanType == type),
            () => new RentalPlan
            {
                OrgUnitId = _orgId,
                VehicleModelId = modelId,
                PlanType = type,
                Duration = durationDays,
                Rate = rate,
                SecurityDeposit = rate,
                CurrencyCode = country.CurrencyCode,
                EnergyIncluded = true,
                IncludesMaintenance = true,
                IncludesInsurance = true,
            }, ct);
    }

    // ---------- helpers ----------

    private async Task<T> EnsureAsync<T>(
        Func<IQueryable<T>, IQueryable<T>> scopedQuery,
        Func<T> create,
        CancellationToken ct) where T : Shared.Core.Domains.OrgEntityAudit
        => await SeedHelper.EnsureAsync(db, scopedQuery(SeedHelper.ForOrg<T>(db, _orgId)), create, ct);

    private sealed record CountrySeedData(
        string[] LicenseTypes,
        (string Code, string Name, DocumentCategory Category, bool Required)[] Documents,
        (string CertName, string Authority, string HeadName, int Months)[] Certificates,
        string[] Insurers)
    {
        public static CountrySeedData For(string code) => code switch
        {
            "IN" => new(
                ["Motorcycle Without Gear", "Motorcycle With Gear", "LMV", "Commercial"],
                [
                    ("NATIONAL_ID", "Aadhaar Card", DocumentCategory.IdentityProof, true),
                    ("ADDRESS_PROOF", "Utility Bill", DocumentCategory.AddressProof, true),
                    ("DRIVING_LICENCE", "Driving Licence", DocumentCategory.DrivingLicense, true),
                ],
                [
                    ("Fitness Certificate", "RTO", "Fitness Inspection", 12),
                    ("Registration Certificate", "RTO", "Registration Check", 12),
                ],
                ["ICICI Lombard", "HDFC Ergo"]),
            "US" => new(
                ["Class M (Motorcycle)", "Class C", "CDL"],
                [
                    ("SSN_CARD", "SSN Card", DocumentCategory.IdentityProof, true),
                    ("DRIVING_LICENCE", "State Driving License", DocumentCategory.DrivingLicense, true),
                    ("ADDRESS_PROOF", "Utility Bill", DocumentCategory.AddressProof, true),
                ],
                [("Vehicle Registration", "DMV", "Registration & Safety Check", 12)],
                ["GEICO", "Progressive"]),
            "GB" => new(
                ["Category A (Motorcycle)", "Category B (Car)", "Category C+E"],
                [
                    ("PASSPORT", "Passport", DocumentCategory.IdentityProof, true),
                    ("DRIVING_LICENCE", "UK Driving Licence", DocumentCategory.DrivingLicense, true),
                    ("ADDRESS_PROOF", "Council Tax Bill", DocumentCategory.AddressProof, true),
                ],
                [("MOT", "DVSA", "MOT Inspection", 12)],
                ["Aviva", "Direct Line"]),
            "DE" => new(
                ["Klasse A", "Klasse B", "Klasse C"],
                [
                    ("NATIONAL_ID", "Personalausweis", DocumentCategory.IdentityProof, true),
                    ("DRIVING_LICENCE", "Führerschein", DocumentCategory.DrivingLicense, true),
                    ("ADDRESS_PROOF", "Meldebescheinigung", DocumentCategory.AddressProof, true),
                ],
                [("HU", "TÜV", "HU Inspection", 24)],
                ["Allianz", "AXA"]),
            "FR" => new(
                ["Permis A", "Permis B", "Permis C"],
                [
                    ("NATIONAL_ID", "Carte d'identité", DocumentCategory.IdentityProof, true),
                    ("DRIVING_LICENCE", "Permis de conduire", DocumentCategory.DrivingLicense, true),
                    ("ADDRESS_PROOF", "Justificatif de domicile", DocumentCategory.AddressProof, true),
                ],
                [("Contrôle Technique", "DEKRA", "Contrôle Technique Inspection", 24)],
                ["AXA", "MAIF"]),
            _ => new([], [], [], []),
        };
    }
}
