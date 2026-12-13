using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tms.BAL.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterTmsBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITenantSeedService, TenantSeedService>();
        services.AddScoped<IBranchSyncService, BranchSyncService>();
        services.AddTmsEntityServices();
        return services;
    }
}
