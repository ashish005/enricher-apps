using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra;
using Shared.Infra.Persistence.Caching;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Persistence.DbContext.Interceptors;
using TMS.Infra.Persistence;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    /// <summary>
    /// Registers the real tms <see cref="AppDbContext"/> (schema "tms", migrations in
    /// TMS.Migrations). Tenant-aware model cache: each tenant gets its own cached EF
    /// model because query filters bake tenant IDs into expression trees.
    /// </summary>
    public static IServiceCollection RegisterTmsInfraDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegistereInfra_DbContext(configuration);

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

        services.AddDbContext<AppDbContext>((serviceProvider, builder) =>
        {
            builder.UseNpgsql(connectionString, b =>
                {
                    b.MigrationsAssembly("tms.Migrations");
                    b.MigrationsHistoryTable("__MigrationsHistory", "tms");
                    b.EnableRetryOnFailure();
                })
                .AddInterceptors(
                    serviceProvider.GetRequiredService<AuditInterceptor>(),
                    serviceProvider.GetRequiredService<DomainEventOutboxInterceptor>(),
                    serviceProvider.GetRequiredService<SqlCommandLogger>())
                .ConfigureWarnings(w => w.Throw(RelationalEventId.MultipleCollectionIncludeWarning))
                //.EnableSensitiveDataLogging(true)
                .EnableDetailedErrors();
        });
        // Aliases so shared services (tenant mapping, messaging stores) can resolve the app DbContext.
        services.AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>());

        // Domain-event → outbox interceptor (runs inside SaveChanges so events are
        // persisted atomically with the state change).
        services.AddScoped<DomainEventOutboxInterceptor>();
        services.AddScoped<SqlCommandLogger>();

        return services;
    }
}