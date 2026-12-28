using System.IO;
using System.Security;
using System.Security.Claims;
namespace Shared.Infra;

public interface ITenantContext
{
    bool IsInitialized { get; }
    bool IsAuthenticated { get; }
    bool IsSystemContext { get; }
    Guid UserId { get; }
    string? ExternalSubject { get; }
    Guid? OrgId { get; }
    Guid? OrgBranchId { get; }
    string? CountryCode { get; }
    string? TimeZoneId { get; }

    IReadOnlySet<Guid> RoleIds { get; }
    IReadOnlySet<string> Permissions { get; }

    bool HasPermission(string permission);
    void EnsureInitialized();

    void SetSystemContext();
    void SetUserContext(Guid userId, string externalSubject, Guid orgId, Guid orgBranchId, IReadOnlySet<Guid> roleIds, IReadOnlySet<string> permissions, string? countryCode = null, string? timeZoneId = null);
    void SetSystemForTenantContext(Guid orgId, Guid orgBranchId);//, Guid systemUserId
    /// <summary>Sets country/zone resolved after init (worker branch-row resolution, identity fallback).</summary>
    void SetLocationContext(string? countryCode, string? timeZoneId);

    void Clear();
}

public sealed class TenantContext : ITenantContext
{
    private readonly HashSet<string> _permissions = new(StringComparer.OrdinalIgnoreCase);
    private HashSet<Guid> _roleIds = [];

    private bool _initialized;

    public bool IsInitialized => _initialized;

    public bool IsAuthenticated { get; private set; }
    public bool IsSystemContext { get; private set; }
    public Guid UserId { get; private set; }

    public string? ExternalSubject { get; private set; }

    public Guid? OrgId { get; private set; }
    public Guid? OrgBranchId { get; private set; }
    public string? CountryCode { get; private set; }
    public string? TimeZoneId { get; private set; }

    public IReadOnlySet<Guid> RoleIds => _roleIds;
    public IReadOnlySet<string> Permissions => _permissions;

    public bool HasPermission(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        EnsureInitialized();
        return _permissions.Contains(permission);
    }

    public void SetUserContext(Guid userId, string externalSubject, Guid orgId, Guid orgBranchId, IReadOnlySet<Guid> roleIds, IReadOnlySet<string> permissions, string? countryCode = null, string? timeZoneId = null)
    {
        if (_initialized)
        {
            throw SecurityErrors.TenantContextReInitialized();
        }

        ValidateTenant(orgId, orgBranchId);

        if (userId == Guid.Empty)
        {
            throw SecurityErrors.UserNotFound();
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(externalSubject);

        ArgumentNullException.ThrowIfNull(roleIds);
        ArgumentNullException.ThrowIfNull(permissions);

        IsAuthenticated = true;
        IsSystemContext = false;

        UserId = userId;
        ExternalSubject = externalSubject;
        OrgId = orgId;
        OrgBranchId = orgBranchId;
        CountryCode = countryCode;
        TimeZoneId = timeZoneId;

        _roleIds.Clear();
        _roleIds.UnionWith(roleIds);

        _permissions.Clear();
        _permissions.UnionWith(permissions);

        _initialized = true;
    }

    public void SetLocationContext(string? countryCode, string? timeZoneId)
    {
        CountryCode = countryCode;
        TimeZoneId = timeZoneId;
    }

    public void SetSystemForTenantContext(Guid orgId, Guid orgBranchId)//, Guid systemUserId
    {
        if (_initialized)
        {
            throw SecurityErrors.TenantContextReInitialized();
        }

        // if (systemUserId != RoboUser.UserId)
        // {
        //     throw SecurityErrors.TenantAccessDenied();
        // }

        ValidateTenant(orgId, orgBranchId);

        // if (systemUserId == Guid.Empty)
        // {
        //     throw SecurityErrors.TenantAccessDenied();
        // }

        IsAuthenticated = true;
        IsSystemContext = true;

        UserId = RoboUser.UserId;
        ExternalSubject = null;
        OrgId = orgId;
        OrgBranchId = orgBranchId;
        CountryCode = null;
        TimeZoneId = null;

        _roleIds.Clear();
        _permissions.Clear();

        _initialized = true;
    }

    public void SetSystemContext()
    {
        if (_initialized)
        {
            throw SecurityErrors.TenantContextReInitialized();
        }

        IsAuthenticated = true;
        IsSystemContext = true;

        UserId = RoboUser.UserId;
        ExternalSubject = null;
        OrgId = null;
        OrgBranchId = null;
        CountryCode = null;
        TimeZoneId = null;

        _roleIds.Clear();
        _permissions.Clear();

        _initialized = true;
    }

    public void Clear()
    {
        _initialized = false;

        IsAuthenticated = false;
        IsSystemContext = false;

        UserId = Guid.Empty;
        ExternalSubject = null;
        OrgId = Guid.Empty;
        OrgBranchId = Guid.Empty;
        CountryCode = null;
        TimeZoneId = null;

        _roleIds.Clear();
        _permissions.Clear();
    }

    public void EnsureInitialized()
    {
        if (!_initialized)
        {
            throw SecurityErrors.TenantContextNotInitialized();
        }

        ValidateTenant(OrgId, OrgBranchId);

        if (IsSystemContext)
        {
            if (UserId != RoboUser.UserId)
            {
                throw SecurityErrors.TenantAccessDenied();
            }
            return;
        }

        if (UserId == Guid.Empty)
        {
            throw SecurityErrors.TenantAccessDenied();
        }
    }

    private void ValidateTenant(Guid? orgId, Guid? orgBranchId)
    {
        // OrgId is always required.
        if (null == orgId || orgId == Guid.Empty)
        {
            throw SecurityErrors.InvalidTenant();
        }

        // OrgBranchId may be Guid.Empty for org-level users (no specific branch).
        // Null is also acceptable for system context transitions.
        // Branch-scoped entities will simply not match Guid.Empty in query filters.
    }
}
