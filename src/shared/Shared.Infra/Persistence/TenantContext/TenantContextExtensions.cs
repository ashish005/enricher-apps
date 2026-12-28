using System;
using System.Threading;
using System.Threading.Tasks;
using Shared.Core;

namespace Shared.Infra;

/// <summary>
/// Extension methods for <see cref="ITenantContext"/> to centralize common
/// system-context setup patterns across workers, handlers, and controllers.
/// </summary>
public static class TenantContextExtensions
{
    /// <summary>
    /// Clears any existing tenant context and configures system context for the
    /// given branch, resolving country/timezone from the branch row.
    /// </summary>
    public static void SetSystemBranchContext(this ITenantContext tenant, Guid orgId, Guid orgBranchId, string? countryCode, string? timeZoneId)
    {
        tenant.Clear();
        tenant.SetSystemForTenantContext(orgId, orgBranchId);
        tenant.SetLocationContext(countryCode, timeZoneId);
    }

    /// <summary>
    /// Runs <paramref name="action"/> under system context, restoring the previous
    /// initialization state when done. Fail-closed: when the context was not
    /// initialized before the call, it is cleared in the <c>finally</c> block.
    /// </summary>
    public static async Task WithSystemContextAsync(this ITenantContext tenant, Func<CancellationToken, Task> action, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        var wasInitialized = tenant.IsInitialized;
        if (wasInitialized) tenant.Clear();
        tenant.SetSystemContext();
        try
        {
            await action(ct);
        }
        finally
        {
            if (!wasInitialized) tenant.Clear();
        }
    }

    /// <summary>
    /// Runs <paramref name="action"/> under system context, returning a result,
    /// restoring the previous initialization state when done.
    /// </summary>
    public static async Task<T> WithSystemContextAsync<T>(this ITenantContext tenant, Func<CancellationToken, Task<T>> action, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        var wasInitialized = tenant.IsInitialized;
        if (wasInitialized) tenant.Clear();
        tenant.SetSystemContext();
        try
        {
            return await action(ct);
        }
        finally
        {
            if (!wasInitialized) tenant.Clear();
        }
    }

    /// <summary>
    /// Clears any existing tenant context and configures system-for-tenant context
    /// for the given org+branch (as <see cref="RoboUser.UserId"/>), runs
    /// <paramref name="action"/>, then restores the previous initialization state.
    /// </summary>
    public static async Task WithSystemForTenantContextAsync(this ITenantContext tenant, Guid orgId, Guid orgBranchId, Func<CancellationToken, Task> action, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        var wasInitialized = tenant.IsInitialized;
        tenant.Clear();
        tenant.SetSystemForTenantContext(orgId, orgBranchId);
        try
        {
            await action(ct);
        }
        finally
        {
            if (!wasInitialized) tenant.Clear();
        }
    }

    /// <summary>
    /// Clears any existing tenant context and configures system-for-tenant context
    /// for the given org+branch (as <see cref="RoboUser.UserId"/>), runs
    /// <paramref name="action"/> returning a result, then restores the previous
    /// initialization state.
    /// </summary>
    public static async Task<T> WithSystemForTenantContextAsync<T>(this ITenantContext tenant, Guid orgId, Guid orgBranchId, Func<CancellationToken, Task<T>> action, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        var wasInitialized = tenant.IsInitialized;
        tenant.Clear();
        tenant.SetSystemForTenantContext(orgId, orgBranchId);
        try
        {
            return await action(ct);
        }
        finally
        {
            if (!wasInitialized) tenant.Clear();
        }
    }

    /// <summary>
    /// Convenience alias for <see cref="WithSystemForTenantContextAsync"/> scoped to
    /// an org branch.
    /// </summary>
    public static async Task WithOrgBranchContextAsync(this ITenantContext tenant, Guid orgId, Guid orgBranchId, Func<CancellationToken, Task> action, CancellationToken ct = default)
    {
        await tenant.WithSystemForTenantContextAsync(orgId, orgBranchId, action, ct);
    }

    /// <summary>
    /// Convenience alias for <see cref="WithSystemForTenantContextAsync{T}"/> scoped
    /// to an org branch.
    /// </summary>
    public static async Task<T> WithOrgBranchContextAsync<T>(this ITenantContext tenant, Guid orgId, Guid orgBranchId, Func<CancellationToken, Task<T>> action, CancellationToken ct = default)
    {
        return await tenant.WithSystemForTenantContextAsync(orgId, orgBranchId, action, ct);
    }
}
