using Shared.Core;

namespace Shared.Infra.Messaging;

public interface IMessageHandler<T>
{
    Task HandleAsync(MessageEnvelope<T> message, CancellationToken cancellationToken);
}
