namespace Shared.Infra.Messaging;

public sealed class AwsMessagingOptions
{
    public bool Enabled { get; set; }
    public string Region { get; set; } = "us-east-1";
    /// <summary>Fallback SNS topic ARN for publish routes without an explicit destination.</summary>
    public string? SnsTopicArn { get; set; }
    /// <summary>Fallback SQS queue URL for consume routes without an explicit destination.</summary>
    public string? SqsQueueUrl { get; set; }
    /// <summary>Long-poll wait per receive call (seconds, max 20).</summary>
    public int WaitTimeSeconds { get; set; } = 20;
    public int MaxNumberOfMessages { get; set; } = 10;
    /// <summary>Visibility timeout applied on receive; should exceed worst-case handler time.</summary>
    public int VisibilityTimeoutSeconds { get; set; } = 300;
}