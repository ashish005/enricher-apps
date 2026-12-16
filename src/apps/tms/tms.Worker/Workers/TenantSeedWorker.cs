using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Shared.Core;
using Shared.Infra;
using Shared.Worker;
using TMS.BAL.Services;
using TMS.Infra.Persistence;

namespace TMS.Worker.Workers;

/// <summary>
/// Consumes TenantSeedReq from outbox and performs actual branch seeding.
/// Runs under system-for-tenant context with proper branch resolution.
/// </summary>
public sealed class TenantSeedWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<TenantSeedWorker> logger,
    IConfiguration configuration) : OutboxProcessor<AppDbContext, SeedReq>(scopeFactory, logger, configuration)
{
    protected override string Destination => "tenant-seed-worker";
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(configuration.GetValue("Worker__TenantSeedPollSeconds", 10));
    protected override int BatchSize => configuration.GetValue("Worker__TenantSeedBatchSize", 20);
    protected override int MaxRetries => 5;
    protected override int BaseRetryDelayMinutes => 1;

    protected override async Task ProcessAsync(IServiceProvider services, SeedReq payload, OutboxMessage message, CancellationToken ct)
    {
        var seedService = services.GetRequiredService<ITenantSeedService>();
        await seedService.SeedBranchAsync(payload, ct);

        Logger.LogInformation("TenantSeedWorker completed seeding for branch {BranchId} (org {OrgId})",
            payload.OrgBranchId, payload.OrgId);
    }
}