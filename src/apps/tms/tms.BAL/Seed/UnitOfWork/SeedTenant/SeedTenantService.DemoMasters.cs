using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using TMS.BAL.Seed.UnitOfWork.SeedTenant.SeedRequest;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public sealed partial class SeedTenantService
{
    public async Task SeedDemoMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        if (!configuration.GetValue("Seed__DemoEnabled", false))
        {
            logger.LogDebug("Demo seeding disabled by configuration (Seed__DemoEnabled=false)");
            return;
        }

        await catalogSeeder.SeedDriverPayoutHeadsAsync(request.OrgId, ct);
        await catalogSeeder.SeedVehiclePayoutHeadsAsync(request.OrgId, ct);
        await catalogSeeder.SeedDriverPayoutPlanAsync(request.OrgId, ct);
        await catalogSeeder.SeedVehiclePayoutPlanAsync(request.OrgId, ct);
        await catalogSeeder.SeedRentalPlansAsync(request.OrgId, ct);
        await catalogSeeder.SeedRideServiceProvidersAsync(request.OrgId, ct);

        if (request.CountryCode == "IN")
        {
            await catalogSeeder.SeedServiceLocationsAsync(request.OrgId, request.OrgBranchId, ct);
        }

        logger.LogDebug("Tier O demo masters seeded for org {OrgId}, branch {BranchId}", request.OrgId, request.OrgBranchId);
    }
}