using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using DBProvider;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Persistence.DbContext.Interceptors;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static IServiceCollection RegistereInfra_DbContext(this IServiceCollection services, IConfiguration configuration)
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

                var databaseTypeInstance = (IDatabaseType)Activator.CreateInstance(instance)!;
                services.AddSingleton<IDatabaseType>(databaseTypeInstance);
                databaseTypeInstance.EnableDatabase(services, settings);

                services.AddDbContext<AppDbContext>((serviceProvider, dbContextBuilder) =>
                {
                    var dbType = serviceProvider.GetRequiredService<DBProvider.IDatabaseType>();
                    var connectionOptions = serviceProvider.GetRequiredService<IOptions<DBProvider.ConnectionSettings>>().Value;
                    string connectionString = configuration.GetConnectionString("DefaultConnection")!;
                    if (string.IsNullOrWhiteSpace(connectionString))
                        throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

                    dbType.GetContextBuilder(dbContextBuilder, connectionOptions, connectionString, "enricher", "enricher")
                        .AddInterceptors(serviceProvider.GetRequiredService<AuditInterceptor>())
                        .ConfigureWarnings(w => w.Throw(RelationalEventId.MultipleCollectionIncludeWarning))
                        .EnableSensitiveDataLogging(true)
                        .EnableDetailedErrors();
                });

                // Tenant-aware model cache: each tenant gets its own cached EF model
                // because query filters bake tenant IDs into expression trees.
                services.AddSingleton<Microsoft.EntityFrameworkCore.Infrastructure.IModelCacheKeyFactory, Shared.Infra.Persistence.Caching.TenantModelCacheKeyFactory>();

                services.AddScoped<AuditInterceptor>();
                services.AddScoped<ITenantContext, TenantContext>();
                services.AddScoped<IAppDbContext, AppDbContext>();
                return services;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to configure database services: {ex.Message}", ex);
            }
        }
    }
}
