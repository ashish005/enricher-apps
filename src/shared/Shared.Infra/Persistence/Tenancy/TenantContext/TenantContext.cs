using System.IO;
using System.Security;
using System.Security.Claims;
namespace Shared.Infra;

internal interface ITenantContext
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
    // IReadOnlySet<Guid> RoleIds { get; }
    // IReadOnlySet<string> Permissions { get; }

    bool HasPermission(string permission);
    void EnsureInitialized();
    void SetSystemForTenantContext(Guid orgId, Guid orgBranchId);

    void SetSystemContext();
    void SetLocationContext(string? countryCode, string? timeZoneId);


    void SetTenantContext(Guid orgId, Guid orgBranchId);
    void SetIdentityContext(Guid userId, string externalSubject, IReadOnlySet<Guid> roleIds, IReadOnlySet<string> permissions);

    void Clear();
}

internal sealed class TenantContext : ITenantContext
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

    // public IReadOnlySet<Guid> RoleIds => _roleIds;
    // public IReadOnlySet<string> Permissions => _permissions;

    public bool HasPermission(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        EnsureInitialized();
        return _permissions.Contains(permission);
    }

    public void SetIdentityContext(Guid userId, string externalSubject, IReadOnlySet<Guid> roleIds, IReadOnlySet<string> permissions)
    {
        if (userId == Guid.Empty)
        {
            throw SecurityErrors.UserNotFound();
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(externalSubject);
        ArgumentNullException.ThrowIfNull(roleIds);
        ArgumentNullException.ThrowIfNull(permissions);
        SetUserContext(userId, externalSubject, roleIds, permissions);
    }

    public void SetLocationContext(string? countryCode, string? timeZoneId)
    {
        CountryCode = countryCode;
        TimeZoneId = timeZoneId;
    }

    public void SetTenantContext(Guid orgId, Guid orgBranchId)//, Guid systemUserId
    {
        if (_initialized)
        {
            throw SecurityErrors.TenantContextReInitialized();
        }

        ValidateTenant(orgId, orgBranchId);

        IsAuthenticated = true;
        IsSystemContext = false;

        OrgId = orgId;
        OrgBranchId = orgBranchId;

        SetUserContext(null, null, new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        SetLocationContext(null, null);

        _initialized = true;
    }

    public void SetSystemForTenantContext(Guid orgId, Guid orgBranchId)//, Guid systemUserId
    {
        if (_initialized)
        {
            throw SecurityErrors.TenantContextReInitialized();
        }

        ValidateTenant(orgId, orgBranchId);

        IsAuthenticated = true;
        IsSystemContext = true;

        OrgId = orgId;
        OrgBranchId = orgBranchId;

        SetUserContext(RoboUser.UserId, null, new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        SetLocationContext(null, null);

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

        OrgId = null;
        OrgBranchId = null;

        SetUserContext(RoboUser.UserId, null, new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
        SetLocationContext(null, null);

        _initialized = true;
    }

    private void SetUserContext(Guid userId, string externalSubject, IReadOnlySet<Guid> roleIds, IReadOnlySet<string> permissions)
    {
        UserId = userId;
        ExternalSubject = externalSubject;

        _roleIds.Clear();
        _roleIds.UnionWith(roleIds);

        _permissions.Clear();
        _permissions.UnionWith(permissions);
    }

    public void Clear()
    {
        _initialized = false;

        IsAuthenticated = false;
        IsSystemContext = false;

        UserId = Guid.Empty;
        ExternalSubject = null;
        OrgId = null;
        OrgBranchId = null;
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

        if (IsSystemContext)
        {
            if (UserId != RoboUser.UserId)
            {
                throw SecurityErrors.TenantAccessDenied();
            }
            return;
        }

        ValidateTenant(OrgId, OrgBranchId);

        if (null == UserId || UserId == Guid.Empty)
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

        // OrgBranchId is required for tenant context.
        if (null == orgBranchId || orgBranchId == Guid.Empty)
        {
            throw SecurityErrors.InvalidBranch();
        }
    }
}