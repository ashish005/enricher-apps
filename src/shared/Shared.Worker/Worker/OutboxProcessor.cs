using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra.Services;

namespace Shared.Worker;

/// <summary>
/// Non-generic outbox handler contract used by the processor for dispatch.
/// Handlers are matched to outbox rows by <see cref="PayloadType"/>.
/// </summary>
public interface IOutboxHandler
{
    /// <summary>The payload CLR type this handler accepts (drives envelope deserialization).</summary>
    Type PayloadType { get; }

    Task HandleAsync(IServiceProvider services, object payload, OutboxMessage message, CancellationToken ct);
}

/// <summary>
/// Interface for handling a specific outbox payload type.
/// </summary>
/// <typeparam name="TPayload">The payload type this handler processes.</typeparam>
public interface IOutboxHandler<TPayload> : IOutboxHandler where TPayload : class
{
    /// <summary>Process the payload. Implement tenant context setup and business logic.</summary>
    Task HandleAsync(IServiceProvider services, TPayload payload, OutboxMessage message, CancellationToken ct);
}

/// <summary>
/// Drains the transactional outbox with lease-based claiming so multiple worker
/// replicas never process the same row. Every row carries a serialized
/// <see cref="MessageEnvelope{T}"/> and is delivered according to the
/// <see cref="MessageProvider"/> snapshotted at enqueue time:
///
/// - Background: dispatched to the local <see cref="IOutboxHandler"/> registered for
///   the payload type, wrapped in the inbox pipeline — security-context rebuild +
///   per-consumer dedup — for end-to-end exactly-once-ish semantics.
/// - Kafka / AwsSnsSqs / Channel: relayed verbatim to the matching
///   <see cref="IMessagePublisherProvider"/>; the broker consumer side feeds the inbox
///   pipeline on the receiving end.
///
/// Concurrency &amp; leases: each claim batch gets a unique lease id; a heartbeat
/// renews <see cref="OutboxMessage.LockedUntil"/> while the handler runs and cancels
/// it if the lease is lost. All state transitions are fenced ExecuteUpdates keyed on
/// the lease id, so a stale worker can never overwrite a new owner's claim.
/// Claimed messages are processed with bounded parallelism (<see cref="MaxConcurrency"/>).
///
/// Poison messages (undeserializable payloads, missing handlers/providers) are
/// dead-lettered immediately instead of burning retries; transient failures back off
/// exponentially and dead-letter after <see cref="OutboxMessage.MaxAttempts"/>.
/// Hosted by the thin <see cref="OutboxPublisherWorker"/> shell.
/// </summary>
public interface IOutboxProcessor
{
    Task RunAsync(CancellationToken ct);
}

