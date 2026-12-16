using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core.Entities;
using Shared.Infra;
using Shared.Infra.Services;

namespace Shared.Worker;

/// <summary>
/// Base worker for processing outbox messages with a specific destination.
/// Handles polling, deserialization, retry logic, and dead-lettering.
/// Derived classes implement <see cref="ProcessAsync"/> for payload handling.
/// </summary>
/// <typeparam name="TDbContext">The app's DbContext type.</typeparam>
/// <typeparam name="TPayload">The expected payload type for this worker's destination.</typeparam>
public abstract class OutboxProcessor<TDbContext, TPayload>(
    IServiceScopeFactory scopeFactory,
    ILogger logger,
    IConfiguration configuration)
    : BackgroundService
    where TDbContext : DbContext
    where TPayload : class
{
    protected readonly ILogger Logger = logger;
    protected readonly IConfiguration Configuration = configuration;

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

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Logger.LogInformation("{Worker} started", GetType().Name);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var services = scope.ServiceProvider;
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
                            await ProcessAsync(services, payload, message, ct);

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
                }, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "{Worker} cycle failed", GetType().Name);
            }

            await Task.Delay(PollInterval, stoppingToken);
        }

        Logger.LogInformation("{Worker} stopped", GetType().Name);
    }

    /// <summary>Handle the deserialized payload. Implement tenant context setup and business logic here.</summary>
    protected abstract Task ProcessAsync(IServiceProvider services, TPayload payload, OutboxMessage message, CancellationToken ct);
}