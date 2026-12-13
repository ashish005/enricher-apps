using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>Registers tms BAL services (seeders, domain services, workers' job services).</summary>
    public static IServiceCollection RegisterTmsBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        return services;
    }
}
