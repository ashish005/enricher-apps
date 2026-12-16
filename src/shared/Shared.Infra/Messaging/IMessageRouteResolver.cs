namespace Shared.Infra.Messaging;

using Shared.Core.Enums;

public sealed record MessageRoutingContext(Type MessageType);
public sealed record MessageRouteDecision(MessageProvider Provider, string? Destination, int MaxAttempts);

public interface IMessageRouteResolver
{
    Task<MessageRouteDecision> ResolveAsync(MessageDirection Direction, MessageRoutingContext context, CancellationToken cancellationToken);
}

public sealed class DatabaseMessageRouteResolver : IMessageRouteResolver
{
    public Task<MessageRouteDecision> ResolveAsync(MessageDirection direction, MessageRoutingContext context, CancellationToken cancellationToken)
        => Task.FromResult(new MessageRouteDecision(MessageProvider.Background, null, 3));
}
