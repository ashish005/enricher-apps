namespace Shared.Infra.Providers;

public class PlatformOptions
{
    public SourceOfTruth SourceOfTruth { get; set; } = SourceOfTruth.Hybrid;
    public OfflineOptions Offline { get; set; } = new();
    public ProviderOptions Payment { get; set; } = new(ProviderType.Payment);
    public ProviderOptions Notification { get; set; } = new(ProviderType.Notification);
    public ProviderOptions Accounting { get; set; } = new(ProviderType.Accounting);
    public ProviderOptions Identity { get; set; } = new(ProviderType.Identity);
}

public class ProviderOptions
{
    public ProviderOptions() { }
    public ProviderOptions(ProviderType type) => Type = type;

    public ProviderType Type { get; set; }
    public string Name { get; set; } = "null";
    public bool Enabled { get; set; }
    public List<string> FailOver { get; set; } = new();
    public string SecretRef { get; set; } = string.Empty;
}

public class OfflineOptions
{
    public bool Enabled { get; set; } = true;
    public bool SyncOnReconnect { get; set; } = true;
    public int MaxQueueOperations { get; set; } = 500;
    public string SyncEndpoint { get; set; } = string.Empty;
}
