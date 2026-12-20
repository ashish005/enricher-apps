using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Shared.Core;

namespace TMS.BAL.Services;

public sealed partial class SeedTenantService
{
    public async Task SeedGlobalMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        await catalogSeeder.SeedFuelTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedVehicleTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedVehicleManufacturersAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedVehicleModelsAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedMetricUnitTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedContractTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedInsuranceTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedRideBookingTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedTransportShiftsAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedTripSheetLineTypesAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedInspectionHeadsAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);

        logger.LogDebug("Tier G global masters seeded for org {OrgId}", request.OrgId);
    }
}