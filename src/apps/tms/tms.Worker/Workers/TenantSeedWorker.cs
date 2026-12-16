using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Infra;
using Shared.Worker;
using Tms.BAL.Services;
using Tms.Infra.Persistence;

namespace Tms.Worker.Workers;

/// <summary>
/// Consumes TenantSeedReq from outbox and performs actual branch seeding.
/// Runs under system-for-tenant context with proper branch resolution.
/// </summary>
public sealed class TenantSeedWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<TenantSeedWorker> logger,
    IConfiguration configuration) : OutboxMessageWorker<AppDbContext, SeedReq>(scopeFactory, logger, configuration)
{
    protected override string Destination => "tenant-seed-worker";
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(configuration.GetValue("Worker__TenantSeedPollSeconds", 10));
    protected override int BatchSize => configuration.GetValue("Worker__TenantSeedBatchSize", 20);
    protected override int MaxRetries => 5;
    protected override int BaseRetryDelayMinutes => 1;

    protected override async Task ProcessMessageAsync(IServiceProvider services, SeedReq payload, OutboxMessage message, CancellationToken ct)
    {
        if (!Configuration.GetValue("Seed__Enabled", true))
        {
            throw new InvalidOperationException("Seeding disabled by configuration (Seed__Enabled=false)");
        }

        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();

        tenant.Clear();
        tenant.SetSystemForTenantContext(payload.OrgId, payload.OrgBranchId, RoboUser.UserId);

        var branch = await db.OrgBranches.FirstOrDefaultAsync(b => b.Id == payload.OrgBranchId, ct);
        if (branch is not null)
        {
            tenant.SetLocationContext(branch.CountryId, branch.TimeZoneId);
        }

        var seedService = services.GetRequiredService<ITenantSeedService>();
        await seedService.SeedBranchAsync(payload, ct);

        Logger.LogInformation("TenantSeedWorker completed seeding for branch {BranchId} (org {OrgId})",
            payload.OrgBranchId, payload.OrgId);
    }
}