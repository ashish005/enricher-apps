using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Storage;

using Shared.Infra.Persistence.DbContext;
namespace Shared.Infra.Persistence.DbContext;

using Microsoft.EntityFrameworkCore.Metadata;

public interface IAppDbContext
{
    string Schema { get; }
    IModel Model { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);

    void Dispose();
    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;

    Task ExecuteSqlRawAsync(string query, CancellationToken ct);
    Task<int> ExecuteSqlRawAsync(string sql, object[] parameters, CancellationToken ct);
    Task<int> ExecuteSqlAsync(FormattableString sql, CancellationToken ct);
    Task<List<T>> SqlQueryAsync<T>(FormattableString sql, CancellationToken ct);
    bool HasActiveTransaction { get; }
    void ClearTracked();
    //Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
    Task ExecuteStrategyAsync(Func<CancellationToken, Task> action, CancellationToken ct);
    Task<T> ExecuteStrategyAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken = default);

    //Task ExecuteTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct = default);

    //Task<T> ExecuteStrategyWithLockAsync<T>(string lockName, Func<CancellationToken, Task<T>> action, CancellationToken ct = default);

    //Task AcquireTransactionLockAsync(string lockName, CancellationToken ct);

    //Task RunInSavepointAsync(string name, Func<CancellationToken, Task> action, CancellationToken ct);
}