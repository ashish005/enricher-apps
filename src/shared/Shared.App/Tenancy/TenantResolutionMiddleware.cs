using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.App.Identity;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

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

    /// <summary>Mapping slower than this on the request path is logged as a warning.</summary>
    private static readonly TimeSpan SlowMappingThreshold = TimeSpan.FromMilliseconds(500);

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
        var traceId = context.TraceIdentifier;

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
                _logger.LogWarning("Tenant resolution failed [{TraceId}] {Path}: {Reason}", traceId, path, parse.Error);
                context.Response.StatusCode = parse.ErrorStatusCode ?? StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync(parse.Error ?? "Invalid token.");
                return;
            }

            var identity = parse.Identity;
            _logger.LogDebug(
                "Tenant identity parsed [{TraceId}] {Path}: UserId={UserId} Subject={Subject} OrgId={OrgId} BranchId={BranchId} UserType={UserType} HasTenant={HasTenant} IsRoot={IsRoot}",
                traceId, path, identity.UserId, identity.ExternalSubject, identity.OrgId,
                identity.OrgBranchId, identity.UserType, identity.HasTenant, identity.IsRootUser);

            // Root/system users carry no tenant — grant system context.
            if (identity.IsRootUser && !identity.HasTenant)
            {
                tenantContext.SetSystemContext();
                _logger.LogDebug("System context set for root user {UserId} [{TraceId}] {Path}", identity.UserId, traceId, path);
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
                _logger.LogWarning("Tenant resolution failed [{TraceId}] {Path}: user {UserId} has no tenant claim and identity fallback returned no context", traceId, path, identity.UserId);
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Identity service unavailable or account has no tenant.");
                return;
            }

            var effectiveIds = await ApplyMappedContextAsync(context, tenantContext, resolved);

            _logger.LogDebug("Tenant context resolved [{TraceId}] {Path}: InternalUserId={UserId}, InternalOrgId={OrgId}, InternalBranchId={OrgBranchId}",
                traceId, path, effectiveIds.UserId, effectiveIds.OrgId, effectiveIds.OrgBranchId);

            await _next(context);
        }
        catch (AppSecurityException ex)
        {
            _logger.LogWarning(ex, "Tenant resolution denied [{TraceId}] {Path}: {ErrorCode}", context.TraceIdentifier, path, ex.ErrorCode);
            context.Response.StatusCode = ex.StatusCode;
            await context.Response.WriteAsync(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Tenant resolution failed unexpectedly [{TraceId}] {Path}", context.TraceIdentifier, path);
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
        {
            _logger.LogDebug("Identity service returned no tenant for subject {Subject} [{TraceId}] {Path}",
                identity.ExternalSubject, context.TraceIdentifier, context.Request.Path.Value);
            return null;
        }

        _logger.LogDebug("Tenant claims absent; identity service resolved OrgId={OrgId} BranchId={OrgBranchId} for user {UserId} [{TraceId}]",
            orgId, result.OrgBranchId, identity.UserId, context.TraceIdentifier);

        return identity with
        {
            OrgId = orgId,
            OrgBranchId = result.OrgBranchId ?? identity.OrgBranchId,
            CountryCode = result.CountryCode ?? identity.CountryCode,
            RoleIds = result.RoleIds,
            Permissions = result.Permissions,
        };
    }

    /// <summary>
    /// Maps external identity to this service's internal surrogate rows — OrgUnit.Id /
    /// OrgBranch.Id / OrgUser.Id (cached find-or-create) — and sets the user tenant
    /// context with the INTERNAL ids. Falls back to claim ids when the app DbContext
    /// or mapping service is unavailable, or when mapping fails for infrastructure
    /// reasons — tenant isolation still applies from claim ids. An explicit membership
    /// denial (AppSecurityException) is rethrown.
    /// </summary>
    private async Task<(Guid UserId, Guid OrgId, Guid? OrgBranchId)> ApplyMappedContextAsync(HttpContext context, ITenantContext tenantContext, TenantIdentity identity)
    {
        var traceId = context.TraceIdentifier;
        var path = context.Request.Path.Value ?? string.Empty;
        var orgId = identity.OrgId!.Value;
        var externalBranchId = identity.OrgBranchId is { } claimBranchId && claimBranchId != Guid.Empty ? claimBranchId : (Guid?)null;
        var effectiveBranchId = externalBranchId ?? Guid.Empty;

        // Internal surrogates resolved by the mapping service; claim ids are the fallback.
        var internalOrgId = orgId;
        var userId = identity.UserId;
        var branchId = effectiveBranchId;
        var countryCode = identity.CountryCode;
        var timeZoneId = identity.TimeZoneId;

        var db = context.RequestServices.GetService<IAppDbContext>();
        var mapping = context.RequestServices.GetService<ITenantEntityMappingService>();
        if (db is null || mapping is null)
        {
            // App opted out of mapping (no DbContext alias or service) — claim ids still scope queries.
            _logger.LogDebug("Tenant mapping unavailable [{TraceId}] {Path}: DbContext={HasDb} MappingService={HasMapping}; using claim ids",
                traceId, path, db is not null, mapping is not null);
        }
        else
        {
            var sw = Stopwatch.StartNew();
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
                    identity.CountryCode,
                    identity.TimeZoneId),
                    context.RequestAborted);

                internalOrgId = result.InternalOrgId;
                userId = result.InternalUserId;
                branchId = result.InternalBranchId ?? effectiveBranchId;
                countryCode = result.CountryCode ?? identity.CountryCode;
                timeZoneId = result.TimeZoneId ?? identity.TimeZoneId;

                var elapsed = sw.Elapsed;
                if (elapsed > SlowMappingThreshold)
                {
                    _logger.LogWarning("Slow tenant mapping [{TraceId}] {Path}: {ElapsedMs}ms for org {OrgId} user {UserId}",
                        traceId, path, elapsed.TotalMilliseconds, orgId, identity.UserId);
                }
                else
                {
                    _logger.LogDebug(
                        "Tenant mapped [{TraceId}] {Path}: Org {ExtOrg}→{IntOrg}, Branch {ExtBranch}→{IntBranch}, User {ExtUser}→{IntUser} in {ElapsedMs}ms",
                        traceId, path, orgId, internalOrgId, externalBranchId, result.InternalBranchId,
                        identity.UserId, userId, elapsed.TotalMilliseconds);
                }
            }
            catch (AppSecurityException)
            {
                throw; // membership denial must not degrade to claim-id access
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Tenant entity mapping failed [{TraceId}] {Path} for org {OrgId}; falling back to claim ids", traceId, path, orgId);
            }
            finally
            {
                db.ClearTracked();
                tenantContext.Clear();
            }
        }

        tenantContext.SetUserContext(userId, identity.ExternalSubject, internalOrgId, branchId,
            identity.RoleIds, identity.Permissions, countryCode, timeZoneId);

        return (userId, internalOrgId, branchId == Guid.Empty ? null : branchId);
    }
}