public class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxProcessor> logger,
    IEnumerable<IOutboxHandler> handlers,
    IEnumerable<IMessagePublisherProvider> publisherProviders,
    WorkerIdentity workerIdentity)
    : IOutboxProcessor
{
    private Dictionary<Type, IOutboxHandler> _handlersByPayloadType = new();
    private readonly IReadOnlyDictionary<MessageProvider, IMessagePublisherProvider> _publishers =
        publisherProviders.GroupBy(p => p.Provider).ToDictionary(g => g.Key, g => g.First());
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<OutboxProcessor> _logger = logger;
    private readonly string _workerId = workerIdentity.OwnerId;

    /// <summary>Poll interval for checking the outbox.</summary>
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromSeconds(10);

    /// <summary>Max messages to claim per cycle.</summary>
    public int BatchSize { get; init; } = 20;

    /// <summary>Max retry attempts before dead-lettering (fallback when a row has no MaxAttempts).</summary>
    public int MaxRetries { get; init; } = 5;

    /// <summary>Initial lease window for a claimed row; renewed while processing.</summary>
    public TimeSpan LeaseDuration { get; init; } = TimeSpan.FromMinutes(2);

    /// <summary>Max messages processed concurrently within one claim batch.</summary>
    public int MaxConcurrency { get; init; } = 4;

    /// <summary>Base delay for exponential backoff (minutes).</summary>
    public int BaseRetryDelayMinutes { get; init; } = 1;

    public Task RunAsync(CancellationToken stoppingToken)
    {
        var handlersByPayloadType = new Dictionary<Type, IOutboxHandler>();
        foreach (var handler in handlers)
        {
            // First registration wins for a payload type; duplicates are a config smell
            // but must not crash the worker.
            if (!handlersByPayloadType.TryAdd(handler.PayloadType, handler))
                _logger.LogWarning("Duplicate outbox handler for payload type {PayloadType}: {Handler} ignored",
                    handler.PayloadType.FullName, handler.GetType().Name);
        }
        _handlersByPayloadType = handlersByPayloadType;

        _logger.LogInformation(
            "OutboxProcessor started: {Handlers} payload handlers, {Providers} relay providers (worker {WorkerId})",
            _handlersByPayloadType.Count, _publishers.Count, _workerId);

        return ExecuteInternalAsync(stoppingToken);
    }

    private async Task ExecuteInternalAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            ClaimBatch batch;
            try
            {
                batch = await ClaimBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OutboxProcessor claim cycle failed");
                await Task.Delay(PollInterval, stoppingToken);
                continue;
            }

            if (batch.Ids.Count == 0)
            {
                await Task.Delay(PollInterval, stoppingToken);
                continue;
            }

            using var throttle = new SemaphoreSlim(Math.Max(1, MaxConcurrency));
            var tasks = new List<Task>(batch.Ids.Count);
            foreach (var id in batch.Ids)
                tasks.Add(ProcessClaimedAsync(id, batch.LeaseId, throttle, stoppingToken));

            try
            {
                await Task.WhenAll(tasks);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            await Task.Delay(PollInterval, stoppingToken);
        }

        _logger.LogInformation("OutboxProcessor stopped");
    }

    private async Task ProcessClaimedAsync(Guid messageId, string leaseId, SemaphoreSlim throttle, CancellationToken ct)
    {
        try
        {
            await throttle.WaitAsync(ct);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        try
        {
            await ProcessOneAsync(messageId, leaseId, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Shutdown — lease expires and the row is reclaimed.
        }
        catch (Exception ex)
        {
            // Last-resort guard — ProcessOneAsync handles its own failures; this covers
            // unexpected errors (e.g. DB down mid-flight).
            _logger.LogError(ex, "OutboxProcessor failed to process message {MessageId}", messageId);
        }
        finally
        {
            throttle.Release();
        }
    }

    private sealed record ClaimBatch(IReadOnlyList<Guid> Ids, string LeaseId);

    /// <summary>
    /// Selects claimable candidates then takes leases with a conditional update.
    /// Rows already leased (LockedUntil in the future) are skipped by the update
    /// predicate, so concurrent replicas can't claim the same row. Each batch gets a
    /// unique lease id so a later re-claim is always distinguishable from this one.
    /// </summary>
    private async Task<ClaimBatch> ClaimBatchAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
        var timeService = scope.ServiceProvider.GetRequiredService<ITimeZoneService>();
        var now = timeService.UtcNow;
        var leaseId = $"{_workerId}:{Guid.NewGuid():N}";
        var lockedUntil = now.Add(LeaseDuration);

        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async innerCt =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(innerCt);

            var candidates = await db.Set<OutboxMessage>()
                .Where(m => (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed)
                    && (m.NextRetryAt == null || m.NextRetryAt <= now)
                    && (m.LockedUntil == null || m.LockedUntil <= now))
                .OrderByDescending(m => m.Priority)
                .ThenBy(m => m.CreatedAt)
                .Select(m => m.Id)
                .Take(BatchSize)
                .ToListAsync(innerCt);

            if (candidates.Count == 0)
            {
                await transaction.CommitAsync(innerCt);
                return new ClaimBatch([], leaseId);
            }

            // Conditional lease: only rows still unclaimed at update time get leased.
            await db.Set<OutboxMessage>()
                .Where(m => candidates.Contains(m.Id)
                    && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed)
                    && (m.LockedUntil == null || m.LockedUntil <= now))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.LeaseId, leaseId)
                    .SetProperty(m => m.LockedUntil, lockedUntil), innerCt);

            var claimed = await db.Set<OutboxMessage>()
                .Where(m => candidates.Contains(m.Id) && m.LeaseId == leaseId && m.LockedUntil == lockedUntil)
                .Select(m => m.Id)
                .ToListAsync(innerCt);

            await transaction.CommitAsync(innerCt);
            return new ClaimBatch(claimed, leaseId);
        }, ct);
    }

    private async Task ProcessOneAsync(Guid messageId, string leaseId, CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<CoreDbContext>();

        var message = await db.Set<OutboxMessage>().SingleOrDefaultAsync(m => m.Id == messageId, ct);
        if (message is null || message.LeaseId != leaseId)
            return; // deleted or lease lost — another replica owns it now

        // Lease heartbeat: handlers running past LeaseDuration would otherwise be
        // reclaimed mid-flight. The renewal loop extends LockedUntil on a separate
        // scope; a definitive lease loss cancels the handler. All state writes below
        // are fenced on the lease id, so a stale worker can't overwrite a new owner.
        using var leaseLost = new CancellationTokenSource();
        using var handlerCts = CancellationTokenSource.CreateLinkedTokenSource(ct, leaseLost.Token);
        var renewal = RenewLeaseAsync(messageId, leaseId, leaseLost, handlerCts.Token);

        try
        {
            if (message.Provider != MessageProvider.Background)
                await ProcessRelayAsync(db, message, leaseId, handlerCts.Token);
            else
                await ProcessLocalAsync(services, db, message, leaseId, handlerCts.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Lease lost mid-processing — the new owner finishes the row; our fenced
            // writes are already no-ops.
            _logger.LogWarning("Outbox lease lost for message {MessageId}; aborting local processing", messageId);
        }
        finally
        {
            handlerCts.Cancel();
            leaseLost.Cancel();
            try { await renewal; } catch { /* renewal logs its own failures */ }
        }
    }

    /// <summary>
    /// Broker-routed row: publish the stored envelope verbatim to the snapshotted
    /// provider/destination, then mark published. Provider absence or publish failure
    /// is retried; the row dead-letters after MaxAttempts so config problems surface.
    /// </summary>
    private async Task ProcessRelayAsync(CoreDbContext db, OutboxMessage message, string leaseId, CancellationToken ct)
    {
        if (!_publishers.TryGetValue(message.Provider, out var provider))
        {
            _logger.LogError("No publisher registered for provider {Provider}; outbox message {MessageId} will retry then dead-letter",
                message.Provider, message.Id);
            await FailOutboxAsync(db, message, leaseId, $"No publisher registered for provider '{message.Provider}'", deadLetter: false, ct);
            return;
        }

        try
        {
            await provider.PublishAsync(message.Destination, message.Payload, ct);
            await CompleteOutboxAsync(db, message, leaseId);
            _logger.LogDebug("Relayed outbox message {MessageId} via {Provider} to {Destination}",
                message.Id, message.Provider, message.Destination);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Relay publish failed for outbox message {MessageId} via {Provider}", message.Id, message.Provider);
            await FailOutboxAsync(db, message, leaseId, ex.Message, deadLetter: false, ct);
        }
    }

    /// <summary>
    /// Local (Background) path: resolves the handler by payload type, rebuilds the
    /// security context, dedups through the inbox, then invokes the handler.
    /// </summary>
    private async Task ProcessLocalAsync(
        IServiceProvider services, CoreDbContext db, OutboxMessage message, string leaseId, CancellationToken ct)
    {
        // Cheap header peek to learn the payload type before materializing the envelope.
        string? messageType;
        try
        {
            using var doc = JsonDocument.Parse(message.Payload);
            messageType = doc.RootElement.TryGetProperty("messageType", out var mt) && mt.ValueKind == JsonValueKind.String
                ? mt.GetString()
                : null;
        }
        catch (JsonException)
        {
            await FailOutboxAsync(db, message, leaseId, "Outbox payload is not a valid message envelope", deadLetter: true, ct);
            return;
        }

        var payloadType = MessageTypeResolver.Resolve(messageType ?? message.MessageType);
        if (payloadType is null || !_handlersByPayloadType.TryGetValue(payloadType, out var handler))
        {
            await FailOutboxAsync(db, message, leaseId,
                $"No outbox handler registered for payload type '{messageType ?? message.MessageType}'",
                deadLetter: true, ct);
            return;
        }

        object envelope;
        try
        {
            envelope = MessageSerializer.DeserializeEnvelope(message.Payload, payloadType);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or NotSupportedException)
        {
            // Poison payload — retrying can never succeed.
            await FailOutboxAsync(db, message, leaseId, $"Failed to deserialize envelope: {ex.Message}", deadLetter: true, ct);
            return;
        }

        var envelopeBase = (MessageEnvelopeBase)envelope;
        var payload = envelope.GetType().GetProperty(nameof(MessageEnvelope<object>.Payload))?.GetValue(envelope)
            ?? throw new InvalidOperationException($"Envelope payload is null for '{payloadType.FullName}'.");

        var inboxProcessor = services.GetRequiredService<IInboxProcessor>();
        var consumerName = $"outbox:{message.Destination}:{handler.GetType().Name}";
        var maxAttempts = message.MaxAttempts > 0 ? message.MaxAttempts : MaxRetries;

        InboxProcessingResult result;
        try
        {
            result = await inboxProcessor.ProcessAsync(
                envelopeBase, consumerName,
                innerCt => handler.HandleAsync(services, payload, message, innerCt),
                maxAttempts, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            // Infrastructure-level failure (claim store, unexpected) — retry via outbox.
            // Permanent rejections surface as InboxProcessingResult.Rejected instead.
            _logger.LogError(ex, "Envelope pipeline failed for outbox message {MessageId}", message.Id);
            await FailOutboxAsync(db, message, leaseId, ex.Message, deadLetter: false, ct);
            return;
        }

        switch (result)
        {
            case InboxProcessingResult.Processed:
            case InboxProcessingResult.AlreadyProcessed:
                await CompleteOutboxAsync(db, message, leaseId);
                break;
            case InboxProcessingResult.DeadLetter:
                await FailOutboxAsync(db, message, leaseId, "Inbox dead-lettered after max attempts", deadLetter: true, ct);
                break;
            case InboxProcessingResult.AlreadyProcessing:
                // Another consumer holds the inbox lease — release the outbox lease and
                // let a later cycle re-evaluate once the inbox claim resolves.
                await ReleaseOutboxLeaseAsync(db, message, leaseId);
                break;
            case InboxProcessingResult.Rejected:
                // Permanent failure (e.g. security context invalid) — do not retry.
                await FailOutboxAsync(db, message, leaseId, "Message rejected by security context validation", deadLetter: true, ct);
                break;
            default: // Retry
                await FailOutboxAsync(db, message, leaseId, "Inbox processing failed; will retry", deadLetter: false, ct);
                break;
        }
    }

    /// <summary>
    /// Periodically extends the outbox lease while the handler runs on a separate
    /// scope/context. Transient DB errors are logged and retried next tick; a zero-row
    /// update means the lease was lost and the handler is cancelled.
    /// </summary>
    private async Task RenewLeaseAsync(Guid messageId, string leaseId, CancellationTokenSource leaseLost, CancellationToken ct)
    {
        var interval = TimeSpan.FromTicks(LeaseDuration.Ticks / 3);
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(interval, ct);

                await using var scope = _scopeFactory.CreateAsyncScope();
                var renewalDb = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
                var timeService = scope.ServiceProvider.GetRequiredService<ITimeZoneService>();
                var lockedUntil = timeService.UtcNow.Add(LeaseDuration);

                var renewed = await renewalDb.Set<OutboxMessage>()
                    .Where(m => m.Id == messageId && m.LeaseId == leaseId
                        && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
                    .ExecuteUpdateAsync(s => s.SetProperty(m => m.LockedUntil, lockedUntil), ct);

                if (renewed == 0)
                {
                    _logger.LogWarning("Outbox lease lost for message {MessageId}; cancelling handler", messageId);
                    leaseLost.Cancel();
                    return;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return; // processing finished — normal stop
            }
            catch (Exception ex)
            {
                // Transient failure (DB blip) — the lease still has headroom; retry next tick.
                _logger.LogWarning(ex, "Outbox lease renewal failed for {MessageId}; will retry next tick", messageId);
            }
        }
    }

    /// <summary>Fenced completion: only writes if we still hold the lease.</summary>
    private async Task CompleteOutboxAsync(CoreDbContext db, OutboxMessage message, string leaseId)
    {
        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == message.Id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.Status, OutboxStatus.Published)
                .SetProperty(m => m.ProcessedAt, DateTimeOffset.UtcNow)
                .SetProperty(m => m.ErrorMessage, (string?)null)
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), CancellationToken.None);

        if (updated == 0)
            _logger.LogDebug("Outbox completion skipped for {MessageId}; lease no longer held", message.Id);
        else
            _logger.LogDebug("Processed outbox message {MessageId} for {Destination}", message.Id, message.Destination);
    }

    /// <summary>Fenced failure/dead-letter: only writes if we still hold the lease.</summary>
    private async Task FailOutboxAsync(CoreDbContext db, OutboxMessage message, string leaseId, string error, bool deadLetter, CancellationToken ct)
    {
        var retryCount = message.RetryCount + 1;
        var maxAttempts = message.MaxAttempts > 0 ? message.MaxAttempts : MaxRetries;
        var isDeadLetter = deadLetter || retryCount >= maxAttempts;
        var truncated = error.Length > 500 ? error[..500] : error;
        var now = DateTimeOffset.UtcNow;

        OutboxStatus status;
        DateTimeOffset? nextRetryAt = null;
        if (isDeadLetter)
        {
            status = OutboxStatus.DeadLetter;
        }
        else
        {
            status = OutboxStatus.Failed;
            var delayMinutes = BaseRetryDelayMinutes * (int)Math.Pow(2, retryCount - 1);
            delayMinutes = Math.Min(delayMinutes, 60);
            // Jitter prevents a fleet of replicas from retrying in lockstep after an outage.
            delayMinutes += Random.Shared.Next(0, Math.Max(1, delayMinutes / 4));
            nextRetryAt = now.AddMinutes(delayMinutes);
        }

        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == message.Id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.Status, status)
                .SetProperty(m => m.RetryCount, retryCount)
                .SetProperty(m => m.ErrorMessage, truncated)
                .SetProperty(m => m.NextRetryAt, nextRetryAt)
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), CancellationToken.None);

        if (updated == 0)
        {
            _logger.LogDebug("Outbox failure write skipped for {MessageId}; lease no longer held", message.Id);
            return;
        }

        if (isDeadLetter)
            _logger.LogError("Outbox message {MessageId} for {Destination} dead-lettered: {Error}",
                message.Id, message.Destination, error);
        else
            _logger.LogWarning("Outbox message {MessageId} for {Destination} failed; retry {RetryCount} at {NextRetryAt}: {Error}",
                message.Id, message.Destination, retryCount, nextRetryAt, error);
    }

    /// <summary>Releases the lease so the row is immediately reclaimable (inbox still processing elsewhere).</summary>
    private async Task ReleaseOutboxLeaseAsync(CoreDbContext db, OutboxMessage message, string leaseId)
    {
        await db.Set<OutboxMessage>()
            .Where(m => m.Id == message.Id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), CancellationToken.None);
    }
}

