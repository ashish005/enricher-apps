using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Shared.App.Tenancy;

/// <summary>Outcome of parsing the caller identity from the request.</summary>
public sealed record TenantIdentityParseResult(TenantIdentity? Identity, int? ErrorStatusCode, string? Error)
{
    public static TenantIdentityParseResult Ok(TenantIdentity identity) => new(identity, null, null);
    public static TenantIdentityParseResult Fail(int statusCode, string error) => new(null, statusCode, error);
}

/// <summary>
/// Normalized caller identity extracted from JWT claims. Gateway headers
/// (X-User-Id, X-Org-Id, ...) are consulted only for fields missing from claims
/// and only when <c>Tenancy:TrustIdentityHeaders</c> is enabled — claims always win.
/// </summary>
public sealed record TenantIdentity(
    Guid UserId,
    string ExternalSubject,
    Guid? OrgId,
    Guid? OrgBranchId,
    string? BranchName,
    int? CountryId,
    string? TimeZoneId,
    string? UserType,
    string? DisplayName,
    string? Email,
    string? Phone,
    IReadOnlySet<Guid> RoleIds,
    IReadOnlySet<string> Permissions,
    bool IsRootUser)
{
    /// <summary>True when a usable tenant (org) id is present.</summary>
    public bool HasTenant => OrgId is { } orgId && orgId != Guid.Empty;
}

/// <summary>
/// Parses JWT claims (sub, tenant_id/orgUnitId, branch_id, role, userType, profile
/// claims) into a <see cref="TenantIdentity"/>. Signature/issuer/lifetime are already
/// validated by the JWT bearer handler upstream — claims are trusted here.
/// </summary>
public static class TenantIdentityParser
{
    /// <summary>Headers honored only when Tenancy:TrustIdentityHeaders=true (gateway must strip them from external traffic).</summary>
    private const string HeaderUserId = "X-User-Id";
    private const string HeaderOrgId = "X-Org-Id";
    private const string HeaderBranchId = "X-Org-Branch-Id";
    private const string HeaderBranchName = "X-Branch-Name";
    private const string HeaderUserType = "X-User-Type";
    private const string HeaderUserName = "X-User-Name";
    private const string HeaderEmail = "X-User-Email";
    private const string HeaderPhone = "X-User-Phone";
    private const string HeaderCountryId = "X-Country-Id";
    private const string HeaderTimeZoneId = "X-Time-Zone-Id";

    public static TenantIdentityParseResult Parse(HttpContext context, bool trustIdentityHeaders)
    {
        var principal = context.User;

        var sub = Field(principal, context, trustIdentityHeaders, HeaderUserId, "sub", ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var userId))
            return TenantIdentityParseResult.Fail(StatusCodes.Status401Unauthorized, "Invalid token: missing user identity.");

        var orgIdRaw = Field(principal, context, trustIdentityHeaders, HeaderOrgId, "tenant_id", "orgUnitId");
        Guid? orgId = null;
        if (!string.IsNullOrWhiteSpace(orgIdRaw))
        {
            if (!Guid.TryParse(orgIdRaw, out var parsedOrgId))
                return TenantIdentityParseResult.Fail(StatusCodes.Status403Forbidden, "Invalid tenant identifier.");
            orgId = parsedOrgId;
        }

        // Lenient like the legacy behavior: an unparseable branch claim degrades to org-level.
        Guid? orgBranchId = null;
        var branchIdRaw = Field(principal, context, trustIdentityHeaders, HeaderBranchId, "branch_id");
        if (Guid.TryParse(branchIdRaw, out var parsedBranchId))
            orgBranchId = parsedBranchId;

        int? countryId = null;
        var countryIdRaw = Field(principal, context, trustIdentityHeaders, HeaderCountryId, "country_id", "countryId");
        if (int.TryParse(countryIdRaw, out var parsedCountryId))
            countryId = parsedCountryId;

        var roleNames = principal.FindAll("role")
            .Concat(principal.FindAll(ClaimTypes.Role))
            .Select(c => c.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var userType = Field(principal, context, trustIdentityHeaders, HeaderUserType, "userType", "user_type");
        var isRootUser = !string.IsNullOrWhiteSpace(userType)
            && string.Equals(userType.Replace("_", string.Empty), "rootuser", StringComparison.OrdinalIgnoreCase);

        return TenantIdentityParseResult.Ok(new TenantIdentity(
            userId,
            sub!,
            orgId,
            orgBranchId,
            Field(principal, context, trustIdentityHeaders, HeaderBranchName, "branch_name", "branchName"),
            countryId,
            Field(principal, context, trustIdentityHeaders, HeaderTimeZoneId, "timeZoneId", "tz"),
            userType,
            DisplayName(principal, context, trustIdentityHeaders),
            Field(principal, context, trustIdentityHeaders, HeaderEmail, "email", ClaimTypes.Email),
            Field(principal, context, trustIdentityHeaders, HeaderPhone, "phoneNumber", "phone_number", "phone", ClaimTypes.MobilePhone),
            new HashSet<Guid>(),
            roleNames,
            isRootUser));
    }

    /// <summary>Claim value wins; trusted header fills the gap when enabled.</summary>
    private static string? Field(ClaimsPrincipal principal, HttpContext context, bool trustHeaders, string headerName, params string[] claimTypes)
    {
        foreach (var claimType in claimTypes)
        {
            var value = principal.FindFirst(claimType)?.Value;
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }
        return trustHeaders ? context.Request.Headers[headerName].FirstOrDefault() : null;
    }

    /// <summary>FName/LName composite first, then name/userName fallbacks, then trusted header.</summary>
    private static string? DisplayName(ClaimsPrincipal principal, HttpContext context, bool trustHeaders)
    {
        var fName = principal.FindFirst("FName")?.Value;
        var lName = principal.FindFirst("LName")?.Value;
        if (!string.IsNullOrWhiteSpace(fName))
            return string.IsNullOrWhiteSpace(lName) ? fName.Trim() : $"{fName.Trim()} {lName.Trim()}";

        var name = principal.FindFirst("name")?.Value
            ?? principal.FindFirst(ClaimTypes.Name)?.Value
            ?? principal.FindFirst("userName")?.Value;
        if (!string.IsNullOrWhiteSpace(name))
            return name;

        return trustHeaders ? context.Request.Headers[HeaderUserName].FirstOrDefault() : null;
    }
}
