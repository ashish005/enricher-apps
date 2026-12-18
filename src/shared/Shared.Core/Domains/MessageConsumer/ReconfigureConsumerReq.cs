namespace Shared.Core;

/// <summary>
/// Request to reconfigure a running message consumer's destination/provider at runtime.
/// Published to the outbox by the API; processed by <see cref="ReconfigureConsumerHandler"/>
/// in the worker.
/// </summary>
public sealed record ReconfigureConsumerReq(string ConsumerName, string Destination, string ProviderName)
{
    public MessageProvider Provider => ProviderName switch
    {
        "Kafka" => MessageProvider.Kafka,
        "AwsSnsSqs" => MessageProvider.AwsSnsSqs,
        "Channel" => MessageProvider.Channel,
        "Background" => MessageProvider.Background,
        _ => throw new ArgumentException($"Unknown provider '{ProviderName}'", nameof(ProviderName))
    };
}
