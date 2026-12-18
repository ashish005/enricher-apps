using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.SeedRequest;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class SeedTenantService
{
    public async Task SeedGlobalMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        await catalogSeeder.SeedFuelTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedVehicleTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedVehicleManufacturersAsync(request.OrgId, ct);
        await catalogSeeder.SeedVehicleModelsAsync(request.OrgId, ct);
        await catalogSeeder.SeedMetricUnitTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedContractTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedInsuranceTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedRideBookingTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedTransportShiftsAsync(request.OrgId, ct);
        await catalogSeeder.SeedTripSheetLineTypesAsync(request.OrgId, ct);
        await catalogSeeder.SeedInspectionHeadsAsync(request.OrgId, ct);

        logger.LogDebug("Tier G global masters seeded for org {OrgId}", request.OrgId);
    }
}