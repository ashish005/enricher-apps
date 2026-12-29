using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using DBProvider;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Persistence.Caching;
using Shared.Infra.Persistence.DbContext.Interceptors;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static IServiceCollection RegistereInfraPersistenceServices(this IServiceCollection services, IConfiguration configuration)
        {
            try
            {
                IConfiguration dbConfig = configuration.GetSection(DefaultConstants.ConnectionStrings);
                var settings = dbConfig.Get<DBProvider.ConnectionSettings>();
                if (settings == null)
                    throw new InvalidOperationException($"Database configuration section '{DefaultConstants.ConnectionStrings}' is missing or invalid.");

                services.Configure<DBProvider.ConnectionSettings>(options => dbConfig.Bind(options));
                services.AddSingleton<IValidatable>(resolver => resolver.GetRequiredService<IOptions<DBProvider.ConnectionSettings>>().Value);

                var instanceType = settings.DatabaseType.ToString();
                var databaseInterfaceType = typeof(IDatabaseType);
                var instance = databaseInterfaceType.Assembly.GetTypes()
                    .FirstOrDefault(x => databaseInterfaceType.IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract
                        && string.Equals(instanceType, x.Name, StringComparison.OrdinalIgnoreCase));
                if (instance == null)
                    throw new InvalidOperationException($"No database type implementation found for '{instanceType}'.");

                // Tenant-aware model cache: each tenant gets its own cached EF model
                // because query filters bake tenant IDs into expression trees.
                services.AddSingleton<IModelCacheKeyFactory, TenantModelCacheKeyFactory>();

                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<ITenantContextService, TenantContextService>();
                // Domain-event → outbox interceptor (runs inside SaveChanges so events are
                // persisted atomically with the state change).
                services.AddScoped<AuditInterceptor>();
                services.AddScoped<DomainEventOutboxInterceptor>();
                services.AddScoped<SqlCommandLogger>();
                return services;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to configure database services: {ex.Message}", ex);
            }
        }
    }
}
