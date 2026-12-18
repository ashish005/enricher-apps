namespace Shared.Core;

/// <summary>
/// Reconfigures a running message consumer's destination/provider at runtime
/// without restarting the application. Used when you need to switch which
/// channel (Kafka topic, SNS topic, SQS queue, etc.) a consumer drains.
/// </summary>
public interface IMessageConsumerReconfigurer
{
    /// <summary>
    /// Switches the named consumer to a new destination/provider. The consumer
    /// will stop draining the old channel and start draining the new one on the
    /// next cycle. In-flight messages complete before the switch takes effect.
    /// </summary>
    Task ReconfigureAsync(
        string consumerName,
        string destination,
        MessageProvider provider,
        CancellationToken ct = default);

    /// <summary>Returns the currently configured destination/provider for a consumer.</summary>
    (string Destination, MessageProvider Provider) GetConfiguration(string consumerName);
}
