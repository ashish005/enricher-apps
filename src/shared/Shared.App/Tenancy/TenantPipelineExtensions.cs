using Microsoft.AspNetCore.Builder;
using Shared.App.Tenancy;

namespace Microsoft.AspNetCore.Builder;

public static class TenantPipelineExtensions
{
    /// <summary>
    /// Adds tenant resolution middleware. Must be called after UseAuthentication()
    /// and before UseAuthorization() in the request pipeline.
    /// </summary>
    public static WebApplication UseTenantResolution(this WebApplication app)
    {
        app.UseMiddleware<TenantResolutionMiddleware>();
        return app;
    }
}
