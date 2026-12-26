using System.Text.Json;
using Edu.CoreEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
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
}

public partial class LookupService : ILookupService
{
    private const string CachePrefix = "edu:lookup:";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly IDistributedCache _cache;
    private readonly ITenantContext _tenantContext;
    private readonly IConfiguration _configuration;
    private readonly ILogger<LookupService> _logger;
    private readonly TimeSpan _ttl;

    public LookupService(IAppDbContext db, IDistributedCache cache, ITenantContext tenantContext,
        IConfiguration configuration, ILogger<LookupService> logger)
    {
        Db = db;
        _cache = cache;
        _tenantContext = tenantContext;
        _configuration = configuration;
        _logger = logger;
        _ttl = TimeSpan.FromMinutes(Math.Max(1, configuration.GetValue("LookupCacheMinutes", 30)));
    }

    protected IAppDbContext Db { get; }

    private static string Key(string type, Guid? orgId) => $"{CachePrefix}{type}:{orgId ?? Guid.Empty:N}";

    protected async Task<List<object>> GetCachedAsync(string type, Func<CancellationToken, Task<List<object>>> factory, CancellationToken ct)
    {
        var orgId = _tenantContext.OrgId;
        var key = Key(type, orgId);

        var cached = await _cache.GetStringAsync(key, ct);
        if (cached is not null)
        {
            var cachedItems = JsonSerializer.Deserialize<List<object>>(cached, JsonOptions);
            if (cachedItems is not null)
            {
                _logger.LogDebug("Lookup cache hit: {Type} for org {OrgId}, {Count} items", type, orgId, cachedItems.Count);
                return cachedItems;
            }
        }

        var items = await factory(ct);
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(items, JsonOptions), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _ttl
        }, ct);
        _logger.LogDebug("Lookup cache miss: {Type} for org {OrgId}, cached {Count} items (TTL {Ttl})", type, orgId, items.Count, _ttl);
        return items;
    }

    protected async Task<Dictionary<string, object>> GetCachedDictionaryAsync(string type, Func<CancellationToken, Task<Dictionary<string, object>>> factory, CancellationToken ct)
    {
        var orgId = _tenantContext.OrgId;
        var key = Key(type, orgId);

        var cached = await _cache.GetStringAsync(key, ct);
        if (cached is not null)
        {
            var cachedDict = JsonSerializer.Deserialize<Dictionary<string, object>>(cached, JsonOptions);
            if (cachedDict is not null)
            {
                _logger.LogDebug("Lookup cache hit: {Type} for org {OrgId}", type, orgId);
                return cachedDict;
            }
        }

        var dict = await factory(ct);
        await _cache.SetStringAsync(key, JsonSerializer.Serialize(dict, JsonOptions), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = _ttl
        }, ct);
        _logger.LogDebug("Lookup cache miss: {Type} for org {OrgId}, cached", type, orgId);
        return dict;
    }

    public void ClearCache()
    {
        var orgId = _tenantContext.OrgId;
        foreach (var type in new[] { "fee", "fee-plan", "fee-master", "course-master", "class-master", "batch-session", "student", "org-batch" })
        {
            _cache.Remove(Key(type, orgId));
        }
        _logger.LogInformation("Lookup cache cleared for org {OrgId}", orgId);
    }
}
