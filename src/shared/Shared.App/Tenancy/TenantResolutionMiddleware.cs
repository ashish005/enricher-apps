using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.App.Tenancy;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

namespace Shared.App.Tenancy;

/// <summary>
/// Resolves tenant context from JWT claims after authentication.
/// Pipeline: skip (health/swagger/anonymous/already-initialized) → parse identity →
/// root user → tenant claims → validate OrgBranch exists in system → set tenant context.
/// Missing tenant claims → deny. Fail closed. No identity-service fallback,
/// no OrgUser/OrgMember lookup, no ITenantEntityMappingService here.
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

    public TenantResolutionMiddleware(
        RequestDelegate next,
        ILogger<TenantResolutionMiddleware> logger,
        IConfiguration configuration)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        var traceId = context.TraceIdentifier;

        if (SkippedPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase))
            || context.User?.Identity?.IsAuthenticated != true
            || tenantContext.IsInitialized)
        {
            await _next(context);
            return;
        }

        try
        {
            var parse = TenantIdentityParser.Parse(context, trustIdentityHeaders: false);
            if (parse.Identity is null)
            {
                _logger.LogWarning("Tenant resolution failed [{TraceId}] {Path}: {Reason}", traceId, path, parse.Error);
                context.Response.StatusCode = parse.ErrorStatusCode ?? StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync(parse.Error ?? "Invalid token.");
                return;
            }

            TenantIdentity identity = parse.Identity;
            // Root/system users carry no tenant — grant system context.
            // if (identity.IsRootUser && !identity.HasTenant)
            // {
            //     tenantContext.SetSystemContext();
            //     _logger.LogDebug("System context set for root user {UserId} [{TraceId}] {Path}", identity.UserId, traceId, path);
            //     await _next(context);
            //     return;
            // }

            if (!identity.HasTenant)
            {
                _logger.LogWarning("Tenant resolution failed [{TraceId}] {Path}: user {UserId} has no tenant claim", traceId, path, identity.UserId);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Account has no tenant.");
                return;
            }

            var externalOrgId = identity.OrgId.Value;
            var externalBranchId = identity.OrgBranchId.Value;

            var db = context.RequestServices.GetService<IAppDbContext>();
            var ct = context.RequestAborted;

            if (db is null || db.Model.FindEntityType(typeof(OrgBranch)) is null)
            {
                throw SecurityErrors.InvalidBranch();
            }

            var branch = await db.Set<OrgBranch>().AsNoTracking()
                .FirstOrDefaultAsync(b => b.OrgUnitIdRef == externalOrgId && b.OrgBranchIdRef == externalBranchId && !b.IsDeleted, ct);

            if (branch is null)
            {
                _logger.LogWarning("OrgBranch not found in system [{TraceId}] {Path}: OrgId={externalOrgId}, BranchId={externalBranchId}", traceId, path, externalOrgId, externalBranchId);
                throw SecurityErrors.InvalidBranch();
            }

            tenantContext.SetUserContext(
                identity.UserId,
                identity.ExternalSubject,
                externalOrgId,
                externalBranchId,
                identity.RoleIds,
                identity.Permissions,
                identity.CountryCode,
                identity.TimeZoneId);

            _logger.LogDebug("Tenant context resolved [{TraceId}] {Path}: UserId={UserId}, OrgId={OrgId}, BranchId={BranchId}",
                traceId, path, identity.UserId, identity.OrgId, identity.OrgBranchId);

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
}
