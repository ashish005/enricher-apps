using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Shared.BAL;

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
    string? CountryCode,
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