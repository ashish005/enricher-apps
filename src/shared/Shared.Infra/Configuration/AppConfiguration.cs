using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace Shared.Infra;

/// <summary>
/// Singleton snapshot of the full environment configuration, populated once at startup.
/// Every flat key is exposed as a strongly-typed property (keys canonicalized to "Section:Key",
/// case-insensitive; both "__" and ":" inputs resolve identically), so consumers read config
/// from properties instead of touching IConfiguration per call. Complex section-bound settings
/// (Edu:Platform, Resilience, Messaging, OutboxProcessor) stay bound via their options classes.
/// </summary>
public sealed class AppConfiguration
{
    private readonly IReadOnlyDictionary<string, string> _values;

    public AppConfiguration(IConfiguration configuration)
    {
        _values = configuration
            .AsEnumerable()
            .Where(kv => kv.Value is not null)
            .GroupBy(kv => kv.Key.Replace("__", ":"), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Last().Value!, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>All configuration keys in canonical "Section:Key" form.</summary>
    public IReadOnlyDictionary<string, string> Values => _values;

    private string? Raw(string key) => _values.TryGetValue(key.Replace("__", ":"), out var v) ? v : null;

    public string? GetString(string key, string? defaultValue = null) => Raw(key) ?? defaultValue;

    public string Required(string key) =>
        Raw(key) is { } v && !string.IsNullOrWhiteSpace(v)
            ? v
            : throw new InvalidOperationException($"Configuration '{key}' is required but missing or empty.");

    public int GetInt(string key, int defaultValue) =>
        int.TryParse(Raw(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : defaultValue;

    public long GetLong(string key, long defaultValue) =>
        long.TryParse(Raw(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : defaultValue;

    public double GetDouble(string key, double defaultValue) =>
        double.TryParse(Raw(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : defaultValue;

    public bool GetBool(string key, bool defaultValue) => bool.TryParse(Raw(key), out var v) ? v : defaultValue;

    public TimeSpan GetTimeSpan(string key, TimeSpan defaultValue) =>
        TimeSpan.TryParse(Raw(key), CultureInfo.InvariantCulture, out var v) ? v : defaultValue;

    public Guid? GetGuid(string key) => Guid.TryParse(Raw(key), out var v) ? v : null;

    public decimal GetDecimal(string key, decimal defaultValue) =>
        decimal.TryParse(Raw(key), NumberStyles.Number, CultureInfo.InvariantCulture, out var v) ? v : defaultValue;

    /// <summary>Configured value for <paramref name="key"/> parsed as <typeparamref name="T"/>, or <paramref name="defaultValue"/> when absent/unparseable.</summary>
    public T GetValue<T>(string key, T defaultValue)
    {
        var raw = Raw(key);
        if (raw is null) return defaultValue;
        try
        {
            if (typeof(T) == typeof(string)) return (T)(object)raw;
            if (typeof(T) == typeof(bool)) return (T)(object)(bool.TryParse(raw, out var b) ? b : default);
            if (typeof(T) == typeof(int)) return (T)(object)(int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i) ? i : default);
            if (typeof(T) == typeof(long)) return (T)(object)(long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var l) ? l : default);
            if (typeof(T) == typeof(double)) return (T)(object)(double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : default);
            if (typeof(T) == typeof(TimeSpan)) return (T)(object)(TimeSpan.TryParse(raw, CultureInfo.InvariantCulture, out var ts) ? ts : default);
            if (typeof(T) == typeof(Guid)) return (T)(object)(Guid.TryParse(raw, out var g) ? g : Guid.Empty);
            if (typeof(T) == typeof(decimal)) return (T)(object)(decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var m) ? m : default);
            return (T)Convert.ChangeType(raw, typeof(T), CultureInfo.InvariantCulture);
        }
        catch { return defaultValue; }
    }

    // ---------- Identity / connection / Enricher AI ----------
    public string ConnectionString => Required("ConnectionStrings:DefaultConnection");
    public string IdentityAuthority => Required("IdentityAuthentication:Authority");
    public string IdentityAudience => Required("IdentityAuthentication:Audience");
    public string EnricherAiBaseUrl => GetString("EnricherAi:BaseUrl")?.TrimEnd('/') ?? string.Empty;
    public string? EnricherAiServiceToken => GetString("EnricherAi:ServiceToken");
    public int IdentitySessionCacheMinutes => GetInt("Identity:SessionCacheMinutes", 5);
    public bool MessagingEnabled => GetBool("Messaging:Enabled", true);

    // ---------- Tenancy / notification cache & retry ----------
    public int MappingCacheMinutes => GetInt("Tenancy:MappingCacheMinutes", 5);
    public int BranchCacheMinutes => GetInt("Tenancy:BranchCacheMinutes", 30);
    public int NotificationMaxAttempts => GetInt("Notification:MaxAttempts", 3);

    // ---------- Worker tuning (minutes/seconds values, as previously read) ----------
    public int WorkerBranchSeedMinutes => GetInt("Worker:BranchSeedMinutes", 10);
    public int WorkerBranchSeedBatchSize => GetInt("Worker:BranchSeedBatchSize", 50);
    public int WorkerAccountSyncMinutes => GetInt("Worker:AccountSyncMinutes", 1);
    public int WorkerAccountSyncBatchSize => GetInt("Worker:AccountSyncBatchSize", 50);
    public int WorkerPaymentSyncMinutes => GetInt("Worker:PaymentSyncMinutes", 5);
    public int WorkerPaymentSyncBatchSize => GetInt("Worker:PaymentSyncBatchSize", 50);
    public int WorkerNotificationDeliveryMinutes => GetInt("Worker:NotificationDeliveryMinutes", 5);
    public int WorkerNotificationDeliveryBatchSize => GetInt("Worker:NotificationDeliveryBatchSize", 50);
    public int WorkerSyncMinutes => GetInt("Worker:SyncMinutes", 5);
    public int WorkerSyncBatchSize => GetInt("Worker:SyncBatchSize", 50);
    public int WorkerSyncStepTimeoutSeconds => GetInt("Worker:SyncStepTimeoutSeconds", 120);
    public int WorkerInspectionSweepMinutes => GetInt("Worker:InspectionSweepMinutes", 60);
    public int WorkerInspectionSweepBatchSize => GetInt("Worker:InspectionSweepBatchSize", 50);
    public int WorkerRentalAutomationMinutes => GetInt("Worker:RentalAutomationMinutes", 60);
    public int WorkerRentalAutomationBatchSize => GetInt("Worker:RentalAutomationBatchSize", 50);
    public int WorkerPayoutMinutes => GetInt("Worker:PayoutMinutes", 60);
    public int WorkerPayoutBatchSize => GetInt("Worker:PayoutBatchSize", 50);
}
