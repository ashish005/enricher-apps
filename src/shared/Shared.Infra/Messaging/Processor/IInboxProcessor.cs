using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra.Services;

namespace Shared.Infra.Messaging;

public enum InboxProcessingResult
{
    Processed,
    AlreadyProcessed,
    AlreadyProcessing,
    Retry,
    DeadLetter,
    Rejected,
}

/// <summary>
/// Inbox-side processing pipeline usable from API and Worker processes:
/// security-context rebuild → atomic claim (dedup) → handler → mark processed/failed.
/// The claim row is committed before the handler runs; the processed/failed mark is
/// committed by the caller-visible SaveChanges so it can share a transaction with
/// the handler's own unit of work when they use the same scoped DbContext.
/// </summary>
public interface IInboxProcessor
{
    /// <summary>Non-generic core — used when the payload type is only known at runtime
    /// (e.g. outbox rows). The envelope must be a <see cref="MessageEnvelopeBase"/>.</summary>
    Task<InboxProcessingResult> ProcessAsync(
        MessageEnvelopeBase envelope,
        string consumerName,
        Func<CancellationToken, Task> handler,
        int? maxAttempts = null,
        CancellationToken ct = default);

    Task<InboxProcessingResult> ProcessAsync<T>(
        MessageEnvelope<T> envelope,
        string consumerName,
        Func<CancellationToken, Task> handler,
        int? maxAttempts = null,
        CancellationToken ct = default);
}

