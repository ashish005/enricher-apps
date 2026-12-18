using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using TMS.BAL.Seed.Options.Catalogs;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;

namespace TMS.BAL.Seed.Options;

public sealed partial class CatalogSeeder(
    AppDbContext db,
    ILogger<CatalogSeeder> logger) : ICatalogSeeder
{
    public async Task SeedFuelTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var fuel in FuelCatalog.Fuels)
        {
            await EnsureAsync<FuelType>(orgId, 
                q => q.Where(x => x.Name == fuel.Name),
                () => new FuelType { OrgUnitId = orgId, Name = fuel.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} fuel types for org {OrgId}", FuelCatalog.Fuels.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedVehicleTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var vt in VehicleCatalog.VehicleTypes)
        {
            await EnsureAsync<VehicleType>(orgId, 
                q => q.Where(x => x.Name == vt.Name && x.MasterType == vt.MasterType),
                () => new VehicleType { OrgUnitId = orgId, Name = vt.Name, MasterType = vt.MasterType, IsForGoods = vt.IsForGoods }, ct);
        }
        logger.LogDebug("Seeded {Count} vehicle types for org {OrgId}", VehicleCatalog.VehicleTypes.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedVehicleManufacturersAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var mfr in VehicleCatalog.Manufacturers)
        {
            await EnsureAsync<VehicleManufacturer>(orgId, 
                q => q.Where(x => x.Name == mfr.Name),
                () => new VehicleManufacturer { OrgUnitId = orgId, Name = mfr.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} vehicle manufacturers for org {OrgId}", VehicleCatalog.Manufacturers.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedVehicleModelsAsync(Guid orgId, CancellationToken ct = default)
    {
        var manufacturerDict = await db.VehicleManufacturers
            .Where(x => x.OrgUnitId == orgId)
            .ToDictionaryAsync(x => x.Name, x => x.Id, ct);
        var vehicleTypeDict = await db.VehicleTypes
            .Where(x => x.OrgUnitId == orgId)
            .ToDictionaryAsync(x => x.Name, x => x.Id, ct);
        var fuelTypeDict = await db.FuelTypes
            .Where(x => x.OrgUnitId == orgId)
            .ToDictionaryAsync(x => x.Name, x => x.Id, ct);

        foreach (var model in VehicleCatalog.Models)
        {
            if (!manufacturerDict.TryGetValue(model.Manufacturer, out var mfrId))
            {
                logger.LogWarning("Manufacturer {Manufacturer} not found for model {Model}", model.Manufacturer, model.Name);
                continue;
            }
            if (!vehicleTypeDict.TryGetValue(model.VehicleType, out var vtId))
            {
                logger.LogWarning("Vehicle type {VehicleType} not found for model {Model}", model.VehicleType, model.Name);
                continue;
            }
            if (!fuelTypeDict.TryGetValue(model.FuelType, out var ftId))
            {
                logger.LogWarning("Fuel type {FuelType} not found for model {Model}", model.FuelType, model.Name);
                continue;
            }

            await EnsureAsync<VehicleModel>(orgId, 
                q => q.Where(x => x.Name == model.Name && x.ManufactureId == mfrId),
                () => new VehicleModel
                {
                    OrgUnitId = orgId,
                    Name = model.Name,
                    ManufactureId = mfrId,
                    VehicleTypeId = vtId,
                    FuelTypeId = ftId,
                    Mileage = model.Mileage,
                }, ct);
        }
        logger.LogDebug("Seeded vehicle models for org {OrgId}", orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedMetricUnitTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var unit in MetricUnitCatalog.Units)
        {
            await EnsureAsync<MetricUnitType>(orgId, 
                q => q.Where(x => x.Name == unit.Name),
                () => new MetricUnitType { OrgUnitId = orgId, Name = unit.Name, SortName = unit.SortName }, ct);
        }
        logger.LogDebug("Seeded {Count} metric unit types for org {OrgId}", MetricUnitCatalog.Units.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedContractTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var ctItem in ContractCatalog.Types)
        {
            await EnsureAsync<ContractType>(orgId, 
                q => q.Where(x => x.Name == ctItem.Name),
                () => new ContractType { OrgUnitId = orgId, Name = ctItem.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} contract types for org {OrgId}", ContractCatalog.Types.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedInsuranceTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var insType in InsuranceCatalog.Types)
        {
            await EnsureAsync<InsuranceType>(orgId, 
                q => q.Where(x => x.Name == insType.Name),
                () => new InsuranceType { OrgUnitId = orgId, Name = insType.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} insurance types for org {OrgId}", InsuranceCatalog.Types.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedRideBookingTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var bt in RideBookingCatalog.Types)
        {
            await EnsureAsync<RideBookingType>(orgId, 
                q => q.Where(x => x.Name == bt.Name),
                () => new RideBookingType { OrgUnitId = orgId, Name = bt.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} ride booking types for org {OrgId}", RideBookingCatalog.Types.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedTransportShiftsAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var shift in TransportShiftCatalog.Shifts)
        {
            await EnsureAsync<TransportShift>(orgId, 
                q => q.Where(x => x.Name == shift.Name),
                () => new TransportShift { OrgUnitId = orgId, Name = shift.Name, StartFrom = shift.StartFrom, EndTime = shift.EndTime }, ct);
        }
        logger.LogDebug("Seeded {Count} transport shifts for org {OrgId}", TransportShiftCatalog.Shifts.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedTripSheetLineTypesAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var lst in TripSheetCatalog.LineTypes)
        {
            await EnsureAsync<TripSheetLineType>(orgId, 
                q => q.Where(x => x.Name == lst.Name),
                () => new TripSheetLineType { OrgUnitId = orgId, Name = lst.Name }, ct);
        }

        var lineTypeDict = await db.TripSheetLineTypes
            .Where(x => x.OrgUnitId == orgId)
            .ToDictionaryAsync(x => x.Name, x => x.Id, ct);
        var metricUnitDict = await db.MetricUnitTypes
            .Where(x => x.OrgUnitId == orgId)
            .ToDictionaryAsync(x => x.Name, x => x.Id, ct);

        foreach (var head in TripSheetCatalog.LineHeads)
        {
            if (!lineTypeDict.TryGetValue(head.LineType, out var lineTypeId))
            {
                logger.LogWarning("Line type {LineType} not found for head {HeadName}", head.LineType, head.Name);
                continue;
            }

            int? metricUnitId = null;
            if (!string.IsNullOrEmpty(head.MetricUnit) && metricUnitDict.TryGetValue(head.MetricUnit, out var muId))
            {
                metricUnitId = muId;
            }

            await EnsureAsync<TripSheetLineHead>(orgId, 
                q => q.Where(x => x.Name == head.Name && x.TripSheetLineTypeId == lineTypeId),
                () => new TripSheetLineHead
                {
                    OrgUnitId = orgId,
                    Name = head.Name,
                    TripSheetLineTypeId = lineTypeId,
                    MetricUnitTypeId = metricUnitId,
                    IsBookingReceipt = head.IsBookingReceipt,
                    NeedApproval = head.NeedApproval,
                    NeedBill = head.NeedBill,
                    IsExpenseHead = head.IsExpenseHead,
                    IsIncomeHead = head.IsIncomeHead,
                    IsLedgerRequired = head.IsLedgerRequired,
                    DefaultPaymentMethod = head.DefaultPaymentMethod,
                }, ct);
        }

        logger.LogDebug("Seeded trip sheet line types and heads for org {OrgId}", orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedInspectionHeadsAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var head in InspectionCatalog.Heads.Where(h => !h.CertificateRequired))
        {
            await EnsureAsync<VehicleInspectionHead>(orgId, 
                q => q.Where(x => x.Name == head.Name && !x.CertificateRequired),
                () => new VehicleInspectionHead
                {
                    OrgUnitId = orgId,
                    Name = head.Name,
                    CertificateRequired = false,
                    RecurringMonths = head.RecurringMonths,
                }, ct);
        }
        logger.LogDebug("Seeded inspection heads for org {OrgId}", orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedLicenseTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        foreach (var license in catalog.LicenseTypes)
        {
            await EnsureAsync<LicenseType>(orgId, 
                q => q.Where(x => x.Name == license.Name && x.CountryId == countryId),
                () => new LicenseType { OrgUnitId = orgId, CountryId = countryId, Name = license.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} license types for country {CountryCode}", catalog.LicenseTypes.Length, countryCode);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedDocumentTypesAsync(Guid orgId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        foreach (var doc in catalog.Documents)
        {
            await EnsureAsync<DocumentType>(orgId, 
                q => q.Where(x => x.Code == doc.Code),
                () => new DocumentType
                {
                    OrgUnitId = orgId,
                    Code = doc.Code,
                    Name = doc.Name,
                    Category = doc.Category,
                    IsRequired = doc.Required,
                    VerificationMethod = doc.VerificationMethod,
                    ValidationPattern = doc.ValidationPattern,
                    RequiresPhoto = doc.Category != DocumentCategory.Photograph,
                    SortOrder = GetDocumentSortOrder(doc.Category),
                }, ct);
        }
        logger.LogDebug("Seeded {Count} document types for country {CountryCode}", catalog.Documents.Length, countryCode);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedVehicleCertificateTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        foreach (var cert in catalog.Certificates)
        {
            await EnsureAsync<VehicleCertificateType>(orgId, 
                q => q.Where(x => x.Name == cert.CertName && x.CountryId == countryId),
                () => new VehicleCertificateType
                {
                    OrgUnitId = orgId,
                    CountryId = countryId,
                    Name = cert.CertName,
                    AuthorityName = cert.Authority,
                    IsDocumentRequired = cert.IsDocumentRequired,
                }, ct);
        }
        logger.LogDebug("Seeded {Count} certificate types for country {CountryCode}", catalog.Certificates.Length, countryCode);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedCertificateInspectionHeadsAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        var certTypeDict = await db.VehicleCertificateTypes
            .Where(x => x.OrgUnitId == orgId && x.CountryId == countryId)
            .ToDictionaryAsync(x => x.Name, x => x.Id, ct);

        foreach (var cert in catalog.Certificates)
        {
            if (!certTypeDict.TryGetValue(cert.CertName, out var certTypeId))
            {
                logger.LogWarning("Certificate type {CertName} not found for head {HeadName}", cert.CertName, cert.HeadName);
                continue;
            }

            await EnsureAsync<VehicleInspectionHead>(orgId, 
                q => q.Where(x => x.Name == cert.HeadName && x.CertificateRequired && x.CertificateTypeId == certTypeId),
                () => new VehicleInspectionHead
                {
                    OrgUnitId = orgId,
                    Name = cert.HeadName,
                    CertificateRequired = true,
                    RecurringMonths = cert.Months,
                    CertificateTypeId = certTypeId,
                }, ct);
        }
        logger.LogDebug("Seeded certificate inspection heads for country {CountryCode}", countryCode);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedInsuranceCompaniesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default)
    {
        var catalog = CountryCatalog.GetByCode(countryCode);
        foreach (var insurer in catalog.Insurers)
        {
            await EnsureAsync<InsuranceCompany>(orgId, 
                q => q.Where(x => x.Name == insurer.Name && x.CountryId == countryId),
                () => new InsuranceCompany { OrgUnitId = orgId, CountryId = countryId, Name = insurer.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} insurance companies for country {CountryCode}", catalog.Insurers.Length, countryCode);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedDriverPayoutHeadsAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var head in PayoutCatalog.DriverPayoutHeads)
        {
            await EnsureAsync<DriverPayoutHead>(orgId, 
                q => q.Where(x => x.Name == head.Name),
                () => new DriverPayoutHead { OrgUnitId = orgId, Name = head.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} driver payout heads for org {OrgId}", PayoutCatalog.DriverPayoutHeads.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedVehiclePayoutHeadsAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var head in PayoutCatalog.VehiclePayoutHeads)
        {
            await EnsureAsync<VehiclePayoutHead>(orgId, 
                q => q.Where(x => x.Name == head.Name),
                () => new VehiclePayoutHead { OrgUnitId = orgId, Name = head.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} vehicle payout heads for org {OrgId}", PayoutCatalog.VehiclePayoutHeads.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedDriverPayoutPlanAsync(Guid orgId, CancellationToken ct = default)
    {
        var driverPlan = await EnsureAsync<DriverPayoutPlan>(orgId, 
            q => q.Where(x => x.Name == "Default Driver Plan"),
            () => new DriverPayoutPlan
            {
                OrgUnitId = orgId,
                Name = "Default Driver Plan",
                IsDefault = true,
                PayoutFrequency = PayoutFrequencyEnum.Monthly,
                PayoutDay = 1,
            }, ct);

        var planHeadMap = new (string HeadName, PayoutBasisEnum Basis, PayoutFrequencyEnum Frequency)[]
        {
            ("Fixed Salary", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Per Km Incentive", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
            ("Booking Incentive", PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly),
            ("Attendance Bonus", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Night Shift Allowance", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        };

        foreach (var (headName, basis, frequency) in planHeadMap)
        {
            var headId = await db.DriverPayoutHeads
                .Where(x => x.OrgUnitId == orgId && x.Name == headName)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(ct);
            if (!headId.HasValue) continue;
            await EnsureDriverPayoutPlanHeadAsync(orgId, driverPlan.Id, headId.Value, basis, frequency, ct);
        }

        logger.LogDebug("Seeded driver payout plan for org {OrgId}", orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedVehiclePayoutPlanAsync(Guid orgId, CancellationToken ct = default)
    {
        var vehiclePlan = await EnsureAsync<VehiclePayoutPlan>(orgId, 
            q => q.Where(x => x.Name == "Default Vehicle Plan"),
            () => new VehiclePayoutPlan { OrgUnitId = orgId, Name = "Default Vehicle Plan", IsDefault = true }, ct);

        var planHeadMap = new (string HeadName, PayoutBasisEnum Basis, PayoutFrequencyEnum Frequency)[]
        {
            ("Lease Share", PayoutBasisEnum.LeaseShare, PayoutFrequencyEnum.Monthly),
            ("Revenue Share", PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly),
            ("Fixed Lease Rent", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Per Km Revenue", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
            ("Maintenance Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
            ("Insurance Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        };

        foreach (var (headName, basis, frequency) in planHeadMap)
        {
            var headId = await db.VehiclePayoutHeads
                .Where(x => x.OrgUnitId == orgId && x.Name == headName)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(ct);
            if (!headId.HasValue) continue;
            await EnsureVehiclePayoutPlanHeadAsync(orgId, vehiclePlan.Id, headId.Value, basis, frequency, ct);
        }

        logger.LogDebug("Seeded vehicle payout plan for org {OrgId}", orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedRentalPlansAsync(Guid orgId, CancellationToken ct = default)
    {
        var vehicleModels = await db.VehicleModels
            .Where(x => x.OrgUnitId == orgId)
            .ToListAsync(ct);

        foreach (var plan in RentalCatalog.Plans)
        {
            var matchingModels = vehicleModels.Where(m => m.Name.Contains(plan.VehicleModelName)).ToList();
            if (!matchingModels.Any())
            {
                logger.LogDebug("No matching vehicle model found for {ModelName}, skipping rental plan {PlanName}", plan.VehicleModelName, plan.Name);
                continue;
            }

            foreach (var model in matchingModels)
            {
                var rate = plan.BaseRate * plan.RateMultiplier;
                var deposit = plan.SecurityDeposit * plan.RateMultiplier;

                await EnsureAsync<RentalPlan>(orgId, 
                    q => q.Where(x => x.VehicleModelId == model.Id && x.PlanType == plan.PlanType),
                    () => new RentalPlan
                    {
                        OrgUnitId = orgId,
                        VehicleModelId = model.Id,
                        PlanType = plan.PlanType,
                        Duration = plan.Duration,
                        Rate = rate,
                        SecurityDeposit = deposit,
                        CurrencyCode = plan.CurrencyCode,
                        EnergyIncluded = plan.EnergyIncluded,
                        IncludesMaintenance = plan.IncludesMaintenance,
                        IncludesInsurance = plan.IncludesInsurance,
                        MinLeaseMonths = plan.PlanType == RentalPlanType.Lease ? 6 : null,
                        MaxLeaseMonths = plan.PlanType == RentalPlanType.Lease ? 24 : null,
                        InstallmentGenerationMode = plan.PlanType == RentalPlanType.Lease ? InstallmentGenerationMode.Rolling : InstallmentGenerationMode.Rolling,
                        LateFeeRatePerDay = plan.PlanType == RentalPlanType.Lease ? rate * 0.05m : 0m,
                        LateFeeGraceDays = plan.PlanType == RentalPlanType.Lease ? 2 : 0,
                    }, ct);
            }
        }
        logger.LogDebug("Seeded rental plans for org {OrgId}", orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedRideServiceProvidersAsync(Guid orgId, CancellationToken ct = default)
    {
        foreach (var rsp in DemoCatalog.RideServiceProviders)
        {
            await EnsureAsync<RideServiceProvider>(orgId, 
                q => q.Where(x => x.Name == rsp.Name),
                () => new RideServiceProvider { OrgUnitId = orgId, Name = rsp.Name }, ct);
        }
        logger.LogDebug("Seeded {Count} ride service providers for org {OrgId}", DemoCatalog.RideServiceProviders.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    public async Task SeedServiceLocationsAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default)
    {
        foreach (var loc in DemoCatalog.ServiceLocations_IN)
        {
            await EnsureAsync<ServiceLocation>(orgId, 
                q => q.Where(x => x.Name == loc.Name && x.OrgBranchId == orgBranchId),
                () => new ServiceLocation
                {
                    OrgUnitId = orgId,
                    OrgBranchId = orgBranchId,
                    Name = loc.Name,
                    Address = loc.Address,
                    City = loc.City,
                    Phone = loc.Phone,
                    Email = loc.Email,
                    Latitude = loc.Latitude,
                    Longitude = loc.Longitude,
                    OperatingHours = loc.OperatingHours,
                }, ct);
        }
        logger.LogDebug("Seeded {Count} service locations for org {OrgId}", DemoCatalog.ServiceLocations_IN.Length, orgId);
        await db.SaveChangesAsync(ct);
    }

    // ---------- helpers ----------

    private async Task<T> EnsureAsync<T>(
        Guid orgId,
        Func<IQueryable<T>, IQueryable<T>> scopedQuery,
        Func<T> create,
        CancellationToken ct) where T : OrgEntityAudit
        => await SeedHelper.EnsureAsync(db, scopedQuery(SeedHelper.ForOrg<T>(db, orgId)), create, ct);

    private async Task EnsureDriverPayoutPlanHeadAsync(Guid orgId, int planId, int headId, PayoutBasisEnum basis, PayoutFrequencyEnum frequency, CancellationToken ct)
    {
        var existing = await db.Set<DriverPayoutPlanHead>()
            .AnyAsync(x => x.OrgUnitId == orgId && x.PlanId == planId && x.HeadId == headId, ct);
        if (existing) return;

        var entity = new DriverPayoutPlanHead { OrgUnitId = orgId, PlanId = planId, HeadId = headId, BasedOn = basis, Frequency = frequency };
        db.Add(entity);
    }

    private async Task EnsureVehiclePayoutPlanHeadAsync(Guid orgId, int planId, int headId, PayoutBasisEnum basis, PayoutFrequencyEnum frequency, CancellationToken ct)
    {
        var existing = await db.Set<VehiclePayoutPlanHead>()
            .AnyAsync(x => x.OrgUnitId == orgId && x.PlanId == planId && x.HeadId == headId, ct);
        if (existing) return;

        var entity = new VehiclePayoutPlanHead { OrgUnitId = orgId, PlanId = planId, HeadId = headId, BasedOn = basis, Frequency = frequency };
        db.Add(entity);
    }

    private static int GetDocumentSortOrder(DocumentCategory category) => category switch
    {
        DocumentCategory.IdentityProof => 1,
        DocumentCategory.DrivingLicense => 2,
        DocumentCategory.AddressProof => 3,
        DocumentCategory.VehicleRelated => 4,
        DocumentCategory.IncomeProof => 5,
        DocumentCategory.EmploymentProof => 6,
        DocumentCategory.Photograph => 7,
        DocumentCategory.Other => 8,
        _ => 99,
    };
}