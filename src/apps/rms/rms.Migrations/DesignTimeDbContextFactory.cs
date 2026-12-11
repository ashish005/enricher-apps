using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Rms.Infra.Persistence;
using Shared.Infra;

namespace Rms.Migrations;

public class RmsDesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignOnly = "Host=localhost;Database=rms_design_time";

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
            b.MigrationsAssembly("rms.Migrations");
            b.MigrationsHistoryTable("__MigrationsHistory", "rms");
        });
        return new AppDbContext(optionsBuilder.Options, new TenantContext(), logger);
    }
}
