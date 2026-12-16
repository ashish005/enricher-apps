using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Core.Enums;
using Shared.Infra;

namespace Shared.Worker;

/// <summary>
/// Consumes TenantSeedReq from outbox and performs actual branch seeding.
/// Runs under system-for-tenant context with proper branch resolution.
/// </summary>
public sealed class OutboxMessageWorker(IServiceScopeFactory scopeFactory, ILogger<OutboxMessageWorker> logger, IConfiguration configuration) : ResilientWorker(scopeFactory, logger)
{
    private readonly int _batchSize = 100;
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(configuration.GetValue("Worker__TenantSeedPollSeconds", 10));
    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        if (!configuration.GetValue("Seed__Enabled", true))
        {
            return;
        }

        var db = services.GetRequiredService<AppDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();
        var timeService = services.GetRequiredService<ITimeZoneService>();

        var now = timeService.UtcNow;

        await db.Database.CreateExecutionStrategy().ExecuteAsync(async ct =>
        {
            var messages = await db.Set<OutboxMessage>()
                .Where(m => m.Status == OutboxStatus.Pending
                    && (m.NextRetryAt == null || m.NextRetryAt <= now))
                .OrderBy(m => m.Priority)
                .ThenBy(m => m.CreatedAt)
                .Take(_batchSize)
                .ToListAsync(ct);

            if (messages.Count == 0)
                return;

            foreach (var message in messages)
            {
                try
                {
                    // var seedReq = System.Text.Json.JsonSerializer.Deserialize<SeedReq>(message.Payload);
                    // if (seedReq is null)
                    // {
                    //     message.Status = OutboxStatus.DeadLetter;
                    //     message.ErrorMessage = "Failed to deserialize SeedReq";
                    //     await db.SaveChangesAsync(ct);
                    //     continue;
                    // }

                    tenant.Clear();
                    tenant.SetSystemForTenantContext(message.OrgId, message.OrgBranchId, RoboUser.UserId);

                    var branch = await db.OrgBranches.FirstOrDefaultAsync(b => b.Id == message.OrgBranchId, ct);
                    if (branch is not null)
                    {
                        tenant.SetLocationContext(branch.CountryId, branch.TimeZoneId);
                    }

                    var seedService = services.GetRequiredService<ITenantSeedService>();
                    await seedService.SeedBranchAsync(message.Payload, ct);

                    message.Status = OutboxStatus.Published;
                    message.ProcessedAt = DateTimeOffset.UtcNow;
                    await db.SaveChangesAsync(ct);

                    logger.LogInformation("TenantSeedWorker completed seeding for branch {BranchId} (org {OrgId})",
                        message.OrgBranchId, message.OrgId);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    message.RetryCount++;
                    message.ErrorMessage = ex.Message;

                    if (message.RetryCount >= 5)
                    {
                        message.Status = OutboxStatus.DeadLetter;
                        logger.LogError(ex, "TenantSeedWorker failed for message {MessageId} after {RetryCount} retries; moving to dead letter",
                            message.Id, message.RetryCount);
                    }
                    else
                    {
                        message.Status = OutboxStatus.Failed;
                        message.NextRetryAt = now.AddMinutes(Math.Pow(2, message.RetryCount));
                        logger.LogWarning(ex, "TenantSeedWorker failed for message {MessageId}; will retry (attempt {RetryCount})",
                            message.Id, message.RetryCount);
                    }

                    await db.SaveChangesAsync(ct);
                }
                finally
                {
                    tenant.Clear();
                }
            }
        }, ct);
    }
}