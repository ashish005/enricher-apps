using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infra;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Shared.Core.Entities;

namespace Tms.Worker.Workers;

/// <summary>
/// Automatic per-branch seeding (Phase 5.1): ensures country reference rows, then seeds
/// every branch whose SeedAppliedAt is null (idempotent; failures retry next cycle).
/// Disabled entirely when Seed__Enabled=false.
/// </summary>
public sealed class AutoSeedWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<AutoSeedWorker> logger,
    IConfiguration configuration) : TenantBranchWorkerBase(scopeFactory, logger)
{
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(5);
    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
    {
        if (branch.SeedAppliedAt is not null) return;

        var seed = services.GetRequiredService<ITenantSeedService>();
        await seed.SeedBranchAsync(new SeedReq { OrgId = branch.OrgUnitId, OrgBranchId = branch.Id }, ct);
    }
}
