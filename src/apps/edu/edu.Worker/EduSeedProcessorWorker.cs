using Edu.BAL.Seed;
using Edu.Infra.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Infra;
using Shared.Worker;

namespace Edu.Worker;

/// <summary>
/// Consumes EduSeedReq from outbox and performs actual org seeding.
/// Runs under system-for-tenant context with proper org resolution.
/// </summary>
public sealed class EduSeedProcessorWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<EduSeedProcessorWorker> logger,
    IConfiguration configuration) : OutboxMessageWorker<AppDbContext, EduSeedReq>(scopeFactory, logger, configuration)
{
    protected override string Destination => "edu-seed-processor";
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(configuration.GetValue("Worker__EduSeedProcessorPollSeconds", 10));
    protected override int BatchSize => configuration.GetValue("Worker__EduSeedProcessorBatchSize", 20);
    protected override int MaxRetries => 5;
    protected override int BaseRetryDelayMinutes => 1;

    protected override async Task ProcessMessageAsync(IServiceProvider services, EduSeedReq payload, OutboxMessage message, CancellationToken ct)
    {
        if (!Configuration.GetValue("Seed__Enabled", true))
        {
            throw new InvalidOperationException("Seeding disabled by configuration (Seed__Enabled=false)");
        }

        var tenant = services.GetRequiredService<ITenantContext>();

        tenant.Clear();
        tenant.SetSystemForTenantContext(payload.OrgId, Guid.Empty, RoboUser.UserId);

        var seeder = services.GetRequiredService<IEduMasterSeeder>();
        await seeder.SeedOrgAsync(payload.OrgId, ct);

        Logger.LogInformation("EduSeedProcessorWorker completed seeding for org {OrgId}", payload.OrgId);
    }
}