public sealed class InboxProcessor(
    IInboxStore inboxStore,
    CoreDbContext db,
    ITenantContext tenantContext,
    IMessageSecurityContextBuilder securityContextBuilder,
    ITimeZoneService timeService,
    IOptions<MessagingOptions> options,
    IServiceScopeFactory scopeFactory,
    ILogger<InboxProcessor> logger) : IInboxProcessor
{
    private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(5);

    private string LeaseId => options.Value.InstanceId
        ?? $"{Environment.MachineName}:{Environment.ProcessId}";

    public Task<InboxProcessingResult> ProcessAsync<T>(
        MessageEnvelope<T> envelope,
        string consumerName,
        Func<CancellationToken, Task> handler,
        int? maxAttempts = null,
        CancellationToken ct = default)
        => ProcessAsync((MessageEnvelopeBase)envelope, consumerName, handler, maxAttempts, ct);

    public async Task<InboxProcessingResult> ProcessAsync(
        MessageEnvelopeBase envelope,
        string consumerName,
        Func<CancellationToken, Task> handler,
        int? maxAttempts = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentException.ThrowIfNullOrWhiteSpace(consumerName);
        ArgumentNullException.ThrowIfNull(handler);

        var max = maxAttempts ?? options.Value.DefaultMaxAttempts;

        // Only tear down a context we initialized ourselves — an API request's
        // tenant context must survive message processing.
        var initializedByUs = !tenantContext.IsInitialized;

        try
        {
            await securityContextBuilder.InitializeAsync(envelope, ct);
        }
        catch (AppSecurityException ex)
        {
            // Permanent rejection (bad tenant/branch/actor) — retrying can never
            // succeed, so report Rejected and let the caller acknowledge the message.
            logger.LogWarning("Message {MessageId} rejected by security validation for {Consumer}: {Error}",
                envelope.MessageId, consumerName, ex.Message);
            return InboxProcessingResult.Rejected;
        }

        var now = timeService.UtcNow;
        var claim = await inboxStore.TryClaimAsync(envelope, consumerName, LeaseId, now, LeaseDuration, ct);

        switch (claim.Status)
        {
            case InboxClaimStatus.AlreadyProcessed:
                logger.LogInformation("Message {MessageId} already processed by {Consumer}", envelope.MessageId, consumerName);
                return InboxProcessingResult.AlreadyProcessed;
            case InboxClaimStatus.AlreadyProcessing:
                logger.LogInformation("Message {MessageId} is being processed by {Consumer}", envelope.MessageId, consumerName);
                return InboxProcessingResult.AlreadyProcessing;
            case InboxClaimStatus.DeadLetter:
                logger.LogWarning("Message {MessageId} is dead-lettered for {Consumer}", envelope.MessageId, consumerName);
                return InboxProcessingResult.DeadLetter;
        }

        if (!claim.InboxId.HasValue)
            throw new InvalidOperationException("Inbox claim succeeded without InboxId.");

        var inboxId = claim.InboxId.Value;

        // Lease heartbeat: handlers running longer than the lease would otherwise lose
        // it mid-flight, letting another replica reclaim and double-process. The renewal
        // loop extends LockedUntil on a separate scope/context and cancels the handler
        // if the lease is definitively lost (row reclaimed or state changed).
        using var handlerCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        using var leaseLost = new CancellationTokenSource();
        var renewal = RenewLeaseAsync(inboxId, LeaseId, leaseLost, handlerCts.Token);

        try
        {
            await handler(handlerCts.Token);

            var inbox = await db.Set<InboxMessage>().SingleAsync(x => x.Id == inboxId, CancellationToken.None);
            inbox.MarkProcessed(timeService.UtcNow);
            await db.SaveChangesAsync(CancellationToken.None);

            logger.LogInformation("Inbox message {MessageId} processed by {Consumer}", envelope.MessageId, consumerName);
            return InboxProcessingResult.Processed;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            // Lease expires; another worker can reclaim. Do not mark — shutdown is not failure.
            throw;
        }
        catch (Exception ex)
        {
            return await HandleFailureAsync(inboxId, envelope, consumerName, ex, max, ct);
        }
        finally
        {
            handlerCts.Cancel();
            leaseLost.Cancel();
            try { await renewal; } catch { /* renewal already logged its own failures */ }

            if (initializedByUs)
                tenantContext.Clear();
        }
    }

    /// <summary>
    /// Periodically extends the inbox lease while the handler runs. Transient DB errors
    /// are logged and retried on the next tick; a zero-row update means the lease was
    /// lost (reclaimed by another replica or state changed) and the handler is cancelled.
    /// </summary>
    private async Task RenewLeaseAsync(Guid inboxId, string leaseId, CancellationTokenSource leaseLost, CancellationToken ct)
    {
        var interval = TimeSpan.FromTicks(LeaseDuration.Ticks / 3);
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(interval, ct);

                await using var scope = scopeFactory.CreateAsyncScope();
                var renewalDb = scope.ServiceProvider.GetRequiredService<CoreDbContext>();
                var lockedUntil = timeService.UtcNow.Add(LeaseDuration);

                var renewed = await renewalDb.Set<InboxMessage>()
                    .Where(x => x.Id == inboxId
                        && x.CurrentLeaseId == leaseId
                        && x.Status == InboxStatus.Processing
                        && !x.IsDeleted)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.LockedUntil, lockedUntil), ct);

                if (renewed == 0)
                {
                    logger.LogWarning("Inbox lease lost for {InboxId}; cancelling handler", inboxId);
                    leaseLost.Cancel();
                    return;
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return; // handler finished — normal stop
            }
            catch (Exception ex)
            {
                // Transient failure (DB blip) — the lease still has headroom; retry next tick.
                logger.LogWarning(ex, "Inbox lease renewal failed for {InboxId}; will retry next tick", inboxId);
            }
        }
    }

    private async Task<InboxProcessingResult> HandleFailureAsync(
        Guid inboxId, MessageEnvelopeBase envelope, string consumerName, Exception exception, int maxAttempts, CancellationToken ct)
    {
        logger.LogError(exception, "Inbox processing failed. MessageId={MessageId}, Consumer={Consumer}", envelope.MessageId, consumerName);

        // Persist the retry/dead-letter decision even if the caller is shutting down.
        InboxProcessingResult result;
        try
        {
            var inbox = await db.Set<InboxMessage>().SingleAsync(x => x.Id == inboxId, CancellationToken.None);
            var deadLetter = inbox.AttemptCount >= maxAttempts;
            inbox.MarkFailed(exception.GetType().Name, exception.Message, deadLetter);
            await db.SaveChangesAsync(CancellationToken.None);
            result = deadLetter ? InboxProcessingResult.DeadLetter : InboxProcessingResult.Retry;
        }
        catch (Exception persistEx)
        {
            logger.LogError(persistEx, "Failed to persist inbox failure for {MessageId}", envelope.MessageId);
            result = InboxProcessingResult.Retry;
        }

        if (result == InboxProcessingResult.DeadLetter)
            logger.LogWarning("Inbox message {MessageId} moved to dead letter. Consumer={Consumer}", envelope.MessageId, consumerName);
        else
            logger.LogWarning("Inbox message {MessageId} scheduled for retry. Consumer={Consumer}", envelope.MessageId, consumerName);

        return result;
    }
}
