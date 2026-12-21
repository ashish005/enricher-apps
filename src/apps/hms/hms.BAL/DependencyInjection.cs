using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HMS.BAL.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterHmsBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Seeders
        services.RegisterHmsSeedServices(configuration);
        services.RegisterHmsInfraDbContext(configuration);
        return services;
    }
}
