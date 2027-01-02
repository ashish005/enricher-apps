using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Infra.Http;

/// <summary>
/// Configuration for the enricher-ai-extension downstream API. Bound from the
/// <c>EnricherAi</c> section: non-secret settings (AuthType, AuthHeaderName, Timeout)
/// live in appsettings.json; BaseUrl and ApiKey come from .env
/// (<c>EnricherAi__BaseUrl</c>, <c>EnricherAi__ApiKey</c>).
/// </summary>
public sealed class EnricherAiOptions : DownstreamApiOptions
{
    public const string SectionName = "ExternalApis:EnricherApi";
}

/// <summary>
/// Default <see cref="IEnricherAiClient"/> over the shared downstream HTTP pipeline
/// (<see cref="IAuthenticatedHttpClient"/>): named HttpClient with ApiKey auth,
/// correlation ID, default headers, retry on transient failures and a configurable
/// timeout — all driven by the <c>EnricherAi</c> config section.
/// All methods degrade gracefully: when <c>EnricherAi__BaseUrl</c> is unset or a call
/// fails they return null/empty so polling workers retry later and the identity
/// fallback fails closed.
/// </summary>
public sealed class EnricherAiClient : DownstreamServiceBase, IEnricherAiClient
{
    private readonly ILogger<EnricherAiClient> _logger;
    private readonly EnricherAiOptions _options;

    public EnricherAiClient(IAuthenticatedHttpClient client, IOptions<EnricherAiOptions> options, ILogger<EnricherAiClient> logger)
        : base(client)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IdentityContextDto?> GetIdentityContextAsync(string externalSubject, CancellationToken ct = default)
    {
        var el = await GetJsonAsync($"/api/v1/identity/by-subject/{Uri.EscapeDataString(externalSubject)}", ct);
        if (el is null) return null;
        return Parse(el.Value, root =>
        {
            var orgId = JsonFlex.GetGuid(root, "orgId", "tenantId", "OrgId", "TenantId");
            return orgId is null ? null : new IdentityContextDto(
                orgId.Value,
                JsonFlex.GetGuid(root, "orgBranchId", "branchId", "OrgBranchId", "BranchId") ?? Guid.Empty,
                JsonFlex.GetString(root, "countryCode", "CountryCode"),
                JsonFlex.GetString(root, "email", "Email"),
                JsonFlex.GetString(root, "displayName", "name", "DisplayName", "Name"),
                JsonFlex.GetGuidSet(root, "roleIds", "RoleIds"),
                JsonFlex.GetStringSet(root, "permissions", "roles", "Permissions", "Roles"));
        });
    }

    public async Task<BranchRef?> GetBranchAsync(Guid branchId, CancellationToken ct = default)
    {
        var el = await GetJsonAsync($"/api/v1/Branch/{branchId}/branch-sync-info", ct);
        return el is null ? null : Parse(el.Value, ParseBranch);
    }

    private static readonly string[] BranchIdAliases = ["id", "Id"];
    private static readonly string[] BranchOrgIdAliases = ["orgId", "tenantId", "orgUnitId", "OrgId", "TenantId", "OrgUnitId"];
    private static readonly string[] BranchNameAliases = ["name", "Name"];
    private static readonly string[] BranchCountryAliases = ["countryCode", "CountryCode"];
    private static readonly string[] BranchTimeZoneAliases = ["timeZoneId", "TimeZoneId", "tz", "Tz"];
    private static readonly string[] BranchAddressAliases = ["address", "Address"];
    private static readonly string[] BranchRegionAliases = ["region", "Region"];
    private static readonly string[] BranchCityAliases = ["city", "City"];
    private static readonly string[] BranchPostalCodeAliases = ["postalCode", "PostalCode"];
    private static readonly string[] BranchCurrencyAliases = ["currencyCode", "CurrencyCode"];

