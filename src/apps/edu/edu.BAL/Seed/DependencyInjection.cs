using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using EDU.BAL.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterEduSeedServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Catalog-based seeders (ai-extension UnitOfWork pattern)
        //sservices.AddScoped<ICatalogSeeder, CatalogSeeder>();
        services.AddScoped<ISeedTenantService, SeedTenantService>();
        return services;
    }
}