using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Infra.Persistence.DbContext.Helper;

namespace Shared.Infra.Messaging;

/// <summary>
/// Application-facing publish API. Every publish is written to the transactional
/// outbox inside the caller's ambient unit of work — it commits atomically with the
/// business change that produced it. The worker-side outbox processor then delivers
/// the row: locally for Background routes, or by relaying to the broker provider
/// snapshotted on the row for Kafka/SNS/Channel routes.
/// </summary>
public interface IMessagePublisher
{
    /// <summary>Enqueues an envelope for delivery. No SaveChanges — atomic with the caller's unit of work.</summary>
    Task PublishAsync<T>(MessageEnvelope<T> envelope, CancellationToken ct = default);
}

/// <summary>
/// IMessagePublisher implementation backed by the transactional outbox. Resolves the
/// MessageRoute for the payload type, snapshots provider/destination/max-attempts onto
/// the row, and stages it on the ambient CoreDbContext without saving — the row commits
/// atomically with the caller's business write.
/// </summary>
public sealed class OutboxMessagePublisher(
    CoreDbContext db,
    IMessageRouteResolver routeResolver,
    IOptions<MessagingOptions> options,
    ILogger<OutboxMessagePublisher> logger) : IMessagePublisher
{
    public async Task PublishAsync<T>(MessageEnvelope<T> envelope, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        var route = await routeResolver.ResolveAsync(
            MessageDirection.Publish, new MessageRoutingContext(typeof(T)), ct);

        var payloadTypeName = typeof(T).FullName ?? typeof(T).Name;
        var now = DateTimeOffset.UtcNow;

        db.Set<OutboxMessage>().Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = envelope.MessageId,
            MessageType = string.IsNullOrWhiteSpace(envelope.MessageType) ? payloadTypeName : envelope.MessageType,
            Destination = route.Destination ?? payloadTypeName,
            Provider = route.Provider,
            OrgUnitId = envelope.OrgId,
            OrgBranchId = envelope.OrgBranchId,
            CorrelationId = Truncate(envelope.CorrelationId, 100),
            CausationId = Truncate(envelope.CausationId, 100),
            IdempotencyKey = $"outbox:{envelope.MessageId}",
            Payload = MessageSerializer.Serialize(envelope),
            Priority = envelope.Priority,
            MaxAttempts = route.MaxAttempts > 0 ? route.MaxAttempts : options.Value.DefaultMaxAttempts,
            Status = OutboxStatus.Pending,
            CreatedAt = now,
            IsActive = true,
            IsDeleted = false,
            IsLocked = false,
        });

        logger.LogDebug("Enqueued outbox message {MessageId} ({MessageType}) via {Provider} to {Destination}",
            envelope.MessageId, envelope.MessageType, route.Provider, route.Destination);
    }

    private static string? Truncate(string? value, int max) =>
        value is null ? null : value.Length <= max ? value : value[..max];
}
