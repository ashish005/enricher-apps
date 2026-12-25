using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services.Abstraction;
using Shared.Worker;
using TMS.BAL.Services;
using TMS.DomainEntities;

namespace TMS.Worker.Workers;

/// <summary>
/// Branch seed worker: on each cycle finds unseeded branches, rebuilds the tenant
/// security context from a system envelope via <see cref="IMessageSecurityContextBuilder"/>,
/// then delegates to <see cref="ITenantSeedService"/> for idempotent per-branch seeding.
/// </summary>
public sealed class BranchSeedWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<BranchSeedWorker> logger,
    IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(BranchSeedWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(configuration.GetValue("Worker__BranchSeedMinutes", 10));
    protected override int BatchSize => configuration.GetValue("Worker__BranchSeedBatchSize", 50);

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<IAppDbContext>();
        var seedHelper = services.GetRequiredService<SeedHelper>();

        var branches = await db.Set<OrgBranch>()
            .Where(b => !b.IsDeleted && b.SeedStatusEnum != SeedStatus.Seeded)
            .Take(BatchSize)
            .ToListAsync(ct);

        logger.LogInformation("Found {BranchCount} unseeded branches", branches.Count);

        if (branches.Count == 0)
        {
            logger.LogDebug("No unseeded branches found");
            return;
        }

        foreach (var branch in branches)
        {
            var request = new SeedReq { OrgId = branch.OrgUnitId, OrgBranchId = branch.Id, ApplyDemoSeed = branch.ApplyDemoSeed };
            logger.LogInformation(
                "Processing branch {BranchId}: OrgId={OrgId}, SeedStatusEnum={SeedStatusEnum}, SeedApplied={SeedApplied}",
                branch.Id, branch.OrgUnitId, branch.SeedStatusEnum, branch.SeedApplied);

            try
            {
                await seedHelper.SeedBranchAsync(request, async (req, ctx) =>
                {
                    logger.LogInformation(
                        "onSeed invoked: OrgId={OrgId}, OrgBranchId={OrgBranchId}, CountryCode={CountryCode}, CurrencyCode={CurrencyCode}, TimeZoneId={TimeZoneId}, EnableDemo={EnableDemo}",
                        req.OrgId, req.OrgBranchId, req.CountryCode, req.CurrencyCode, req.TimeZoneId, req.EnableDemo);

                    var seeder = services.GetRequiredService<ISeedTenantService>();
                    await seeder.SeedTenantAsync(req, ctx);

                    logger.LogInformation("SeedTenantAsync completed for OrgId={OrgId}, OrgBranchId={OrgBranchId}", req.OrgId, req.OrgBranchId);
                }, ct);
                logger.LogInformation("Branch {BranchId} seeded (org {OrgId})", branch.Id, branch.OrgUnitId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Branch seed failed for branch {BranchId} (org {OrgId}). Inner: {Inner}", branch.Id, branch.OrgUnitId, ex.InnerException?.Message ?? "none");
            }
            finally
            {
            }
        }
    }
}
