using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;
using Shared.Core;

namespace TMS.BAL.Services;

public sealed partial class SeedTenantService
{
    public async Task SeedDemoMastersAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        // if (!configuration.GetValue("Seed__DemoEnabled", false))
        // {
        //     logger.LogDebug("Demo seeding disabled by configuration (Seed__DemoEnabled=false)");
        //     return;
        // }

        await catalogSeeder.SeedDriverPayoutHeadsAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedVehiclePayoutHeadsAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedDriverPayoutPlanAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedVehiclePayoutPlanAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedRentalPlansAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);
        await catalogSeeder.SeedRideServiceProvidersAsync(request.OrgId, ct);
        await db.SaveChangesAsync(ct);

        if (request.CountryCode == "IN")
        {
            await catalogSeeder.SeedServiceLocationsAsync(request.OrgId, request.OrgBranchId, ct);
            await db.SaveChangesAsync(ct);
        }

        logger.LogDebug("Tier O demo masters seeded for org {OrgId}, branch {BranchId}", request.OrgId, request.OrgBranchId);
    }
}