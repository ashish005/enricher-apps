namespace Shared.Core;

public enum MessageActorType
{
    User = 1,
    System = 2
}

public abstract record MessageEnvelopeBase(
    Guid MessageId,
    string MessageType,
    Guid OrgUnitId,
    Guid OrgBranchId,
    MessagePriority Priority,
    MessageActorType ActorType,
    Guid? UserId,
    string? CorrelationId,
    string? CausationId);

public sealed record MessageEnvelope<T>(
    Guid MessageId,
    string MessageType,
    Guid OrgUnitId,
    Guid OrgBranchId,
    MessagePriority Priority,
    T Payload,
    MessageActorType ActorType,
    Guid? UserId,
    string? CorrelationId,
    string? CausationId
) : MessageEnvelopeBase(MessageId, MessageType, OrgUnitId, OrgBranchId, Priority, ActorType, UserId, CorrelationId, CausationId);
