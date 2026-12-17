using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using DbCtx = Microsoft.EntityFrameworkCore.DbContext;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.Infra.Persistence.DbContext;

/// <summary>
/// Captures domain events raised by tracked entities during a unit of work and
/// persists them to the transactional outbox as serialized <see cref="MessageEnvelope{T}"/>
/// rows, in the same transaction as the state change. Downstream consumers are
/// reached through the existing lease-based <see cref="OutboxProcessor"/>, giving
/// eventually-consistent, exactly-once-ish delivery without distributed transactions.
/// </summary>
public sealed class DomainEventOutboxInterceptor(ITenantContext tenantContext, ILogger<DomainEventOutboxInterceptor> logger)
    : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        PublishDomainEvents(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        PublishDomainEvents(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void PublishDomainEvents(DbCtx? context)
    {
        if (context == null) return;

        var events = new List<(Type PayloadType, DomainEvent Event)>();
        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.Entity is not BaseEntityAudit entity) continue;
            var pending = entity.DomainEvents;
            if (pending.Count == 0) continue;

            foreach (var @event in pending)
                events.Add((@event.GetType(), @event));

            entity.ClearDomainEvents();
        }

        if (events.Count == 0) return;

        var orgId = tenantContext.OrgId ?? Guid.Empty;
        var orgBranchId = tenantContext.OrgBranchId ?? Guid.Empty;
        var now = DateTimeOffset.UtcNow;

        foreach (var (payloadType, evt) in events)
        {
            var envelopeType = typeof(MessageEnvelope<>).MakeGenericType(payloadType);
            var correlationId = evt.Id.ToString();

            var envelope = Activator.CreateInstance(
                envelopeType,
                evt.Id,
                payloadType.FullName ?? payloadType.Name,
                orgId,
                orgBranchId,
                MessagePriority.Normal,
                evt,
                MessageActorType.System,
                tenantContext.UserId,
                correlationId,
                null);

            var payloadJson = JsonSerializer.Serialize(envelope, MessageSerializer.Options);
            var messageType = payloadType.FullName ?? payloadType.Name;

            using var _ = logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId,
                ["MessageType"] = messageType,
                ["OutboxMessageId"] = evt.Id,
            });

            context.Set<OutboxMessage>().Add(new OutboxMessage
            {
                Id = evt.Id,
                MessageId = evt.Id,
                MessageType = messageType,
                Destination = $"tms:{messageType}",
                OrgUnitId = orgId,
                OrgBranchId = orgBranchId,
                CorrelationId = correlationId,
                CausationId = null,
                IdempotencyKey = evt.Id.ToString(),
                Provider = MessageProvider.Background,
                Payload = payloadJson,
                Priority = MessagePriority.Normal,
                Status = OutboxStatus.Pending,
                MaxAttempts = 5,
                CreatedAt = now,
            });

            logger.LogDebug("Domain event {EventType} enqueued to outbox (CorrelationId={CorrelationId})", messageType, correlationId);
        }
    }
}
