using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.App.Tenancy;
using Shared.Core;
using Shared.Infra;
using Shared.BAL.Services;
using Shared.Infra.Persistence.DbContext;

namespace Shared.App.Tenancy;

/// <summary>
/// Resolves tenant context from JWT claims after authentication.
/// Pipeline: skip (health/swagger/anonymous/already-initialized) → parse identity →
/// root user → tenant claims → validate OrgBranch exists in system → set tenant context.
/// Missing tenant claims → deny. Fail closed.
/// Must run after UseAuthentication() and before UseAuthorization().
/// Only place where tenant context is set from identity details (API path).
/// </summary>
public sealed class TenantResolutionMiddleware
{
    private static readonly HashSet<string> SkippedPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/health",
        "/healthz",
        "/swagger",
        "/favicon.ico",
        "/api/v1/seed/tenant"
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
            )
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

            var identity = parse.Identity;

            // Root/system users carry no tenant — grant system context.
            // if (identity.IsRootUser && !identity.HasTenant)
            // {
            //     tenantContextService.SetSystemContext();
            //     _logger.LogDebug("System context set for root user {UserId} [{TraceId}] {Path}", identity.UserId, traceId, path);
            //     await _next(context);
            //     return;
            // }

            if (!identity.HasTenant || identity.OrgId is null)
            {
                _logger.LogWarning("Tenant resolution failed [{TraceId}] {Path}: user {UserId} has no tenant claim", traceId, path, identity.UserId);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Account has no tenant.");
                return;
            }

            var orgId = identity.OrgId.Value;
            var externalBranchId = identity.OrgBranchId;

            if (externalBranchId is null || externalBranchId == Guid.Empty)
            {
                _logger.LogWarning("Tenant resolution failed [{TraceId}] {Path}: user {UserId} has no branch claim", traceId, path, identity.UserId);
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsync("Account has no branch.");
                return;
            }

            var db = context.RequestServices.GetRequiredService<IAppDbContext>();
            var ct = context.RequestAborted;
            var branch = await db.Set<OrgBranch>().AsNoTracking()
                .FirstOrDefaultAsync(b => b.OrgUnitIdRef == orgId && b.OrgBranchIdRef == externalBranchId.Value && !b.IsDeleted, ct);
            if (branch is null)
                throw SecurityErrors.InvalidBranch();

            tenantContext.SetApiTenantContext(orgId, externalBranchId.Value, identity.UserId, identity.ExternalSubject, identity.RoleIds, identity.Permissions);
            tenantContext.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
            _logger.LogDebug("Tenant context resolved [{TraceId}] {Path}: UserId={UserId}, OrgId={OrgId}, BranchId={OrgBranchId}", traceId, path, identity.UserId, identity.OrgId, identity.OrgBranchId);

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
