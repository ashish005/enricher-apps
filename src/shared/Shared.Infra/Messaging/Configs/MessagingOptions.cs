namespace Shared.Infra.Messaging;

/// <summary>
/// Bound from the "Messaging" configuration section. Broker providers are only
/// registered/started when their sub-section is enabled, so services that never
/// route to Kafka/SNS pay nothing for them.
/// </summary>
public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";

    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Stable identifier for this process used as the outbox/inbox lease owner.
    /// Defaults to machine:pid when unset.
    /// </summary>
    public string? InstanceId { get; set; }

    /// <summary>How long resolved message routes are cached (seconds).</summary>
    public int RouteCacheSeconds { get; set; } = 30;

    /// <summary>Default attempt cap when no MessageRoute row matches.</summary>
    public int DefaultMaxAttempts { get; set; } = 5;

    public KafkaMessagingOptions Kafka { get; set; } = new();
    public AwsMessagingOptions Aws { get; set; } = new();
}
