using Edu.BAL.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterEduBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IEduExternalSyncService, EduExternalSyncService>();

        services.RegisterEduSeedServices(configuration);
        services.RegisterEduInfraDbContext(configuration);
        return services;
    }
}
