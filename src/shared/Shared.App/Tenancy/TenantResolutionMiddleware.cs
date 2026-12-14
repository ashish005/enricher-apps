using System.Security;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shared.App.Identity;
using Shared.Infra;

namespace Shared.App.Tenancy;

/// <summary>
/// Resolves tenant context from JWT claims after authentication.
/// Must run after UseAuthentication() and before UseAuthorization().
/// Skips anonymous endpoints (health, swagger) and system/root users.
/// </summary>
public sealed class TenantResolutionMiddleware(RequestDelegate next, ILogger<TenantResolutionMiddleware> logger)
{
    private static readonly HashSet<string> SkippedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/healthz",
        "/swagger",
        "/favicon.ico"
    };

    /// <summary>
    /// Maps JWT/header identity (org, branch, sub) to this microservice's internal
    /// OrgBranch/OrgUser rows (find-or-create) and sets tenant context with the mapped
    /// internal ids. Falls back to claim ids when the app DbContext is unavailable or
    /// mapping fails — tenant isolation (org/branch filters) still applies from claims.
    /// </summary>
    private async Task ApplyMappedContextAsync(
        HttpContext context, ITenantContext tenantContext,
        Guid externalUserId, string externalSubject, Guid orgId, Guid externalBranchId,
        IReadOnlySet<Guid> roleIds, IReadOnlySet<string> permissions, int? countryId, string? timeZoneId)
    {
        var userId = externalUserId;
        var branchId = externalBranchId;
        var resolvedCountryId = countryId;
        var resolvedTimeZoneId = timeZoneId;
        var db = context.RequestServices.GetService<DbContext>();
        var mapping = context.RequestServices.GetService<ITenantEntityMappingService>();
        if (db is not null && mapping is not null)
        {
            try
            {
                tenantContext.SetSystemForTenantContext(orgId, externalBranchId, RoboUser.UserId);
                var input = new TenantMappingInput(
                    orgId,
                    externalBranchId == Guid.Empty ? null : externalBranchId,
                    externalUserId,
                    Claim(context, "branch_name") ?? Claim(context, "branchName"),
                    DisplayName(context),
                    Claim(context, "email") ?? Claim(context, ClaimTypes.Email),
                    Claim(context, "phoneNumber") ?? Claim(context, "phone_number") ?? Claim(context, "phone") ?? Claim(context, ClaimTypes.MobilePhone),
                    countryId, timeZoneId);
                var result = await mapping.MapAsync(db, input, context.RequestAborted);
                userId = result.InternalUserId;
                branchId = result.InternalBranchId ?? externalBranchId;
                resolvedCountryId = result.CountryId ?? countryId;
                resolvedTimeZoneId = result.TimeZoneId ?? timeZoneId;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Tenant entity mapping failed for org {OrgId}; falling back to claim ids", orgId);
            }
            finally
            {
                db.ChangeTracker.Clear();
                tenantContext.Clear();
            }
        }
        tenantContext.SetUserContext(userId, externalSubject, orgId, branchId, roleIds, permissions, resolvedCountryId, resolvedTimeZoneId);
    }

    /// <summary>Display name from identity claims: FName/LName composite first, then name/userName fallbacks.</summary>
    private static string? DisplayName(HttpContext context)
    {
        var fName = Claim(context, "FName");
        var lName = Claim(context, "LName");
        if (!string.IsNullOrWhiteSpace(fName))
            return string.IsNullOrWhiteSpace(lName) ? fName.Trim() : $"{fName.Trim()} {lName.Trim()}";
        return Claim(context, "name") ?? Claim(context, ClaimTypes.Name) ?? Claim(context, "userName");
    }

    private static string? Claim(HttpContext context, string type) => context.User.FindFirst(type)?.Value;

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Skip health checks and swagger
        if (SkippedPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            await next(context);
            return;
        }

        // If no authenticated user, let authorization middleware handle rejection
        if (context.User?.Identity?.IsAuthenticated != true)
        {
            await next(context);
            return;
        }

        // Already initialized (e.g., system context set by worker or test)
        if (tenantContext.IsInitialized)
        {
            await next(context);
            return;
        }

        try
        {
            var principal = context.User;

            // Extract user ID from sub claim
            var subClaim = principal.FindFirst("sub")?.Value
                ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(subClaim, out var userId))
            {
                logger.LogWarning("Tenant resolution failed: invalid or missing sub claim for {Path}", path);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Invalid token: missing user identity.");
                return;
            }

            // Extract tenant claims (Identity issues both tenant_id and orgUnitId)
            var orgIdClaim = principal.FindFirst("tenant_id")?.Value
                ?? principal.FindFirst("orgUnitId")?.Value;
            var branchIdClaim = principal.FindFirst("branch_id")?.Value;
            var countryIdClaim = principal.FindFirst("country_id")?.Value
                ?? principal.FindFirst("countryId")?.Value;
            int? countryId = int.TryParse(countryIdClaim, out var parsedCountryId) ? parsedCountryId : null;
            var timeZoneId = principal.FindFirst("timeZoneId")?.Value
                ?? principal.FindFirst("tz")?.Value;

            // Root/system users have no tenant — grant system context
            if (string.IsNullOrWhiteSpace(orgIdClaim))
            {
                var userType = principal.FindFirst("userType")?.Value;
                if (string.Equals(userType, "root", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(userType, "ROOT_USER", StringComparison.OrdinalIgnoreCase))
                {
                    tenantContext.SetSystemContext();
                    logger.LogDebug("System context set for root user {UserId}", userId);
                    await next(context);
                    return;
                }

                // Hybrid fallback (Phase 1): resolve tenant context from the identity
                // service (enricher-ai-extension, cached) when tenant claims are absent.
                var sessionService = context.RequestServices.GetService<IIdentitySessionService>();
                var identity = sessionService is null
                    ? null
                    : await sessionService.ValidateSessionAsync(subClaim!, context.RequestAborted);

                if (identity?.OrgId is { } fallbackOrgId)
                {
                    await ApplyMappedContextAsync(
                        context, tenantContext,
                        userId, identity.ExternalSubject, fallbackOrgId,
                        identity.OrgBranchId ?? Guid.Empty,
                        identity.RoleIds, identity.Permissions,
                        identity.CountryId, null);
                    logger.LogDebug("Tenant context resolved via identity fallback: UserId={UserId}, OrgId={OrgId}", userId, fallbackOrgId);
                    await next(context);
                    return;
                }

                logger.LogWarning("Tenant resolution failed: authenticated user {UserId} has no tenant claim and identity fallback returned no context", userId);
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Identity service unavailable or account has no tenant.");
                return;
            }

            if (!Guid.TryParse(orgIdClaim, out var orgId))
            {
                logger.LogWarning("Tenant resolution failed: invalid orgId claim '{Claim}' for user {UserId}", orgIdClaim, userId);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Invalid tenant identifier.");
                return;
            }

            Guid? orgBranchId = null;
            if (!string.IsNullOrWhiteSpace(branchIdClaim) && Guid.TryParse(branchIdClaim, out var branchId))
            {
                orgBranchId = branchId;
            }

            // Extract role claims — Identity uses "role" claim type
            var roleNames = principal.FindAll("role")
                .Select(c => c.Value)
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            // For now, use role names as permissions (no local role lookup table yet).
            // When a role/permission mapping table is added, resolve roleIds and expand permissions here.
            var permissions = new HashSet<string>(roleNames, StringComparer.OrdinalIgnoreCase);
            var roleIds = new HashSet<Guid>(); // Placeholder until role lookup is implemented

            var externalSubject = principal.FindFirst("sub")?.Value
                ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? userId.ToString();

            // Guid.Empty means org-level access (no specific branch).
            // TenantContext.ValidateTenant allows Empty for OrgBranchId.
            var effectiveBranchId = orgBranchId ?? Guid.Empty;

            await ApplyMappedContextAsync(
                context, tenantContext,
                userId, externalSubject, orgId, effectiveBranchId,
                roleIds, permissions, countryId, timeZoneId);

            logger.LogDebug("Tenant context resolved: UserId={UserId}, OrgId={OrgId}, OrgBranchId={OrgBranchId}, Roles={Roles}",
                userId, orgId, orgBranchId, string.Join(",", roleNames));

            await next(context);
        }
        catch (SecurityException ex)
        {
            logger.LogWarning(ex, "Tenant resolution security error for {Path}", path);
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsync("Access denied.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Tenant resolution failed unexpectedly for {Path}", path);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("Internal server error.");
        }
    }
}
