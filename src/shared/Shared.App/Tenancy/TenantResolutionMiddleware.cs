using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.App.Identity;
using Shared.Infra;

namespace Shared.App.Tenancy;

/// <summary>
/// Resolves tenant context from JWT claims (and optionally trusted gateway headers)
/// after authentication. Pipeline:
///   skip (health/swagger/anonymous/already-initialized) → parse identity →
///   root user → system context | tenant claims → map to internal OrgUser/OrgMember/
///   OrgBranch rows (cached find-or-create; OrgMember is the orgId verification) |
///   missing tenant claims → identity-service fallback → deny.
/// Mapping infra failures fall back to claim ids (tenant filters still apply);
/// explicit membership denial propagates as 403.
/// Must run after UseAuthentication() and before UseAuthorization().
/// </summary>
public sealed class TenantResolutionMiddleware
{
    private static readonly HashSet<string> SkippedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/healthz",
        "/swagger",
        "/favicon.ico"
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<TenantResolutionMiddleware> _logger;
    private readonly bool _trustIdentityHeaders;

    public TenantResolutionMiddleware(
        RequestDelegate next,
        ILogger<TenantResolutionMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
        _trustIdentityHeaders = configuration.GetValue("Tenancy:TrustIdentityHeaders", false);
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // Skip health checks, swagger, anonymous requests, and pre-initialized contexts (workers/tests).
        if (SkippedPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase))
            || context.User?.Identity?.IsAuthenticated != true
            || tenantContext.IsInitialized)
        {
            await _next(context);
            return;
        }

        try
        {
            var parse = TenantIdentityParser.Parse(context, _trustIdentityHeaders);
            if (parse.Identity is null)
            {
                _logger.LogWarning("Tenant resolution failed: {Reason} for {Path}", parse.Error, path);
                context.Response.StatusCode = parse.ErrorStatusCode ?? StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync(parse.Error ?? "Invalid token.");
                return;
            }

            var identity = parse.Identity;

            // Root/system users carry no tenant — grant system context.
            if (identity.IsRootUser && !identity.HasTenant)
            {
                tenantContext.SetSystemContext();
                _logger.LogDebug("System context set for root user {UserId}", identity.UserId);
                await _next(context);
                return;
            }

            // Claims-first; when tenant claims are absent, resolve via the identity
            // service (enricher-ai-extension, cached) — fail closed when neither yields a tenant.
            var resolved = identity.HasTenant
                ? identity
                : await ResolveViaIdentityServiceAsync(context, identity);

            if (resolved is null)
            {
                _logger.LogWarning("Tenant resolution failed: user {UserId} has no tenant claim and identity fallback returned no context", identity.UserId);
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Identity service unavailable or account has no tenant.");
                return;
            }

            await ApplyMappedContextAsync(context, tenantContext, resolved);

            _logger.LogDebug("Tenant context resolved: UserId={UserId}, OrgId={OrgId}, OrgBranchId={OrgBranchId}",
                resolved.UserId, resolved.OrgId, resolved.OrgBranchId);

            await _next(context);
        }
        catch (AppSecurityException ex)
        {
            _logger.LogWarning(ex, "Tenant resolution denied for {Path}: {ErrorCode}", path, ex.ErrorCode);
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsync(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tenant resolution failed unexpectedly for {Path}", path);
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync("Internal server error.");
        }
    }

    /// <summary>
    /// Hybrid fallback: resolve tenant context from enricher-ai-extension by subject
    /// when the token carries no tenant claims. Role/permission claims come from the
    /// identity service (authoritative) rather than the sparse token.
    /// </summary>
    private async Task<TenantIdentity?> ResolveViaIdentityServiceAsync(HttpContext context, TenantIdentity identity)
    {
        var sessionService = context.RequestServices.GetService<IIdentitySessionService>();
        if (sessionService is null)
            return null;

        var result = await sessionService.ValidateSessionAsync(identity.ExternalSubject, context.RequestAborted);
        if (result?.OrgId is not { } orgId)
            return null;

        return identity with
        {
            OrgId = orgId,
            OrgBranchId = result.OrgBranchId ?? identity.OrgBranchId,
            CountryId = result.CountryId ?? identity.CountryId,
            RoleIds = result.RoleIds,
            Permissions = result.Permissions,
        };
    }

    /// <summary>
    /// Maps external identity to this service's internal OrgUser/OrgMember/OrgBranch
    /// rows (cached find-or-create) and sets the user tenant context. Falls back to
    /// claim ids when the app DbContext or mapping service is unavailable, or when
    /// mapping fails for infrastructure reasons — tenant isolation still applies from
    /// claim ids. An explicit membership denial (AppSecurityException) is rethrown.
    /// </summary>
    private async Task ApplyMappedContextAsync(HttpContext context, ITenantContext tenantContext, TenantIdentity identity)
    {
        var orgId = identity.OrgId!.Value;
        var externalBranchId = identity.OrgBranchId is { } claimBranchId && claimBranchId != Guid.Empty ? claimBranchId : (Guid?)null;
        var effectiveBranchId = externalBranchId ?? Guid.Empty;

        var userId = identity.UserId;
        var branchId = effectiveBranchId;
        var countryId = identity.CountryId;
        var timeZoneId = identity.TimeZoneId;

        var db = context.RequestServices.GetService<DbContext>();
        var mapping = context.RequestServices.GetService<ITenantEntityMappingService>();
        if (db is not null && mapping is not null)
        {
            try
            {
                tenantContext.SetSystemForTenantContext(orgId, effectiveBranchId, RoboUser.UserId);
                var result = await mapping.MapAsync(db, new TenantMappingInput(
                    orgId,
                    externalBranchId,
                    identity.UserId,
                    identity.BranchName,
                    identity.DisplayName,
                    identity.Email,
                    identity.Phone,
                    identity.CountryId,
                    identity.TimeZoneId),
                    context.RequestAborted);

                userId = result.InternalUserId;
                branchId = result.InternalBranchId ?? effectiveBranchId;
                countryId = result.CountryId ?? identity.CountryId;
                timeZoneId = result.TimeZoneId ?? identity.TimeZoneId;
            }
            catch (AppSecurityException)
            {
                throw; // membership denial must not degrade to claim-id access
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Tenant entity mapping failed for org {OrgId}; falling back to claim ids", orgId);
            }
            finally
            {
                db.ChangeTracker.Clear();
                tenantContext.Clear();
            }
        }

        tenantContext.SetUserContext(userId, identity.ExternalSubject, orgId, branchId,
            identity.RoleIds, identity.Permissions, countryId, timeZoneId);
    }
}
