using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra;

namespace Hms.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContextService tenantContextService, ILogger<AppDbContext> logger) : CoreDbContext(options, tenantContextService, logger), IAppDbContext
{
    private const string DefaultSchema = "hms";

    public override string Schema => DefaultSchema;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);


        base.OnModelCreating(builder);
    }
}
