using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Hms.Infra.Persistence;
using Shared.Infra;

namespace Hms.Migrations;

public class HmsDesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignOnly = "Host=localhost;Database=hms_design_time";

    public AppDbContext CreateDbContext(string[] args)
    {
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddConsole());
        var logger = services.BuildServiceProvider().GetRequiredService<ILogger<AppDbContext>>();

        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ?? DesignOnly;
        if (string.IsNullOrWhiteSpace(connectionString)) connectionString = DesignOnly;

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseNpgsql(connectionString, b =>
        {
            b.MigrationsAssembly("hms.Migrations");
            b.MigrationsHistoryTable("__MigrationsHistory", "hms");
        });
        return new AppDbContext(optionsBuilder.Options, new TenantContext(), logger);
    }
}
