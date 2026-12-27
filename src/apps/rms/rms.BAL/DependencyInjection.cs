using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RMS.BAL.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers RMS BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterRmsBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Seeders
        services.RegisterRmsSeedServices(configuration);

        // Domain services
        services.AddScoped<ILookupService, LookupService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IModuleService, ModuleService>();
        services.AddScoped<IResourceService, ResourceService>();
        services.AddScoped<IProcessService, ProcessService>();
        services.AddScoped<IDashboardService, DashboardService>();

        // Infra
        services.RegisterRmsInfraDbContext(configuration);
        return services;
    }
}
