namespace Shared.Infra.Messaging;

public sealed class KafkaMessagingOptions
{
    public bool Enabled { get; set; }
    public string BootstrapServers { get; set; } = "localhost:9092";
    public string GroupId { get; set; } = "enricher-workers";
    public int SessionTimeoutMs { get; set; } = 30_000;
    public int MaxPollIntervalMs { get; set; } = 300_000;
    /// <summary>Producer acks: 0=none, 1=leader, all=all in-sync replicas.</summary>
    public string Acks { get; set; } = "all";
    public bool EnableIdempotence { get; set; } = true;
}