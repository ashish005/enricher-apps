using System.ComponentModel.DataAnnotations;

namespace Shared.Core;

/// <summary>
/// DB-driven routing rule: maps a message type + direction to a provider/destination.
/// Highest <see cref="Priority"/> wins among enabled, in-window routes. Rows are
/// cached briefly by the route resolver; changes take effect within the cache TTL.
/// Not tenant-scoped — routing is platform configuration.
/// </summary>
public class MessageRoute : BaseEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>Payload type full name (e.g. "Shared.Core.SeedReq") or envelope MessageType.</summary>
    [StringLength(400)]
    public string MessageType { get; set; } = string.Empty;

    public MessageDirection Direction { get; set; } = MessageDirection.Publish;
    public MessageProvider Provider { get; set; } = MessageProvider.Background;

    /// <summary>Provider-specific target: outbox destination name, Kafka topic, SNS topic ARN, SQS queue URL.</summary>
    [StringLength(500)]
    public string? Destination { get; set; }

    /// <summary>Higher wins when multiple routes match.</summary>
    public int Priority { get; set; }

    public bool Enabled { get; set; } = true;
    public int MaxAttempts { get; set; } = 5;

    public DateTimeOffset? EffectiveFrom { get; set; }
    public DateTimeOffset? EffectiveTo { get; set; }
}

public enum MessageProvider
{
    Background,
    Kafka,
    AwsSnsSqs,
    Channel
}

public enum MessageDirection
{
    Publish,
    Consume
}