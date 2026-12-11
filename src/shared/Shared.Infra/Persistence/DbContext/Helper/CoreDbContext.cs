using Microsoft.EntityFrameworkCore;
using DbCtx = Microsoft.EntityFrameworkCore.DbContext;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
namespace Shared.Infra.Persistence.DbContext.Helper;
public partial class CoreDbContext : DbCtx
{
    protected readonly ILogger _logger;
    protected const string decimalTypeVal = "decimal(18,4)";
    protected readonly ITenantContext _tenantContext;

    public CoreDbContext(DbContextOptions options, ITenantContext tenantContext, ILogger logger) : base(options)
    {
        _logger = logger;
        _tenantContext = tenantContext;
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        base.ConfigureConventions(builder);
    }

    protected virtual void OnModelCreatingExtension(ModelBuilder builder) { }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await base.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var data = ex.Entries.Single();
            var entity = data.GetDatabaseValues();
            if (entity == null)
            {
                Debug.WriteLine("The entity being updated is already deleted by another user...");
            }
            else
            {
                data.OriginalValues.SetValues(entity);
                Debug.WriteLine("The entity being updated has already been updated by another user...");
            }
            throw;
        }
        catch (InvalidCastException ex)
        {
            Debug.WriteLine(ex.Message);
            throw;
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
            throw;
        }
    }
}
