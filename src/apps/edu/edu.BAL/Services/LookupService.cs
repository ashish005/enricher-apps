using Edu.CoreEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.BAL.Services;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

namespace Edu.BAL.Services;

public interface ILookupService
{
    Task<Dictionary<string, object>> GetStudentLookup(string version, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetFeeLookup(string version, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetOrgBatchLookup(int orgBatchId, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetFeePlanLookup(string version, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetCourseMasterLookup(string version, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetFeeMasterLookup(string version, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetClassMasterLookup(string version, CancellationToken ct = default);
    Task<Dictionary<string, object>> GetBatchSesssionLookup(string version, CancellationToken ct = default);
    void ClearCache();
}

public partial class LookupService : CachedLookupService, ILookupService
{
    public LookupService(IAppDbContext db, IDistributedCache cache, ITenantContextService tenantContextService,
        IConfiguration configuration, ILogger<LookupService> logger)
        : base(db, cache, tenantContextService, configuration, logger, "edu:lookup", 30)
    {
    }

    public void ClearCache()
    {
        base.ClearCache("fee", "fee-plan", "fee-master", "course-master", "class-master", "batch-session", "student", "org-batch");
    }
}
