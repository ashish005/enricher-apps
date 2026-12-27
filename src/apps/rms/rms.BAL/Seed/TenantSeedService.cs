using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RMS.BAL.Seed.UnitOfWork.SeedTenant;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;

namespace RMS.BAL.Services;

public sealed partial class SeedTenantService(
    IAppDbContext db,
    ITenantContext tenantContext,
    ICatalogSeeder catalogSeeder,
    ITimeZoneService clock,
    ILogger<SeedTenantService> logger,
    IConfiguration configuration) : global::ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        logger.LogInformation("RMS seed started for org {OrgId} branch {BranchId}", request.OrgId, request.OrgBranchId);

        // Set tenant context so AuditInterceptor populates OrgUnitId/OrgBranchId automatically.
        if (!tenantContext.IsInitialized)
            tenantContext.SetSystemForTenantContext(request.OrgId, request.OrgBranchId, RoboUser.UserId);

        var orgId = request.OrgId;
        var branchId = request.OrgBranchId;

        // Org catalogs: master types (keyed by Code) — no SaveChanges inside individual seeders
        await catalogSeeder.SeedProjectTypesAsync(orgId, ct);
        await catalogSeeder.SeedProjectCategoriesAsync(orgId, ct);
        await catalogSeeder.SeedProjectDivisionsAsync(orgId, ct);
        await catalogSeeder.SeedProjectBillingTypesAsync(orgId, ct);
        await catalogSeeder.SeedProjectResourceTypesAsync(orgId, ct);

        // Org catalogs: default workflow + phases
        await catalogSeeder.SeedOrgWorkflowsAsync(orgId, branchId, ct);

        // Single atomic commit
        await db.SaveChangesAsync(ct);

        logger.LogInformation("RMS seed completed for org {OrgId} branch {BranchId}", request.OrgId, request.OrgBranchId);
    }
}
