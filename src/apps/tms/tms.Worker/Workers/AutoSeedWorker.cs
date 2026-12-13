using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infra;
using TMS.DomainEntities;
using Tms.BAL.Services;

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
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__AutoSeedMinutes", 5));

    protected override async Task OnCycleStartAsync(IServiceProvider services, CancellationToken ct)
    {
        if (!configuration.GetValue("Seed__Enabled", true)) return;

        var tenant = services.GetRequiredService<ITenantContext>();
        var seed = services.GetRequiredService<ITenantSeedService>();
        tenant.Clear();
        tenant.SetSystemContext();
        try
        {
            await seed.EnsureCountryReferenceAsync(ct);
        }
        finally
        {
            tenant.Clear();
        }
    }

    protected override async Task ExecuteForBranchAsync(IServiceProvider services, OrgBranch branch, CancellationToken ct)
    {
        if (branch.SeedAppliedAt is not null) return;

        var seed = services.GetRequiredService<ITenantSeedService>();
        await seed.SeedBranchAsync(branch.OrgUnitId, branch.Id, branch.CountryId, ct);
    }
}
