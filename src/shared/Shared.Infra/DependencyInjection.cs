using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.Infra;
using Shared.Infra.Messaging;
using Shared.Infra.Messaging.Providers;
using Shared.Infra.Messaging.Providers.Aws;
using Shared.Infra.Messaging.Providers.Kafka;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterSharedInfraServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<AppConfiguration>();

        // ---------- Messaging ----------
        services.RegisterSharedInfraMessagingServices(configuration);

        //Persistence
        services.RegistereInfraPersistenceServices(configuration);

        // Distributed lock service used by workers to serialize per-resource work
        // across replicas. Resolves IAppDbContext from the app's DI container.
        services.AddScoped<IDistributedLockService, DbDistributedLockService>();
        services.AddScoped<ITimeZoneService, TimeZoneService>();

        // ---------- Messaging ----------
        return services;
    }
}
