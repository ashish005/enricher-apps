using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RMS.BAL.Seed.UnitOfWork.SeedTenant;
using RMS.BAL.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterRmsSeedServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ICatalogSeeder, CatalogSeeder>();
        services.AddScoped<global::ISeedTenantService, SeedTenantService>();
        return services;
    }
}