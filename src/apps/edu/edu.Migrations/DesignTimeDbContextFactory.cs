using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Edu.Infra.Persistence;
using Shared.Infra;

namespace Edu.Migrations;

public class EduDesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DesignOnly = "Host=localhost;Database=edu_design_time";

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
            b.MigrationsAssembly("edu.Migrations");
            b.MigrationsHistoryTable("__MigrationsHistory", "edu");
        });
        return new AppDbContext(optionsBuilder.Options, new TenantContext(), logger);
    }
}
