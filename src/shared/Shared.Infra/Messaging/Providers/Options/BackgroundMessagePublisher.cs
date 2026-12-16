using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;
using Shared.Infra.Persistence.DbContext.Helper;

namespace Shared.Infra.Messaging.Providers;

/// <summary>
/// Background provider: persists the envelope as an OutboxMessage row inside the
/// caller's ambient unit of work. No SaveChanges here — atomicity with the business
/// write is the whole point of the outbox. If the caller never saves, the message
/// is lost with the rest of the unit of work, which is correct.
/// </summary>
public sealed class BackgroundMessagePublisher(CoreDbContext db, ILogger<BackgroundMessagePublisher> logger)
    : IMessagePublisherProvider
{
    public MessageProvider Provider => MessageProvider.Background;

    public Task PublishAsync(string destination, string serializedEnvelope, CancellationToken ct = default)
    {
        // The route destination is the logical handler name; the payload type is
        // recovered from the envelope's MessageType for the MessageType column.
        using var doc = System.Text.Json.JsonDocument.Parse(serializedEnvelope);
        var root = doc.RootElement;
        var messageType = root.TryGetProperty("messageType", out var mt) ? mt.GetString() : destination;
        var messageId = root.TryGetProperty("messageId", out var mid) && Guid.TryParse(mid.GetString(), out var g) ? g : Guid.NewGuid();
        var orgId = root.TryGetProperty("orgId", out var o) && Guid.TryParse(o.GetString(), out var og) ? og : Guid.Empty;
        var branchId = root.TryGetProperty("orgBranchId", out var b) && Guid.TryParse(b.GetString(), out var bg) ? bg : Guid.Empty;
        var correlationId = root.TryGetProperty("correlationId", out var c) ? c.GetString() : null;
        var causationId = root.TryGetProperty("causationId", out var ca) ? ca.GetString() : null;
        var priority = root.TryGetProperty("priority", out var p) && p.TryGetInt32(out var pi) ? (MessagePriority)pi : MessagePriority.Normal;

        db.Set<OutboxMessage>().Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            MessageType = messageType ?? destination,
            Destination = destination,
            OrgUnitId = orgId,
            OrgBranchId = branchId,
            CorrelationId = correlationId,
            CausationId = causationId,
            IdempotencyKey = $"outbox:{messageType}-{messageId}",
            Payload = serializedEnvelope,
            Priority = priority,
            Status = OutboxStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true,
            IsDeleted = false,
            IsLocked = false,
        });

        logger.LogDebug("Enqueued outbox message {MessageId} for {Destination}", messageId, destination);
        return Task.CompletedTask;
    }
}
