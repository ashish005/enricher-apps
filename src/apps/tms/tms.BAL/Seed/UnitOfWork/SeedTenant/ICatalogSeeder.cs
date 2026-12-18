using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Shared.Core;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

/// <summary>
/// Catalog-based seeder for TMS master data.
/// Each SeedXxxAsync method loads existing entities into a dictionary keyed by natural key,
/// upserts catalog definitions, and returns the dictionary for downstream FK lookups.
/// No SaveChangesAsync inside individual seeders — caller commits atomically.
/// Follows enricher-ai-extension's ICatalogSeeder pattern.
/// </summary>
public interface ICatalogSeeder
{
    Task<Dictionary<string, FuelType>> SeedFuelTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, VehicleType>> SeedVehicleTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, VehicleManufacturer>> SeedVehicleManufacturersAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, VehicleModel>> SeedVehicleModelsAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, MetricUnitType>> SeedMetricUnitTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, ContractType>> SeedContractTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, InsuranceType>> SeedInsuranceTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, RideBookingType>> SeedRideBookingTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, TransportShift>> SeedTransportShiftsAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, TripSheetLineType>> SeedTripSheetLineTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, VehicleInspectionHead>> SeedInspectionHeadsAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, LicenseType>> SeedLicenseTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);
    Task<Dictionary<string, DocumentType>> SeedDocumentTypesAsync(Guid orgId, string countryCode, CancellationToken ct = default);
    Task<Dictionary<string, VehicleCertificateType>> SeedVehicleCertificateTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);
    Task<Dictionary<string, VehicleInspectionHead>> SeedCertificateInspectionHeadsAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);
    Task<Dictionary<string, InsuranceCompany>> SeedInsuranceCompaniesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);
    Task<Dictionary<string, DriverPayoutHead>> SeedDriverPayoutHeadsAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, VehiclePayoutHead>> SeedVehiclePayoutHeadsAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, DriverPayoutPlan>> SeedDriverPayoutPlanAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, VehiclePayoutPlan>> SeedVehiclePayoutPlanAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, RentalPlan>> SeedRentalPlansAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, RideServiceProvider>> SeedRideServiceProvidersAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, ServiceLocation>> SeedServiceLocationsAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default);
}

public sealed partial class CatalogSeeder(
    AppDbContext db,
    ILogger<CatalogSeeder> logger) : ICatalogSeeder
{
}