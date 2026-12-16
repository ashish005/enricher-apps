using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Infra;
using Shared.Worker;

namespace Shared.Worker;

/// <summary>
/// Base worker for processing outbox messages with a specific destination.
/// Handles polling, deserialization, retry logic, and dead-lettering.
/// Derived classes implement <see cref="ProcessMessageAsync"/> for payload handling.
/// </summary>
/// <typeparam name="TDbContext">The app's DbContext type.</typeparam>
/// <typeparam name="TPayload">The expected payload type for this worker's destination.</typeparam>
public abstract class OutboxMessageWorker<TDbContext, TPayload>(
    IServiceScopeFactory scopeFactory,
    ILogger logger,
    IConfiguration configuration)
    : ResilientWorker(scopeFactory, logger)
    where TDbContext : DbContext
    where TPayload : class
{
    protected ILogger Logger { get; } = logger;
    protected IConfiguration Configuration { get; } = configuration;

    /// <summary>The outbox destination this worker consumes (e.g., "tenant-seed-worker").</summary>
    protected abstract string Destination { get; }

    /// <summary>Poll interval for checking the outbox.</summary>
    protected virtual TimeSpan PollInterval => TimeSpan.FromSeconds(10);

    /// <summary>Max messages to process per cycle.</summary>
    protected virtual int BatchSize => 20;

    /// <summary>Max retry attempts before dead-lettering.</summary>
    protected virtual int MaxRetries => 5;

    /// <summary>Base delay for exponential backoff (minutes).</summary>
    protected virtual int BaseRetryDelayMinutes => 1;

    protected override TimeSpan PollInterval => PollInterval;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var db = services.GetRequiredService<TDbContext>();
        var tenant = services.GetRequiredService<ITenantContext>();
        var timeService = services.GetRequiredService<ITimeZoneService>();

        var now = timeService.UtcNow;

        await db.Database.CreateExecutionStrategy().ExecuteAsync(async ct =>
        {
            var messages = await db.Set<OutboxMessage>()
                .Where(m => m.Destination == Destination
                    && m.Status == Shared.Core.Entities.OutboxStatus.Pending
                    && (m.NextRetryAt == null || m.NextRetryAt <= now))
                .OrderBy(m => m.Priority)
                .ThenBy(m => m.CreatedAt)
                .Take(BatchSize)
                .ToListAsync(ct);

            if (messages.Count == 0)
                return;

            foreach (var message in messages)
            {
                try
                {
                    var payload = System.Text.Json.JsonSerializer.Deserialize<TPayload>(message.Payload);
                    if (payload is null)
                    {
                        message.Status = Shared.Core.Entities.OutboxStatus.DeadLetter;
                        message.ErrorMessage = $"Failed to deserialize {typeof(TPayload).Name}";
                        await db.SaveChangesAsync(ct);
                        continue;
                    }

                    tenant.Clear();
                    await ProcessMessageAsync(services, payload, message, ct);

                    message.Status = Shared.Core.Entities.OutboxStatus.Published;
                    message.ProcessedAt = DateTimeOffset.UtcNow;
                    await db.SaveChangesAsync(ct);

                    Logger.LogDebug("Processed outbox message {MessageId} for {Destination}",
                        message.Id, Destination);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    message.RetryCount++;
                    message.ErrorMessage = ex.Message;

                    if (message.RetryCount >= MaxRetries)
                    {
                        message.Status = Shared.Core.Entities.OutboxStatus.DeadLetter;
                        Logger.LogError(ex, "Outbox message {MessageId} for {Destination} failed after {RetryCount} retries; dead-lettered",
                            message.Id, Destination, message.RetryCount);
                    }
                    else
                    {
                        message.Status = Shared.Core.Entities.OutboxStatus.Failed;
                        var delayMinutes = BaseRetryDelayMinutes * (int)Math.Pow(2, message.RetryCount - 1);
                        message.NextRetryAt = now.AddMinutes(delayMinutes);
                        Logger.LogWarning(ex, "Outbox message {MessageId} for {Destination} failed; retry {RetryCount}/{MaxRetries} in {DelayMinutes}min",
                            message.Id, Destination, message.RetryCount, MaxRetries, delayMinutes);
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

    /// <summary>Handle the deserialized payload. Implement tenant context setup and business logic here.</summary>
    protected abstract Task ProcessMessageAsync(IServiceProvider services, TPayload payload, OutboxMessage message, CancellationToken ct);
}