    private static BranchRef? ParseBranch(JsonElement el)
    {
        var id = JsonFlex.GetGuid(el, BranchIdAliases);
        return id is null ? null : new BranchRef(
            id.Value,
            JsonFlex.GetGuid(el, BranchOrgIdAliases),
            JsonFlex.GetString(el, BranchNameAliases),
            JsonFlex.GetString(el, BranchAddressAliases),
            JsonFlex.GetString(el, BranchCountryAliases),
            JsonFlex.GetString(el, BranchRegionAliases),
            JsonFlex.GetString(el, BranchCityAliases),
            JsonFlex.GetString(el, BranchPostalCodeAliases),
            JsonFlex.GetString(el, BranchTimeZoneAliases),
            JsonFlex.GetString(el, BranchCurrencyAliases));
    }

    public async Task<PaymentStatusDto?> CreatePaymentRequestAsync(PaymentRequestDto request, CancellationToken ct = default)
    {
        var el = await PostJsonAsync("/api/v1/payments/requests", new
        {
            idempotencyKey = request.IdempotencyKey,
            amount = request.Amount,
            currencyCode = request.CurrencyCode,
            paymentMethod = request.PaymentMethod,
            partyRef = request.PartyRef,
            description = request.Description,
        }, request.IdempotencyKey, ct);
        return el is null ? null : ParsePaymentStatus(el.Value);
    }

    public async Task<PaymentStatusDto?> GetPaymentStatusAsync(string idempotencyKey, CancellationToken ct = default)
    {
        var el = await GetJsonAsync($"/api/v1/payments/status/{Uri.EscapeDataString(idempotencyKey)}", ct);
        return el is null ? null : ParsePaymentStatus(el.Value);
    }

    public async Task<string?> CreateVoucherAsync(VoucherRequestDto request, CancellationToken ct = default)
    {
        var el = await PostJsonAsync("/api/v1/finance/vouchers", new
        {
            idempotencyKey = request.IdempotencyKey,
            amount = request.Amount,
            currencyCode = request.CurrencyCode,
            paymentMethod = request.PaymentMethod,
            externalPaymentRef = request.ExternalPaymentRef,
            description = request.Description,
        }, request.IdempotencyKey, ct);
        return el is null ? null : Parse(el.Value, root => JsonFlex.GetString(root, "voucherRef", "externalVoucherRef", "VoucherRef", "id", "Id"));
    }

    public async Task<string?> CreateFinanceDocumentAsync(FinanceDocumentRequestDto request, CancellationToken ct = default)
    {
        var el = await PostJsonAsync("/api/v1/finance/documents", new
        {
            idempotencyKey = request.IdempotencyKey,
            kind = request.Kind,
            amount = request.Amount,
            currencyCode = request.CurrencyCode,
            partyRef = request.PartyRef,
            description = request.Description,
        }, request.IdempotencyKey, ct);
        return el is null ? null : Parse(el.Value, root => JsonFlex.GetString(root, "documentRef", "externalInvoiceId", "id", "Id"));
    }

    public async Task<AccountProvisionResultDto?> ProvisionAccountAsync(AccountProvisionRequestDto request, CancellationToken ct = default)
    {
        var el = await PostJsonAsync("/api/v1/accounts/provision", new
        {
            idempotencyKey = request.IdempotencyKey,
            email = request.Email,
            mobileNo = request.MobileNo,
            displayName = request.DisplayName,
            role = request.Role,
        }, request.IdempotencyKey, ct);
        return el is null ? null : Parse(el.Value, root => new AccountProvisionResultDto(
            JsonFlex.GetString(root, "externalUserId", "userId", "UserId", "id", "Id"),
            JsonFlex.GetString(root, "externalSubject", "subject", "ExternalSubject", "Sub")));
    }

    private bool IsConfigured => !string.IsNullOrWhiteSpace(_options.BaseUrl);

