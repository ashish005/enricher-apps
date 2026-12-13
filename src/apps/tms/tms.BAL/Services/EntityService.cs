using Microsoft.EntityFrameworkCore;
using Shared.Core.Domains;
using Shared.Infra;
using Tms.Infra.Persistence;

namespace Tms.BAL.Services;

/// <summary>
/// Tenant-scoped CRUD over an <see cref="OrgEntityAudit"/> entity. EF query filters
/// (shared CoreDbContext) already restrict org/branch; this service adds soft-delete
/// visibility, country filtering for Tier C masters, visibility re-checks for
/// primary-key lookups (Find bypasses query filters), and tenant stamping on create.
/// </summary>
public interface IEntityService<T> where T : OrgEntityAudit
{
    Task<List<T>> ListAsync(CancellationToken ct = default);
    Task<T?> GetAsync(object id, CancellationToken ct = default);
    Task<T> CreateAsync(T entity, CancellationToken ct = default);
    Task<T?> UpdateAsync(object id, T payload, CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(object id, CancellationToken ct = default);
    IQueryable<T> Query();
}

public class EntityService<T>(AppDbContext db, ITenantContext tenant) : IEntityService<T> where T : OrgEntityAudit
{
    protected AppDbContext Db { get; } = db;
    protected ITenantContext Tenant { get; } = tenant;

    /// <summary>Base scoped query: excludes soft-deleted rows. EF applies org/branch filters on top.</summary>
    protected virtual IQueryable<T> ScopedQuery() => Db.Set<T>().Where(e => !e.IsDeleted);

    public IQueryable<T> Query() => ScopedQuery();

    public virtual async Task<List<T>> ListAsync(CancellationToken ct = default)
        => await ScopedQuery().AsNoTracking().ToListAsync(ct);

    public virtual async Task<T?> GetAsync(object id, CancellationToken ct = default)
    {
        var entity = await Db.Set<T>().FindAsync([id], ct);
        if (entity is null || entity.IsDeleted) return null;
        return IsVisible(entity) ? entity : null;
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken ct = default)
    {
        StampTenant(entity);
        Db.Add(entity);
        await Db.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task<T?> UpdateAsync(object id, T payload, CancellationToken ct = default)
    {
        var tracked = await GetAsync(id, ct);
        if (tracked is null) return null;

        var orgUnitId = tracked.OrgUnitId;
        var orgBranchId = (tracked as OrgBranchEntityAudit)?.OrgBranchId;
        Db.Entry(tracked).CurrentValues.SetValues(payload);
        tracked.OrgUnitId = orgUnitId; // tenant ownership is never client-writable
        if (tracked is OrgBranchEntityAudit branch && orgBranchId is not null)
            branch.OrgBranchId = orgBranchId.Value;
        await Db.SaveChangesAsync(ct);
        return tracked;
    }

    public virtual async Task<bool> SoftDeleteAsync(object id, CancellationToken ct = default)
    {
        var tracked = await GetAsync(id, ct);
        if (tracked is null) return false;
        tracked.IsDeleted = true;
        tracked.IsActive = false;
        await Db.SaveChangesAsync(ct);
        return true;
    }

    /// <summary>Visibility re-check for PK lookups (FindAsync bypasses EF query filters).</summary>
    protected bool IsVisible(T entity)
    {
        if (!Tenant.IsInitialized || Tenant.IsSystemContext) return true;
        if (Tenant.OrgId is { } orgId && entity.OrgUnitId != orgId) return false;
        if (entity is OrgBranchEntityAudit branch
            && Tenant.OrgBranchId is { } branchId && branchId != Guid.Empty
            && branch.OrgBranchId != branchId) return false;
        return true;
    }

    protected void StampTenant(T entity)
    {
        if (Tenant.OrgId is { } orgId && orgId != Guid.Empty)
            entity.OrgUnitId = orgId;
        if (entity is OrgBranchEntityAudit branch
            && Tenant.OrgBranchId is { } branchId && branchId != Guid.Empty)
            branch.OrgBranchId = branchId;
        // Org-level context (branch empty): the service/controller must have set
        // OrgBranchId explicitly from the payload's branch — interceptor enforces non-empty.
    }
}

/// <summary>Country-filtered variant for Tier C masters (Phase 5): rows visible only in the caller's country.</summary>
public sealed class CountryEntityService<T>(AppDbContext db, ITenantContext tenant)
    : EntityService<T>(db, tenant) where T : OrgCountryEntityAudit
{
    protected override IQueryable<T> ScopedQuery() =>
        Tenant.CountryId is { } countryId
            ? Db.Set<T>().Where(e => !e.IsDeleted && e.CountryId == countryId)
            : Db.Set<T>().Where(e => !e.IsDeleted);

    public override async Task<T> CreateAsync(T entity, CancellationToken ct = default)
    {
        if (Tenant.CountryId is { } countryId) entity.CountryId = countryId;
        return await base.CreateAsync(entity, ct);
    }
}
