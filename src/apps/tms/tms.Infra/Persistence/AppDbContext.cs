using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra;
using Tms.Core.Domains;

namespace Tms.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger)
    : CoreDbContext(options, tenantContext, logger)
{
    private const string DefaultSchema = "tms";
    public DbSet<Tms.Core.Domains.Course> Courses => Set<Tms.Core.Domains.Course>();

    public string Schema => DefaultSchema;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);
        builder.Entity<Tms.Core.Domains.Course>(b => b.ToTable("Courses", DefaultSchema));
    }
}
