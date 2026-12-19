namespace Shared.Infra;

/// <summary>
/// Extension methods for <see cref="ITenantContext"/> to centralize common
/// system-context setup patterns across workers and handlers.
/// </summary>
public static class TenantContextExtensions
{
    /// <summary>
    /// Clears any existing tenant context and configures system context for the
    /// given branch, resolving country/timezone from the branch row.
    /// </summary>
    public static void SetSystemBranchContext(
        this ITenantContext tenant,
        Guid orgId,
        Guid orgBranchId,
        int? countryId,
        string? timeZoneId)
    {
        tenant.Clear();
        tenant.SetSystemForTenantContext(orgId, orgBranchId, RoboUser.UserId);
        tenant.SetLocationContext(countryId, timeZoneId);
    }
}
