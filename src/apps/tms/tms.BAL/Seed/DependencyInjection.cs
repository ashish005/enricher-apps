using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TMS.BAL.Seed.Options;
using TMS.BAL.Services;
using TMS.BAL.Services.Frontend;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterTmsSeedServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITenantSeedService, TenantSeedService>();

        // Catalog-based seeders (ai-extension pattern)
        services.AddScoped<ICatalogSeeder, CatalogSeeder>();
        services.AddScoped<ISeedMasterService, SeedMasterService>();
        return services;
    }
}