/// <summary>
/// Strongly-typed handler base for convenience.
/// </summary>
/// <typeparam name="TPayload">The payload type this handler processes.</typeparam>
public abstract class OutboxHandlerBase<TPayload> : IOutboxHandler<TPayload> where TPayload : class
{
    public abstract Task HandleAsync(IServiceProvider services, TPayload payload, OutboxMessage message, CancellationToken ct);

    public virtual Type PayloadType => typeof(TPayload);

    Task IOutboxHandler.HandleAsync(IServiceProvider services, object payload, OutboxMessage message, CancellationToken ct)
        => HandleAsync(services, (TPayload)payload, message, ct);
}

/// <summary>
/// Extension to register the outbox processor.
/// </summary>
public static class OutboxProcessorExtensions
{
    public static IServiceCollection AddOutboxProcessor<THandler>(
        this IServiceCollection services,
        Action<OutboxProcessorOptions>? configure = null)
        where THandler : class, IOutboxHandler
    {
        var options = new OutboxProcessorOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<IOutboxProcessor>(sp =>
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var logger = sp.GetRequiredService<ILogger<OutboxProcessor>>();
            var handlers = sp.GetServices<IOutboxHandler>();
            var publishers = sp.GetServices<IMessagePublisherProvider>();
            var workerIdentity = sp.GetRequiredService<WorkerIdentity>();
            return new OutboxProcessor(scopeFactory, logger, handlers, publishers, workerIdentity)
            {
                PollInterval = options.PollInterval,
                BatchSize = options.BatchSize,
                MaxRetries = options.MaxRetries,
                LeaseDuration = options.LeaseDuration,
                MaxConcurrency = options.MaxConcurrency,
                BaseRetryDelayMinutes = options.BaseRetryDelayMinutes
            };
        });
        services.AddHostedService<OutboxPublisherWorker>();

        return services;
    }
}

public class OutboxProcessorOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);
    public int BatchSize { get; set; } = 20;
    public int MaxRetries { get; set; } = 5;
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxConcurrency { get; set; } = 4;
    public int BaseRetryDelayMinutes { get; set; } = 1;
}
