using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra;
using Edu.Core.Domains;

namespace Edu.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger)
    : CoreDbContext(options, tenantContext, logger)
{
    private const string DefaultSchema = "edu";
    public DbSet<Course> Courses => Set<Course>();

    public string Schema => DefaultSchema;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);
        builder.Entity<Course>(b => b.ToTable("Courses", DefaultSchema));
        ApplyTenantQueryFilters(builder);
    }
}
