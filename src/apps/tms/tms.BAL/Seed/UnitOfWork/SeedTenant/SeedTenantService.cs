using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using TMS.Infra.Persistence;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public interface ISeedTenantService
{
    Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default);
}

public sealed partial class SeedTenantService(
    IAppDbContext db,
    ICatalogSeeder catalogSeeder,
    IConfiguration configuration,
    ILogger<SeedTenantService> logger) : ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting master seeding for org {OrgId}, branch {BranchId}, country {CountryCode}",
            request.OrgId, request.OrgBranchId, request.CountryCode);

        // ExecuteStrategyAsync wraps the unit in the retrying execution strategy AND a
        // user-initiated transaction, which NpgsqlRetryingExecutionStrategy otherwise rejects.
        await db.ExecuteStrategyAsync(async ct =>
        {
            // Tier G: Global masters (once per org)
            await SeedGlobalMastersAsync(request, ct);

            // Tier C: Country-specific masters (once per org+country)
            await SeedCountryMastersAsync(request, ct);

            // Tier O: Demo data (env-gated)
            await SeedDemoMastersAsync(request, ct);
        }, cancellationToken);

        logger.LogInformation("Completed master seeding for org {OrgId}, branch {BranchId}, country {CountryCode}",
            request.OrgId, request.OrgBranchId, request.CountryCode);
    }
}