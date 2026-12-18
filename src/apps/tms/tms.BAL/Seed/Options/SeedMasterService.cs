using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using TMS.Infra.Persistence;

namespace TMS.BAL.Seed.Options;

public interface ISeedMasterService
{
    Task SeedAllAsync(SeedMasterReq request, CancellationToken ct = default);
}

public sealed partial class SeedMasterService(
    AppDbContext db,
    ICatalogSeeder catalogSeeder,
    IConfiguration configuration,
    ILogger<SeedMasterService> logger) : ISeedMasterService
{
    public async Task SeedAllAsync(SeedMasterReq request, CancellationToken ct = default)
    {
        if (!configuration.GetValue("Seed__Enabled", true))
        {
            logger.LogDebug("Seeding disabled by configuration (Seed__Enabled=false)");
            return;
        }

        logger.LogInformation("Starting master seeding for org {OrgId}, branch {BranchId}, country {CountryCode}",
            request.OrgId, request.OrgBranchId, request.CountryCode);

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            // Tier G: Global masters (once per org)
            await SeedGlobalMastersAsync(request, ct);

            // Tier C: Country-specific masters (once per org+country)
            await SeedCountryMastersAsync(request, ct);

            // Tier O: Demo data (env-gated)
            await SeedDemoMastersAsync(request, ct);

            await transaction.CommitAsync(ct);

            logger.LogInformation("Completed master seeding for org {OrgId}, branch {BranchId}, country {CountryCode}",
                request.OrgId, request.OrgBranchId, request.CountryCode);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(ct);
            logger.LogError(ex, "Master seeding failed for org {OrgId}, branch {BranchId}", request.OrgId, request.OrgBranchId);
            throw;
        }
    }
}