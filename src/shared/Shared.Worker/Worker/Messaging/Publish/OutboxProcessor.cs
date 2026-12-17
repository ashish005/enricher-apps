using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;
using Shared.Infra.Messaging.Handlers;

namespace Shared.Worker;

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
/// All persistence goes through <see cref="IOutboxStore"/>: each claim batch gets a
/// unique lease id, a heartbeat renews <see cref="OutboxMessage.LockedUntil"/> while
/// the handler runs and cancels it if the lease is lost, and every state transition
/// is fenced on the lease id so a stale worker can never overwrite a new owner's
/// claim. Claimed messages are processed with bounded parallelism
/// (<see cref="MaxConcurrency"/>).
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
    private readonly IReadOnlyDictionary<Type, IOutboxHandler> _handlersByPayloadType =
        handlers.GroupBy(h => h.PayloadType).ToDictionary(g => g.Key, g => g.First());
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
        _logger.LogInformation(
            "OutboxProcessor started: {Handlers} payload handlers, {Providers} relay providers (worker {WorkerId})",
            _handlersByPayloadType.Count, _publishers.Count, _workerId);

        return ExecuteInternalAsync(stoppingToken);
    }

    private async Task ExecuteInternalAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            IReadOnlyList<Guid> claimed;
            string leaseId;
            try
            {
                (claimed, leaseId) = await ClaimBatchAsync(stoppingToken);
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

            if (claimed.Count == 0)
            {
                await Task.Delay(PollInterval, stoppingToken);
                continue;
            }

            using var throttle = new SemaphoreSlim(Math.Max(1, MaxConcurrency));
            var tasks = new List<Task>(claimed.Count);
            foreach (var id in claimed)
                tasks.Add(ProcessClaimedAsync(id, leaseId, throttle, stoppingToken));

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

    /// <summary>
    /// Claims a batch under a unique per-batch lease id, so a later re-claim of an
    /// expired row is always a new lease generation and stale writers can't match it.
    /// </summary>
    private async Task<(IReadOnlyList<Guid> Ids, string LeaseId)> ClaimBatchAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();
        var timeService = scope.ServiceProvider.GetRequiredService<ITimeZoneService>();
        var now = timeService.UtcNow;
        var leaseId = $"{_workerId}:{Guid.NewGuid():N}";

        var ids = await store.TryClaimBatchAsync(BatchSize, leaseId, LeaseDuration, now, ct);
        return (ids, leaseId);
    }

    private async Task ProcessOneAsync(Guid messageId, string leaseId, CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<IAppDbContext>();
        var store = services.GetRequiredService<IOutboxStore>();

        var message = await db.Set<OutboxMessage>().SingleOrDefaultAsync(m => m.Id == messageId, ct);
        if (message is null || message.LeaseId != leaseId)
            return; // deleted or lease lost — another replica owns it now

        using var correlationScope = logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = message.CorrelationId ?? message.MessageId.ToString(),
            ["CausationId"] = message.CausationId,
            ["OutboxMessageId"] = message.Id,
            ["MessageType"] = message.MessageType,
        });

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
                await ProcessRelayAsync(store, message, leaseId, handlerCts.Token);
            else
                await ProcessLocalAsync(services, store, message, leaseId, handlerCts.Token);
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
    private async Task ProcessRelayAsync(IOutboxStore store, OutboxMessage message, string leaseId, CancellationToken ct)
    {
        if (!_publishers.TryGetValue(message.Provider, out var provider))
        {
            _logger.LogError("No publisher registered for provider {Provider}; outbox message {MessageId} will retry then dead-letter",
                message.Provider, message.Id);
            await FailAsync(store, message, leaseId, $"No publisher registered for provider '{message.Provider}'", deadLetter: false, ct);
            return;
        }

        try
        {
            await provider.PublishAsync(message.Destination, message.Payload, ct);
            if (await store.CompleteAsync(message.Id, leaseId, DateTimeOffset.UtcNow, CancellationToken.None))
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
            await FailAsync(store, message, leaseId, ex.Message, deadLetter: false, ct);
        }
    }

    /// <summary>
    /// Local (Background) path: resolves the handler by payload type, rebuilds the
    /// security context, dedups through the inbox, then invokes the handler.
    /// </summary>
    private async Task ProcessLocalAsync(
        IServiceProvider services, IOutboxStore store,
        OutboxMessage message, string leaseId, CancellationToken ct)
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
            await FailAsync(store, message, leaseId, "Outbox payload is not a valid message envelope", deadLetter: true, ct);
            return;
        }

        var payloadType = MessageTypeResolver.Resolve(messageType ?? message.MessageType);
        if (payloadType is null || !_handlersByPayloadType.TryGetValue(payloadType, out var handler))
        {
            await FailAsync(store, message, leaseId,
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
            await FailAsync(store, message, leaseId, $"Failed to deserialize envelope: {ex.Message}", deadLetter: true, ct);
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
            await FailAsync(store, message, leaseId, ex.Message, deadLetter: false, ct);
            return;
        }

        switch (result)
        {
            case InboxProcessingResult.Processed:
            case InboxProcessingResult.AlreadyProcessed:
                if (await store.CompleteAsync(message.Id, leaseId, DateTimeOffset.UtcNow, CancellationToken.None))
                    _logger.LogDebug("Processed outbox message {MessageId} for {Destination}", message.Id, message.Destination);
                break;
            case InboxProcessingResult.DeadLetter:
                await FailAsync(store, message, leaseId, "Inbox dead-lettered after max attempts", deadLetter: true, ct);
                break;
            case InboxProcessingResult.AlreadyProcessing:
                // Another consumer holds the inbox lease — release the outbox lease and
                // let a later cycle re-evaluate once the inbox claim resolves.
                await store.ReleaseAsync(message.Id, leaseId, ct);
                break;
            case InboxProcessingResult.Rejected:
                // Permanent failure (e.g. security context invalid) — do not retry.
                await FailAsync(store, message, leaseId, "Message rejected by security context validation", deadLetter: true, ct);
                break;
            default: // Retry
                await FailAsync(store, message, leaseId, "Inbox processing failed; will retry", deadLetter: false, ct);
                break;
        }
    }

    /// <summary>
    /// Computes the retry/dead-letter outcome and writes it through the store.
    /// Terminal writes use CancellationToken.None so the decision is persisted even
    /// during shutdown; the store's lease fence makes a lost lease a no-op.
    /// </summary>
    private async Task FailAsync(IOutboxStore store, OutboxMessage message, string leaseId, string error, bool deadLetter, CancellationToken ct)
    {
        var retryCount = message.RetryCount + 1;
        var maxAttempts = message.MaxAttempts > 0 ? message.MaxAttempts : MaxRetries;
        var isDeadLetter = deadLetter || retryCount >= maxAttempts;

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
            nextRetryAt = DateTimeOffset.UtcNow.AddMinutes(delayMinutes);
        }

        var written = await store.FailAsync(message.Id, leaseId, status, retryCount, error, nextRetryAt, CancellationToken.None);
        if (!written)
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

    /// <summary>
    /// Periodically extends the outbox lease while the handler runs on a separate
    /// scope. Transient DB errors are logged and retried next tick; a false result
    /// means the lease was lost and the handler is cancelled.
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
                var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();
                var timeService = scope.ServiceProvider.GetRequiredService<ITimeZoneService>();
                var lockedUntil = timeService.UtcNow.Add(LeaseDuration);

                if (!await store.RenewLeaseAsync(messageId, leaseId, lockedUntil, ct))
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
}
