namespace Shared.Core.Enums;



public enum MessageProvider
{
    Background,
    Kafka,
    AwsSnsSqs
}

public enum MessageDirection
{
    Publish,
    Consume
}

public enum NotificationChannelEnum
{
    Email = 1,
    Sms = 2,
    Push = 3,
    InApp = 4,
    Teams = 5,
    Slack = 6,
    WhatsApp = 7,
    Webhook = 8
}

public enum NotificationPriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}

public enum NotificationStatus
{
    Pending = 1,
    Processing = 2,
    Sent = 3,
    Failed = 4,
    Cancelled = 5
}

public enum NotificationFailureType
{
    None = 0,
    Transient = 1,
    Permanent = 2,
    RateLimited = 3,
    InvalidRecipient = 4,
    ProviderUnavailable = 5
}

public enum MessagePriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}

/// <summary>Payment method for transactions.</summary>
public enum PaymentMethod
{
    Cash = 1,
    Online = 2,
    EnricherAiPay = 3
}

public enum MessageTransport
{
    BackgroundQueue = 1,
    Kafka = 2,
    Sqs = 3,
    RabbitMq = 4,
    AzureServiceBus = 5
}

public enum NotificationPreferenceMode
{
    UserControlled = 1,
    TenantControlled = 2,
    Mandatory = 3
}

public static class NOTIFICATION_ENUM
{
    public static class TYPE_ENUM
    {
        public const string SYSTEM = "SYSTEM";
        public const string ACCOUNTING = "ACCOUNTING";
        public const string INVOICE = "INVOICE";
        public const string FINANCE = "FINANCE";
        public const string COMPLIANCE = "COMPLIANCE";
        public const string TASK = "TASK";
        public const string SLA = "SLA";
    }

    public static class CATEGORY_ENUM
    {
        public const string EVENT = "EVENT";
        public const string REMINDER = "REMINDER";
        public const string ALERT = "ALERT";
        public const string ERROR = "ERROR";
        public const string INFO = "INFO";
    }
}
