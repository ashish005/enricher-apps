using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Shared.App.Tenancy;

namespace Shared.App.Authorization;

/// <summary>
/// Centralized API authorization. Applies permission check via ITenantSecurityContextBuilder.ForbiddenAccess.
/// Usage: [TenantAuthorize("TMS.riders.read")]
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class TenantAuthorizeAttribute(string permission) : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var tenantSecurityContex = context.HttpContext.RequestServices.GetRequiredService<ITenantSecurityContextBuilder>();

        if (tenantSecurityContex.ForbiddenAccess(permission))
        {
            context.Result = new ForbidResult();
        }
    }
}