    private async Task<JsonElement?> GetJsonAsync(string path, CancellationToken ct)
    {
        if (!IsConfigured) return null;
        try
        {
            return await Client.GetAsync<JsonElement>(path, ct);
        }
        catch (Exception ex)
        {
            LogFailure("GET", path, ex);
            return null;
        }
    }

    private async Task<JsonElement?> PostJsonAsync(string path, object body, string? idempotencyKey, CancellationToken ct)
    {
        if (!IsConfigured) return null;
        try
        {
            var headers = idempotencyKey is null
                ? null
                : new Dictionary<string, string> { ["Idempotency-Key"] = idempotencyKey };
            return await Client.PostAsync<JsonElement>(path, body, headers, ct);
        }
        catch (Exception ex)
        {
            LogFailure("POST", path, ex);
            return null;
        }
    }

    private void LogFailure(string method, string path, Exception ex)
    {
        // Cancellation under a caller/timeout budget is routine — Debug; real failures are Warning.
        if (ex is OperationCanceledException)
            _logger.LogDebug(ex, "EnricherAi {Method} {Path} canceled", method, path);
        else
            _logger.LogWarning(ex, "EnricherAi {Method} {Path} failed", method, path);
    }

    private static T? Parse<T>(JsonElement root, Func<JsonElement, T?> selector) where T : class
    {
        if (root.ValueKind != JsonValueKind.Object) return null;
        // Unwrap a { "data": {...} } envelope when present.
        if (root.TryGetProperty("data", out var data)
            && data.ValueKind is JsonValueKind.Object)
            root = data;
        return selector(root);
    }

    private static PaymentStatusDto? ParsePaymentStatus(JsonElement root) =>
        Parse(root, el => new PaymentStatusDto(
            JsonFlex.GetString(el, "externalPaymentRef", "ExternalPaymentRef", "reference", "Reference"),
            JsonFlex.GetString(el, "status", "Status"),
            JsonFlex.GetDecimal(el, "confirmedAmount", "ConfirmedAmount", "amount", "Amount")));
}

/// <summary>Lenient JSON property readers (ai-ext payload casing varies by endpoint).</summary>
internal static class JsonFlex
{
    public static string? GetString(JsonElement el, params string[] names)
    {
        foreach (var name in names)
            if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String)
                return v.GetString();
        return null;
    }

    public static Guid? GetGuid(JsonElement el, params string[] names)
    {
        var s = GetString(el, names);
        return Guid.TryParse(s, out var g) ? g : null;
    }

    public static int? GetInt(JsonElement el, params string[] names)
    {
        foreach (var name in names)
        {
            if (!el.TryGetProperty(name, out var v)) continue;
            if (v.ValueKind == JsonValueKind.Number && v.TryGetInt32(out var i)) return i;
            if (v.ValueKind == JsonValueKind.String && int.TryParse(v.GetString(), out var s)) return s;
        }
        return null;
    }

    public static decimal? GetDecimal(JsonElement el, params string[] names)
    {
        foreach (var name in names)
        {
            if (!el.TryGetProperty(name, out var v)) continue;
            if (v.ValueKind == JsonValueKind.Number && v.TryGetDecimal(out var d)) return d;
            if (v.ValueKind == JsonValueKind.String && decimal.TryParse(v.GetString(), out var s)) return s;
        }
        return null;
    }

    public static HashSet<Guid> GetGuidSet(JsonElement el, params string[] names)
    {
        var set = new HashSet<Guid>();
        foreach (var name in names)
        {
            if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array)
                foreach (var item in v.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String && Guid.TryParse(item.GetString(), out var g))
                        set.Add(g);
        }
        return set;
    }

    public static HashSet<string> GetStringSet(JsonElement el, params string[] names)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names)
        {
            if (el.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Array)
                foreach (var item in v.EnumerateArray())
                    if (item.ValueKind == JsonValueKind.String && item.GetString() is { } s && !string.IsNullOrWhiteSpace(s))
                        set.Add(s);
        }
        return set;
    }
}
