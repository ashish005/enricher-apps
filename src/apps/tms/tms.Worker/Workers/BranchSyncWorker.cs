using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infra;
using Shared.Worker;
using Tms.BAL.Services;

namespace Tms.Worker.Workers;

/// <summary>Polls enricher-ai-extension branches into OrgBranch reference rows (Phase 3.2).</summary>
public sealed class BranchSyncWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<BranchSyncWorker> logger,
    IConfiguration configuration) : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval =>
        TimeSpan.FromMinutes(configuration.GetValue("Worker__BranchSyncMinutes", 60));

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var tenant = services.GetRequiredService<ITenantContext>();
        var sync = services.GetRequiredService<IBranchSyncService>();

        tenant.Clear();
        tenant.SetSystemContext();
        try
        {
            await sync.SyncBranchesAsync(ct);
        }
        finally
        {
            tenant.Clear();
        }
    }
}
