using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Persistence.DbContext.Interceptors;
using Rms.Infra.Persistence;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static IServiceCollection RegisterRmsInfraDbContext(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

            services.AddDbContext<AppDbContext>((serviceProvider, builder) =>
            {
                builder.UseNpgsql(connectionString, b =>
                    {
                        b.MigrationsAssembly("rms.Migrations");
                        b.MigrationsHistoryTable("__MigrationsHistory", "rms");
                        b.EnableRetryOnFailure();
                    })
                    .AddInterceptors(
                        serviceProvider.GetRequiredService<AuditInterceptor>(),
                        serviceProvider.GetRequiredService<DomainEventOutboxInterceptor>(),
                        serviceProvider.GetRequiredService<SqlCommandLogger>()
                    )
                    .ConfigureWarnings(w => w.Throw(RelationalEventId.MultipleCollectionIncludeWarning))
                    //.EnableSensitiveDataLogging(true)
                    .EnableDetailedErrors();
            });

            // Aliases so shared services (tenant mapping, messaging stores) can resolve the app DbContext.
            services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());
            return services;
        }
    }
}
