using Shared.Core;

namespace Shared.Infra.Messaging;

/// <summary>
/// Transport-level publish contract. Implementations are keyed by
/// <see cref="MessageProvider"/> and resolved by the routing publisher.
/// </summary>
public interface IMessagePublisherProvider
{
    MessageProvider Provider { get; }

    /// <param name="destination">Provider-specific target resolved from the message route
    /// (outbox destination name, Kafka topic, SNS topic ARN).</param>
    /// <param name="serializedEnvelope">Serialized <see cref="MessageEnvelope{T}"/>.</param>
    Task PublishAsync(string destination, string serializedEnvelope, CancellationToken ct = default);
}
