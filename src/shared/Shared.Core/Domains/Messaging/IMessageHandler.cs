namespace Shared.Core.Domains.Messaging;

public interface IMessageHandler<T>
{
    Task HandleAsync(MessageEnvelope<T> message, CancellationToken cancellationToken);
}
