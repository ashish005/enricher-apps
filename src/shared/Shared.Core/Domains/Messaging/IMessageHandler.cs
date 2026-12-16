namespace Shared.Core;

public interface IMessageHandler<T>
{
    Task HandleAsync(MessageEnvelope<T> message, CancellationToken cancellationToken);
}
