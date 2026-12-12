using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra;
using Hms.Core.Domains;

namespace Hms.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger)
    : CoreDbContext(options, tenantContext, logger)
{
    private const string DefaultSchema = "hms";
    public DbSet<Hms.Core.Domains.Course> Courses => Set<Hms.Core.Domains.Course>();

    public string Schema => DefaultSchema;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);
        builder.Entity<Hms.Core.Domains.Course>(b => b.ToTable("Courses", DefaultSchema));
        ApplyTenantQueryFilters(builder);
    }
}
