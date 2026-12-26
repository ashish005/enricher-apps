using Edu.BAL.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra.Providers;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterEduBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDistributedMemoryCache();
        services.AddScoped<ILookupService, LookupService>();

        services.AddScoped<IEduExternalSyncService, EduExternalSyncService>();
        services.AddScoped<IEduStudentPortalService, EduStudentPortalService>();

        services.RegisterEduInfraDbContext(configuration);
        services.RegisterEduSeedServices(configuration);
        return services;
    }
}
