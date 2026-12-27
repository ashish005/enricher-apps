namespace Shared.Worker;

/// <summary>
/// Tuning for the outbox drain loop. Bind from configuration section "OutboxProcessor".
/// </summary>
public class OutboxProcessorOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);
    public int BatchSize { get; set; } = 20;
    public int MaxRetries { get; set; } = 5;
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxConcurrency { get; set; } = 4;
    public int BaseRetryDelayMinutes { get; set; } = 1;
}

/// <summary>
/// Tuning for a broker message consumer. Bind from configuration section "MessageConsumer:{ConsumerName}".
/// </summary>
public class MessageConsumerOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(5);
    public int MaxRetries { get; set; } = 5;
    public int BaseRetryDelayMinutes { get; set; } = 1;
}
