using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;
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
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(configuration.GetValue("Worker__BranchSeedMinutes", 100));
    protected override int BatchSize => configuration.GetValue("Worker__BranchSeedBatchSize", 50);

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<IAppDbContext>();
        var securityContextBuilder = services.GetRequiredService<IMessageSecurityContextBuilder>();
        var seedService = services.GetRequiredService<ITenantSeedService>();

        var branches = await db.Set<OrgBranch>()
            .Where(b => !b.IsDeleted && b.SeedStatusEnum != SeedStatus.Seeded)
            .Take(BatchSize)
            .ToListAsync(ct);

        if (branches.Count == 0)
        {
            logger.LogDebug("No unseeded branches found");
            return;
        }

        foreach (var branch in branches)
        {
            var envelope = MessageEnvelopeFactory.Create(
                new SeedReq { OrgId = branch.OrgUnitId, OrgBranchId = branch.Id },
                orgId: branch.OrgUnitId,
                orgBranchId: branch.Id,
                actorType: MessageActorType.System,
                userId: RoboUser.UserId);

            try
            {
                await securityContextBuilder.InitializeAsync(envelope, ct);
                await seedService.SeedBranchAsync(envelope.Payload, ct);
                logger.LogInformation("Branch {BranchId} seeded (org {OrgId})", branch.Id, branch.OrgUnitId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Branch seed failed for branch {BranchId} (org {OrgId})", branch.Id, branch.OrgUnitId);
            }
            finally
            {
                var tenant = services.GetRequiredService<ITenantContext>();
                tenant.Clear();
            }
        }
    }
}
