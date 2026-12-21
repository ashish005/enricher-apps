using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RMS.BAL.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterRmsBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Seeders
        services.RegisterRmsSeedServices(configuration);
        services.RegisterRmsInfraDbContext(configuration);
        return services;
    }
}
