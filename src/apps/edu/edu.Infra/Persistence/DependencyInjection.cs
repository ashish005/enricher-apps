using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra;
using Shared.Infra.Persistence.Caching;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Persistence.DbContext.Interceptors;
using Edu.Infra.Persistence;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>
    /// Registers the real edu <see cref="AppDbContext"/> (schema "edu", migrations in
    /// edu.Migrations). Tenant-aware model cache: each tenant gets its own cached EF
    /// model because query filters bake tenant IDs into expression trees.
    /// </summary>
    public static IServiceCollection RegisterEduInfraDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

        services.AddDbContext<AppDbContext>((serviceProvider, builder) =>
        {
            builder.UseNpgsql(connectionString, b =>
                {
                    b.MigrationsAssembly("edu.Migrations");
                    b.MigrationsHistoryTable("__MigrationsHistory", "edu");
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
