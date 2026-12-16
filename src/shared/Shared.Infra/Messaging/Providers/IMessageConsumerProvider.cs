using Shared.Core;

namespace Shared.Infra.Messaging;

/// <summary>A single consumed message with explicit ack/nack semantics.</summary>
public sealed class ConsumedMessage
{
    public required string Destination { get; init; }
    public required string SerializedEnvelope { get; init; }

    /// <summary>Commit the message (offset commit / SQS delete). Called after successful processing.</summary>
    public required Func<CancellationToken, Task> AcknowledgeAsync { get; init; }

    /// <summary>Release the message for redelivery (Kafka seek-back / SQS visibility reset).</summary>
    public Func<CancellationToken, Task>? AbandonAsync { get; init; }
}

/// <summary>
/// Transport-level consume contract for broker providers. The returned enumerable
/// yields until cancelled; each item must be acknowledged or abandoned by the caller.
/// </summary>
public interface IMessageConsumerProvider : IAsyncDisposable
{
    MessageProvider Provider { get; }

    IAsyncEnumerable<ConsumedMessage> ConsumeAsync(string destination, CancellationToken ct = default);
}
