using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

namespace Shared.BAL.Services;

/// <summary>
/// Abstract base for per-org cached lookup services.
/// Provides IDistributedCache-backed caching with org-scoped keys and 30-min TTL,
/// following the edu lookup pattern. Subclasses implement specific lookup methods.
/// </summary>
public abstract class CachedLookupService
{
    protected const string DefaultCachePrefix = "lookup";
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    protected readonly IAppDbContext Db;
    protected readonly IDistributedCache Cache;
    protected readonly ITenantContextService TenantContext;
    protected readonly IConfiguration Configuration;
    protected readonly ILogger Logger;
    protected readonly TimeSpan Ttl;

    protected CachedLookupService(
        IAppDbContext db,
        IDistributedCache cache,
        ITenantContextService tenantContextService,
        IConfiguration configuration,
        ILogger logger,
        string cachePrefix = DefaultCachePrefix,
        int defaultTtlMinutes = 30)
    {
        Db = db;
        Cache = cache;
        TenantContext = tenantContextService;
        Configuration = configuration;
        Logger = logger;
        CachePrefix = cachePrefix;
        Ttl = TimeSpan.FromMinutes(Math.Max(1, configuration.GetValue("LookupCacheMinutes", defaultTtlMinutes)));
    }

    protected string CachePrefix { get; }

    /// <summary>Builds an org-scoped cache key: {prefix}:{type}:{orgId}.</summary>
    protected string Key(string type) => $"{CachePrefix}:{type}:{TenantContext.GetOrgId():N}";

    /// <summary>Builds an org+branch-scoped cache key: {prefix}:{type}:{orgId}:{branchId}.</summary>
    protected string BranchKey(string type) => $"{CachePrefix}:{type}:{TenantContext.GetOrgId():N}:{TenantContext.GetOrgBranchId():N}";

    /// <summary>Cached list retrieval with per-org key.</summary>
    protected async Task<List<T>> GetCachedListAsync<T>(string type, Func<CancellationToken, Task<List<T>>> factory, CancellationToken ct)
    {
        var key = Key(type);
        var cached = await Cache.GetStringAsync(key, ct);
        if (cached is not null)
        {
            var items = JsonSerializer.Deserialize<List<T>>(cached, JsonOptions);
            if (items is not null)
            {
                Logger.LogDebug("Lookup cache hit: {Type} for org {OrgId}, {Count} items", type, TenantContext.GetOrgId(), items.Count);
                return items;
            }
        }

        var result = await factory(ct);
        await Cache.SetStringAsync(key, JsonSerializer.Serialize(result, JsonOptions), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = Ttl
        }, ct);
        Logger.LogDebug("Lookup cache miss: {Type} for org {OrgId}, cached {Count} items (TTL {Ttl})", type, TenantContext.GetOrgId(), result.Count, Ttl);
        return result;
    }

    /// <summary>Cached list retrieval with org+branch-scoped key (for OrgBranchEntityAudit entities).</summary>
    protected async Task<List<T>> GetCachedBranchListAsync<T>(string type, Func<CancellationToken, Task<List<T>>> factory, CancellationToken ct)
    {
        var key = BranchKey(type);
        var cached = await Cache.GetStringAsync(key, ct);
        if (cached is not null)
        {
            var items = JsonSerializer.Deserialize<List<T>>(cached, JsonOptions);
            if (items is not null)
            {
                Logger.LogDebug("Lookup cache hit: {Type} for org {OrgId} branch {BranchId}, {Count} items", type, TenantContext.GetOrgId(), TenantContext.GetOrgBranchId(), items.Count);
                return items;
            }
        }

        var result = await factory(ct);
        await Cache.SetStringAsync(key, JsonSerializer.Serialize(result, JsonOptions), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = Ttl
        }, ct);
        Logger.LogDebug("Lookup cache miss: {Type} for org {OrgId} branch {BranchId}, cached {Count} items (TTL {Ttl})", type, TenantContext.GetOrgId(), TenantContext.GetOrgBranchId(), result.Count, Ttl);
        return result;
    }

    /// <summary>Cached dictionary retrieval with org+branch-scoped key (for OrgBranchEntityAudit entities).</summary>
    protected async Task<Dictionary<string, object>> GetCachedBranchDictionaryAsync(string type, Func<CancellationToken, Task<Dictionary<string, object>>> factory, CancellationToken ct)
    {
        var key = BranchKey(type);
        var cached = await Cache.GetStringAsync(key, ct);
        if (cached is not null)
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(cached, JsonOptions);
            if (dict is not null)
            {
                Logger.LogDebug("Lookup cache hit: {Type} for org {OrgId} branch {BranchId}", type, TenantContext.GetOrgId(), TenantContext.GetOrgBranchId());
                return dict;
            }
        }

        var result = await factory(ct);
        await Cache.SetStringAsync(key, JsonSerializer.Serialize(result, JsonOptions), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = Ttl
        }, ct);
        Logger.LogDebug("Lookup cache miss: {Type} for org {OrgId} branch {BranchId}, cached", type, TenantContext.GetOrgId(), TenantContext.GetOrgBranchId());
        return result;
    }
    protected async Task<Dictionary<string, object>> GetCachedDictionaryAsync(string type, Func<CancellationToken, Task<Dictionary<string, object>>> factory, CancellationToken ct)
    {
        var key = Key(type);
        var cached = await Cache.GetStringAsync(key, ct);
        if (cached is not null)
        {
            var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(cached, JsonOptions);
            if (dict is not null)
            {
                Logger.LogDebug("Lookup cache hit: {Type} for org {OrgId}", type, TenantContext.GetOrgId());
                return dict;
            }
        }

        var result = await factory(ct);
        await Cache.SetStringAsync(key, JsonSerializer.Serialize(result, JsonOptions), new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = Ttl
        }, ct);
        Logger.LogDebug("Lookup cache miss: {Type} for org {OrgId}, cached", type, TenantContext.GetOrgId());
        return result;
    }

    /// <summary>Clears all cached entries for the current org.</summary>
    public virtual void ClearCache(params string[] types)
    {
        foreach (var type in types)
        {
            Cache.Remove(Key(type));
        }
        Logger.LogInformation("Lookup cache cleared for org {OrgId}", TenantContext.GetOrgId());
    }
}
