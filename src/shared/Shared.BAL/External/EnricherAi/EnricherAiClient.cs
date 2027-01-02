using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Infra.Resilience;

namespace Shared.Infra.EnricherAi;

/// <summary>Default <see cref="IEnricherAiClient"/> over a shared HttpClient. See interface docs.</summary>
public sealed class EnricherAiClient(AppConfiguration configuration, CircuitBreaker circuitBreaker, ILogger<EnricherAiClient> logger) : IEnricherAiClient
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(15) };
    private readonly CircuitBreaker _circuitBreaker = circuitBreaker;
    private string? BaseUrl => configuration.EnricherAiBaseUrl;

    public async Task<IdentityContextDto?> GetIdentityContextAsync(string externalSubject, CancellationToken ct = default)
    {
        var json = await GetJsonAsync($"/api/v1/identity/by-subject/{Uri.EscapeDataString(externalSubject)}", ct);
        if (json is null) return null;
        return Parse(json, root =>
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

    // public async Task<IReadOnlyList<TenantRef>> GetTenantsAsync(CancellationToken ct = default)
    // {
    //     var json = await GetJsonAsync("/api/v1/Tenant", ct);
    //     return json is null ? [] : ParseList(json, el =>
    //     {
    //         var id = JsonFlex.GetGuid(el, "id", "Id");
    //         return id is null ? null : new TenantRef(id.Value, JsonFlex.GetString(el, "name", "Name"));
    //     });
    // }

    // public async Task<IReadOnlyList<BranchRef>> GetBranchesAsync(CancellationToken ct = default)
    // {
    //     var json = await GetJsonAsync("/api/v1/Branch", ct);
    //     return json is null ? [] : ParseList(json, ParseBranch);
    // }

    public async Task<BranchRef?> GetBranchAsync(Guid branchId, CancellationToken ct = default)
    {
        var json = await GetJsonAsync($"/api/v1/Branch/{branchId}/branch-sync-info", ct);
        var branch = json is null ? null : Parse(json, ParseBranch);
        return branch;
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
        var body = JsonSerializer.Serialize(new
        {
            idempotencyKey = request.IdempotencyKey,
            amount = request.Amount,
            currencyCode = request.CurrencyCode,
            paymentMethod = request.PaymentMethod,
            partyRef = request.PartyRef,
            description = request.Description,
        });
        var json = await PostJsonAsync("/api/v1/payments/requests", body, request.IdempotencyKey, ct);
        return json is null ? null : ParsePaymentStatus(json);
    }

    public async Task<PaymentStatusDto?> GetPaymentStatusAsync(string idempotencyKey, CancellationToken ct = default)
    {
        var json = await GetJsonAsync($"/api/v1/payments/status/{Uri.EscapeDataString(idempotencyKey)}", ct);
        return json is null ? null : ParsePaymentStatus(json);
    }

    public async Task<string?> CreateVoucherAsync(VoucherRequestDto request, CancellationToken ct = default)
    {
        var body = JsonSerializer.Serialize(new
        {
            idempotencyKey = request.IdempotencyKey,
            amount = request.Amount,
            currencyCode = request.CurrencyCode,
            paymentMethod = request.PaymentMethod,
            externalPaymentRef = request.ExternalPaymentRef,
            description = request.Description,
        });
        var json = await PostJsonAsync("/api/v1/finance/vouchers", body, request.IdempotencyKey, ct);
        return json is null ? null : Parse(json, root => JsonFlex.GetString(root, "voucherRef", "externalVoucherRef", "VoucherRef", "id", "Id"));
    }

    public async Task<string?> CreateFinanceDocumentAsync(FinanceDocumentRequestDto request, CancellationToken ct = default)
    {
        var body = JsonSerializer.Serialize(new
        {
            idempotencyKey = request.IdempotencyKey,
            kind = request.Kind,
            amount = request.Amount,
            currencyCode = request.CurrencyCode,
            partyRef = request.PartyRef,
            description = request.Description,
        });
        var json = await PostJsonAsync("/api/v1/finance/documents", body, request.IdempotencyKey, ct);
        return json is null ? null : Parse(json, root => JsonFlex.GetString(root, "documentRef", "externalInvoiceId", "id", "Id"));
    }

    public async Task<AccountProvisionResultDto?> ProvisionAccountAsync(AccountProvisionRequestDto request, CancellationToken ct = default)
    {
        var body = JsonSerializer.Serialize(new
        {
            idempotencyKey = request.IdempotencyKey,
            email = request.Email,
            mobileNo = request.MobileNo,
            displayName = request.DisplayName,
            role = request.Role,
        });
        var json = await PostJsonAsync("/api/v1/accounts/provision", body, request.IdempotencyKey, ct);
        return json is null ? null : Parse(json, root => new AccountProvisionResultDto(
            JsonFlex.GetString(root, "externalUserId", "userId", "UserId", "id", "Id"),
            JsonFlex.GetString(root, "externalSubject", "subject", "ExternalSubject", "Sub")));
    }

    private async Task<string?> GetJsonAsync(string path, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(BaseUrl)) return null;
        try
        {
            return await _circuitBreaker.ExecuteAsync(async _ =>
                await RetryPolicy.ExecuteAsync(async c =>
                {
                    using var request = NewRequest(HttpMethod.Get, BaseUrl + path);
                    using var response = await Http.SendAsync(request, c);
                    return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(c) : null;
                }, 3, TimeSpan.FromSeconds(1), ct),
                "enricher-ai", ct);
        }
        catch (CircuitBreakerOpenException ex)
        {
            logger.LogWarning(ex, "EnricherAi circuit open — degrading GET {Path}", path);
            return null;
        }
        catch (Exception ex)
        {
            // Caller/timeout cancellation is expected under the 3s branch-fetch budget — Debug, not Warning.
            if (ex is OperationCanceledException && ct.IsCancellationRequested)
                logger.LogDebug(ex, "EnricherAi GET {Path} canceled", path);
            else
                logger.LogWarning(ex, "EnricherAi GET {Path} failed after retries", path);
            return null;
        }
    }

    private async Task<string?> PostJsonAsync(string path, string body, string idempotencyKey, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(BaseUrl)) return null;
        try
        {
            return await _circuitBreaker.ExecuteAsync(async _ =>
                await RetryPolicy.ExecuteAsync(async c =>
                {
                    using var request = NewRequest(HttpMethod.Post, BaseUrl + path);
                    request.Content = new StringContent(body, Encoding.UTF8, "application/json");
                    request.Headers.TryAddWithoutValidation("Idempotency-Key", idempotencyKey);
                    using var response = await Http.SendAsync(request, c);
                    return response.IsSuccessStatusCode ? await response.Content.ReadAsStringAsync(c) : null;
                }, 3, TimeSpan.FromSeconds(1), ct),
                "enricher-ai", ct);
        }
        catch (CircuitBreakerOpenException ex)
        {
            logger.LogWarning(ex, "EnricherAi circuit open — degrading POST {Path}", path);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "EnricherAi POST {Path} failed after retries", path);
            return null;
        }
    }

    private HttpRequestMessage NewRequest(HttpMethod method, string url)
    {
        var request = new HttpRequestMessage(method, url);
        var token = configuration.EnricherAiServiceToken;
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return request;
    }

    private static T? Parse<T>(string json, Func<JsonElement, T?> selector) where T : class
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("data", out var data)
                && data.ValueKind != JsonValueKind.Null && data.ValueKind != JsonValueKind.Array)
                root = data;
            return root.ValueKind == JsonValueKind.Object ? selector(root) : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static IReadOnlyList<T> ParseList<T>(string json, Func<JsonElement, T?> selector) where T : class
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                foreach (var prop in new[] { "data", "items", "result" })
                    if (root.TryGetProperty(prop, out var arr) && arr.ValueKind == JsonValueKind.Array)
                        root = arr;
            }
            if (root.ValueKind != JsonValueKind.Array) return [];
            var list = new List<T>();
            foreach (var el in root.EnumerateArray())
                if (selector(el) is { } item) list.Add(item);
            return list;
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static PaymentStatusDto? ParsePaymentStatus(string json) =>
        Parse(json, root => new PaymentStatusDto(
            JsonFlex.GetString(root, "externalPaymentRef", "ExternalPaymentRef", "reference", "Reference"),
            JsonFlex.GetString(root, "status", "Status"),
            JsonFlex.GetDecimal(root, "confirmedAmount", "ConfirmedAmount", "amount", "Amount")));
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
