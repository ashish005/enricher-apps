using Shared.Core;

namespace Shared.Infra.Messaging;

/// <summary>Creates envelopes with sensible defaults filled from the ambient tenant context.</summary>
public static class MessageEnvelopeFactory
{
    public static MessageEnvelope<T> Create<T>(
        T payload,
        ITenantContext? tenant = null,
        MessagePriority priority = MessagePriority.Normal,
        MessageActorType actorType = MessageActorType.System,
        Guid? userId = null,
        string? correlationId = null,
        string? causationId = null,
        Guid? orgId = null,
        Guid? orgBranchId = null,
        string? messageType = null)
    {
        var resolvedOrg = orgId ?? tenant?.OrgId;
        var resolvedBranch = orgBranchId ?? tenant?.OrgBranchId;

        if (actorType == MessageActorType.User && userId is null)
            userId = tenant?.IsInitialized == true && !tenant.IsSystemContext ? tenant.UserId : null;

        if (resolvedOrg is null || resolvedOrg == Guid.Empty)
            throw new InvalidOperationException("Cannot create a message envelope without an OrgId (pass orgId or run in a tenant context).");

        return new MessageEnvelope<T>(
            MessageId: Guid.NewGuid(),
            MessageType: messageType ?? typeof(T).FullName ?? typeof(T).Name,
            OrgUnitId: resolvedOrg.Value,
            OrgBranchId: resolvedBranch ?? Guid.Empty,
            Priority: priority,
            Payload: payload,
            ActorType: actorType,
            UserId: userId,
            CorrelationId: correlationId,
            CausationId: causationId);
    }
}
