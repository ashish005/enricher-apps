using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.Options;

/// <summary>
/// Catalog-based seeder for TMS master data.
/// Seeds all relevant/related entities atomically when creating a tenant.
/// Follows the same pattern as enricher-ai-extension's ICatalogSeeder.
/// </summary>
public interface ICatalogSeeder
{
    /// <summary>Seeds Tier G fuel types.</summary>
    Task SeedFuelTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G vehicle types.</summary>
    Task SeedVehicleTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G vehicle manufacturers.</summary>
    Task SeedVehicleManufacturersAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G vehicle models.</summary>
    Task SeedVehicleModelsAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G metric unit types.</summary>
    Task SeedMetricUnitTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G contract types.</summary>
    Task SeedContractTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G insurance types.</summary>
    Task SeedInsuranceTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G ride booking types.</summary>
    Task SeedRideBookingTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G transport shifts.</summary>
    Task SeedTransportShiftsAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G trip sheet line types and heads.</summary>
    Task SeedTripSheetLineTypesAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier G inspection heads (non-certificate).</summary>
    Task SeedInspectionHeadsAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier C license types for a country.</summary>
    Task SeedLicenseTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);

    /// <summary>Seeds Tier C document types for a country.</summary>
    Task SeedDocumentTypesAsync(Guid orgId, string countryCode, CancellationToken ct = default);

    /// <summary>Seeds Tier C vehicle certificate types for a country.</summary>
    Task SeedVehicleCertificateTypesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);

    /// <summary>Seeds Tier C certificate inspection heads for a country.</summary>
    Task SeedCertificateInspectionHeadsAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);

    /// <summary>Seeds Tier C insurance companies for a country.</summary>
    Task SeedInsuranceCompaniesAsync(Guid orgId, int countryId, string countryCode, CancellationToken ct = default);

    /// <summary>Seeds Tier O driver payout heads.</summary>
    Task SeedDriverPayoutHeadsAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier O vehicle payout heads.</summary>
    Task SeedVehiclePayoutHeadsAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier O driver payout plan and heads.</summary>
    Task SeedDriverPayoutPlanAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier O vehicle payout plan and heads.</summary>
    Task SeedVehiclePayoutPlanAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier O rental plans.</summary>
    Task SeedRentalPlansAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier O ride service providers.</summary>
    Task SeedRideServiceProvidersAsync(Guid orgId, CancellationToken ct = default);

    /// <summary>Seeds Tier O service locations for India.</summary>
    Task SeedServiceLocationsAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default);
}