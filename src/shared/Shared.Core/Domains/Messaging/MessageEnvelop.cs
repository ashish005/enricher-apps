namespace Shared.Core.Domains.Messaging;

public enum MessageProcessingResult
{
    Success = 1,
    Retry = 2,
    DeadLetter = 3,
    Ignore = 4
}

public enum MessagePriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}

public enum MessageActorType
{
    User = 1,
    System = 2
}

public abstract record MessageEnvelopeBase(
    Guid MessageId,
    string MessageType,
    Guid OrgId,
    Guid OrgBranchId,
    MessagePriority Priority,
    MessageActorType ActorType,
    Guid? UserId,
    string? CorrelationId,
    string? CausationId);

public sealed record MessageEnvelope<T>(
    Guid MessageId,
    string MessageType,
    Guid OrgId,
    Guid OrgBranchId,
    MessagePriority Priority,
    T Payload,
    MessageActorType ActorType,
    Guid? UserId,
    string? CorrelationId,
    string? CausationId
): MessageEnvelopeBase(MessageId, MessageType, OrgId, OrgBranchId, Priority, ActorType, UserId, CorrelationId, CausationId);
