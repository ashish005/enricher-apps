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

    public string Schema => DefaultSchema;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);

        ApplyTenantQueryFilters(builder);
    }
}
