using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Persistence.Repository.Helper.EFCore.Search;
namespace Shared.Infra.Persistence.Repository.Helper;
public interface IBaseRepository<T, TKey> where T : class
{
    Task<T> AddAsync(T t, CancellationToken ct);
    Task<T> GetAsync(TKey id, CancellationToken ct);
    Task AddRangeAsync(IEnumerable<T> lst, CancellationToken ct);
    Task<int> SaveChangesAsync(CancellationToken ct);
    Task<int> CountAsync(Expression<Func<T, bool>> whereClause, CancellationToken token);
    Task<PagedGridResult<TEntity>> GetPagedGridAsync<TEntity>(IQueryable<TEntity> sequence, CommonSearchParams param, CancellationToken ct);
}

public abstract class BaseRepository<T, TKey> : IBaseRepository<T, TKey> where T : class
{
    protected readonly DbSet<T> dbSet;
    protected IAppDbContext _context;

    public BaseRepository(IAppDbContext context)
    {
        _context = context;
        dbSet = _context.Set<T>();
    }

    public virtual async Task<T> GetAsync(TKey id, CancellationToken ct) => await _context.Set<T>().FindAsync(id, ct)!;

    public virtual async Task AddRangeAsync(IEnumerable<T> lst, CancellationToken ct) => await _context.Set<T>().AddRangeAsync(lst, ct);

    public virtual async Task<int> SaveChangesAsync(CancellationToken ct) => await _context.SaveChangesAsync(ct);

    public virtual async Task<T> AddAsync(T t, CancellationToken ct)
    {
        await _context.Set<T>().AddAsync(t, ct);
        return t;
    }

    public virtual async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> match, CancellationToken ct) =>
        await _context.Set<T>().Where(match).FirstOrDefaultAsync(ct)!;

    public async Task<int> CountAsync(Expression<Func<T, bool>> whereClause, CancellationToken ct) =>
        await _context.Set<T>().Where(whereClause).AsNoTracking().CountAsync(ct);

    private bool disposed = false;
    protected virtual void Dispose(bool disposing)
    {
        if (!disposed)
        {
            if (disposing) _context.Dispose();
            disposed = true;
        }
    }
    public void Dispose() { Dispose(true); GC.SuppressFinalize(this); }

    protected virtual IQueryable<T> ManageSortCriterias(SearchQuery<T> searchQuery, IQueryable<T> sequence) => sequence;
    protected virtual IQueryable<T> ManageFilters(SearchQuery<T> searchQuery, IQueryable<T> sequence) => sequence;
    protected virtual IQueryable<T> ManageIncludeProperties(SearchQuery<T> searchQuery, IQueryable<T> sequence) => sequence;

    public async Task<PagedGridResult<TEntity>> GetPagedGridAsync<TEntity>(IQueryable<TEntity> sequence, CommonSearchParams param, CancellationToken ct)
    {
        var resultCount = await sequence.CountAsync();
        var result = (param.Take > 0) ? sequence.Skip(param.Skip).Take(param.Take) : sequence;
        bool hasNext = (param.Skip <= 0 && param.Take <= 0) ? false : (param.Skip + param.Take < resultCount);
        return new PagedGridResult<TEntity>
        {
            IsSuccess = true,
            Entities = await result.ToListAsync<TEntity>(ct),
            HasNext = hasNext,
            HasPrevious = (param.Skip > 0),
            Count = resultCount
        };
    }
}
