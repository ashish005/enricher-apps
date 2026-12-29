using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;

namespace TMS.BAL.Services;

public interface IEntityService<T> where T : OrgEntityAudit
{
    Task<List<T>> ListAsync(CancellationToken ct = default);
    Task<T?> GetAsync(object id, CancellationToken ct = default);
    Task<T> CreateAsync(T entity, CancellationToken ct = default);
    Task<T?> UpdateAsync(object id, T payload, CancellationToken ct = default);
    Task<bool> SoftDeleteAsync(object id, CancellationToken ct = default);
    IQueryable<T> Query();
}

public class EntityService<T>(IAppDbContext db) : IEntityService<T> where T : OrgEntityAudit
{
    protected IAppDbContext Db { get; } = db;

    /// <summary>Base scoped query: excludes soft-deleted rows. EF applies org/branch filters on top.</summary>
    protected virtual IQueryable<T> ScopedQuery() => Db.Set<T>().Where(e => !e.IsDeleted);

    public IQueryable<T> Query() => ScopedQuery();

    public virtual async Task<List<T>> ListAsync(CancellationToken ct = default)
        => await ScopedQuery().AsNoTracking().ToListAsync(ct);

    public virtual async Task<T?> GetAsync(object id, CancellationToken ct = default)
    {
        var entity = await Db.Set<T>().FindAsync([id], ct);
        if (entity is null || entity.IsDeleted) return null;
        return entity;
    }

    public virtual async Task<T> CreateAsync(T entity, CancellationToken ct = default)
    {
        Db.Set<T>().Add(entity);
        await Db.SaveChangesAsync(ct);
        return entity;
    }

    public virtual async Task<T?> UpdateAsync(object id, T payload, CancellationToken ct = default)
    {
        var tracked = await GetAsync(id, ct);
        if (tracked is null) return null;

        Db.Entry(tracked).CurrentValues.SetValues(payload);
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
}
