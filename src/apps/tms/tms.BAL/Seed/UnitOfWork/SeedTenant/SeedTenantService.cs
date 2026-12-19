using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using TMS.Infra.Persistence;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant;

public interface ISeedTenantService
{
    Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default);
}

public sealed partial class SeedTenantService(
    AppDbContext db,
    ICatalogSeeder catalogSeeder,
    IConfiguration configuration,
    ILogger<SeedTenantService> logger) : ISeedTenantService
{
    public async Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default)
    {
        if (!configuration.GetValue("Seed__Enabled", true))
        {
            logger.LogDebug("Seeding disabled by configuration (Seed__Enabled=false)");
            return;
        }

        logger.LogInformation("Starting master seeding for org {OrgId}, branch {BranchId}, country {CountryCode}",
            request.OrgId, request.OrgBranchId, request.CountryCode);

        // Retry-enabled execution strategy does not support direct BeginTransaction;
        // run the whole unit as a retriable operation.
        var strategy = db.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                // Tier G: Global masters (once per org)
                await SeedGlobalMastersAsync(request, cancellationToken);

                // Tier C: Country-specific masters (once per org+country)
                await SeedCountryMastersAsync(request, cancellationToken);

                // Tier O: Demo data (env-gated)
                await SeedDemoMastersAsync(request, cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                logger.LogInformation("Completed master seeding for org {OrgId}, branch {BranchId}, country {CountryCode}",
                    request.OrgId, request.OrgBranchId, request.CountryCode);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                logger.LogError(ex, "Master seeding failed for org {OrgId}, branch {BranchId}", request.OrgId, request.OrgBranchId);
                throw;
            }
        });
    }
}