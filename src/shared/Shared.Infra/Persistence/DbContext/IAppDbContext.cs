using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Storage;
using Shared.Core.Entities;
using Shared.Infra.Persistence.DbContext.Helper;
namespace Shared.Infra.Persistence.DbContext;

public interface IAppDbContext
{
    string Schema { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);

    void Dispose();
    DbSet<TEntity> Set<TEntity>() where TEntity : class;
    EntityEntry<TEntity> Entry<TEntity>(TEntity entity) where TEntity : class;

    Task ExecuteSqlRawAsync(string query, CancellationToken ct);
    Task<int> ExecuteSqlAsync(FormattableString sql, CancellationToken ct);
    Task<List<T>> SqlQueryAsync<T>(FormattableString sql, CancellationToken ct);
    bool HasActiveTransaction { get; }
    void ClearTracked();
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);

    Task<long> NextOrgCodeAsync(CancellationToken ct);
    Task<long> VoucherNoSequencesAsync(int voucherTypeId, int financialYear, long startingSequence, CancellationToken ct);

    Task ExecuteStrategyAsync(Func<CancellationToken, Task> action, CancellationToken ct);
    Task<T> ExecuteStrategyAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken = default);

    Task ExecuteTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct = default);

    Task<T> ExecuteStrategyWithLockAsync<T>(string lockName, Func<CancellationToken, Task<T>> action, CancellationToken ct = default);

    Task AcquireTransactionLockAsync(string lockName, CancellationToken ct);

    Task RunInSavepointAsync(string name, Func<CancellationToken, Task> action, CancellationToken ct);
}

public partial class AppDbContext : CoreDbContext, IAppDbContext
{
    private const string DefaultSchema = "enricher";

    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger) : base(options, tenantContext, logger) { }

    public string Schema => DefaultSchema;
    public DbSet<OrgUnit> OrgUnits => Set<OrgUnit>();
    public DbSet<OrgBranch> OrgBranches => Set<OrgBranch>();
    public DbSet<OrgUser> OrgUsers => Set<OrgUser>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);

        builder.HasSequence<long>("org_code_seq", DefaultSchema).StartsAt(1).IncrementsBy(1).IsCyclic(false);
        ApplyTenantQueryFilters(builder);
    }

    public async Task ExecuteStrategyAsync(Func<CancellationToken, Task> action, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(action);
        var strategy = Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await Database.BeginTransactionAsync(ct);
            try
            {
                await action(ct);
                await transaction.CommitAsync(ct);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        });
    }

    public async Task<T> ExecuteStrategyAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        var strategy = Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var result = await action(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                throw;
            }
        });
    }

    public async Task ExecuteTransactionAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        await using var transaction = await Database.BeginTransactionAsync(ct);
        try
        {
            await action(ct);
            await SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<T> ExecuteStrategyWithLockAsync<T>(string lockName, Func<CancellationToken, Task<T>> action, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lockName);
        ArgumentNullException.ThrowIfNull(action);
        var strategy = Database.CreateExecutionStrategy();
        var attempt = 0;
        return await strategy.ExecuteAsync(async () =>
        {
            if (attempt++ > 0) ChangeTracker.Clear();
            await using var transaction = await Database.BeginTransactionAsync(ct);
            try
            {
                await AcquireAdvisoryLockAsync(transaction, lockName, ct);
                var result = await action(ct);
                await SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
                return result;
            }
            catch
            {
                await transaction.RollbackAsync(CancellationToken.None);
                ChangeTracker.Clear();
                throw;
            }
        });
    }

    public Task AcquireTransactionLockAsync(string lockName, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lockName);
        var transaction = Database.CurrentTransaction
            ?? throw new InvalidOperationException($"Lock '{lockName}' needs an open transaction.");
        return AcquireAdvisoryLockAsync(transaction, lockName, ct);
    }

    public async Task RunInSavepointAsync(string name, Func<CancellationToken, Task> action, CancellationToken ct)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(action);
        var transaction = Database.CurrentTransaction
            ?? throw new InvalidOperationException($"Savepoint '{name}' needs an open transaction.");
        await transaction.CreateSavepointAsync(name, ct);
        try
        {
            await action(ct);
            await transaction.ReleaseSavepointAsync(name, ct);
        }
        catch
        {
            await transaction.RollbackToSavepointAsync(name, CancellationToken.None);
            ChangeTracker.Clear();
            throw;
        }
    }

    private async Task AcquireAdvisoryLockAsync(IDbContextTransaction transaction, string lockName, CancellationToken ct)
    {
        var connection = Database.GetDbConnection();
        var dbTransaction = transaction.GetDbTransaction();
        var lockKey = await GetLockIdAsync(connection, dbTransaction, lockName, ct);
        await using var lockCommand = connection.CreateCommand();
        lockCommand.Transaction = dbTransaction;
        lockCommand.CommandText = "SELECT pg_advisory_xact_lock(@lockKey);";
        var lockParameter = lockCommand.CreateParameter();
        lockParameter.ParameterName = "@lockKey";
        lockParameter.Value = lockKey;
        lockCommand.Parameters.Add(lockParameter);
        await lockCommand.ExecuteNonQueryAsync(ct);
    }

    public async Task<long> NextOrgCodeAsync(CancellationToken ct)
    {
        return await Database
            .SqlQuery<long>($"""
                SELECT nextval('enricher.org_code_seq') AS "Value"
                """)
            .SingleAsync(ct);
    }

    private async Task<long> GetLockIdAsync(DbConnection connection, DbTransaction transaction, string lockName, CancellationToken ct)
    {
        var qualifiedTable = $"{QuoteIdentifier(DefaultSchema)}.{QuoteIdentifier("DatabaseAdvisoryLocks")}";
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = $"""
            WITH inserted AS
            (
                INSERT INTO {qualifiedTable} ("Name")
                VALUES (@name)
                ON CONFLICT ("Name") DO NOTHING
                RETURNING "Id"
            )
            SELECT "Id" FROM inserted
            UNION ALL
            SELECT "Id" FROM {qualifiedTable} WHERE "Name" = @name
            LIMIT 1;
            """;
        AddParameter(command, "name", lockName);
        var result = await command.ExecuteScalarAsync(ct);
        if (result is null || result == DBNull.Value)
            result = await command.ExecuteScalarAsync(ct);
        if (result is null || result == DBNull.Value)
            throw new InvalidOperationException($"Unable to resolve advisory lock ID for '{lockName}'.");
        return Convert.ToInt64(result);
    }

    private string QuoteIdentifier(string identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);
        return $"\"{identifier.Replace("\"", "\"\"")}\"";
    }

    private static void AddParameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.Value = value;
        command.Parameters.Add(parameter);
    }

    public Task<int> ExecuteSqlAsync(FormattableString sql, CancellationToken ct) => Database.ExecuteSqlInterpolatedAsync(sql, ct);
    public bool HasActiveTransaction => Database.CurrentTransaction is not null;
    public void ClearTracked() => ChangeTracker.Clear();
    public Task<List<T>> SqlQueryAsync<T>(FormattableString sql, CancellationToken ct) => Database.SqlQuery<T>(sql).ToListAsync(ct);

    public async Task<long> VoucherNoSequencesAsync(int voucherTypeId, int financialYear, long startingSequence, CancellationToken ct)
    {
        var qualifiedTable = $"{QuoteIdentifier(DefaultSchema)}.{QuoteIdentifier("VoucherNumberSequences")}";
        var sql = $"""
            INSERT INTO {qualifiedTable} AS vns
            ("Id","OrgUnitId","OrgBranchId","VoucherTypeId","FinancialYear","NextSequence","IsActive","IsDeleted","IsLocked","CreatedDate","CreatedBy")
            VALUES (gen_random_uuid(),@orgUnitId,@orgBranchId,@voucherTypeId,@financialYear,@startingSequence + 1,true,false,false,now(),@createdBy)
            ON CONFLICT ("OrgUnitId","OrgBranchId","VoucherTypeId","FinancialYear")
            DO UPDATE SET "NextSequence" = vns."NextSequence" + 1
            RETURNING "NextSequence" - 1;
            """;
        var connection = Database.GetDbConnection();
        if (connection.State != System.Data.ConnectionState.Open) await connection.OpenAsync(ct);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        var transaction = Database.CurrentTransaction;
        if (transaction is not null) command.Transaction = transaction.GetDbTransaction();
        AddParameter(command, "orgUnitId", _tenantContext.OrgId!);
        AddParameter(command, "orgBranchId", _tenantContext.OrgBranchId!);
        AddParameter(command, "voucherTypeId", voucherTypeId);
        AddParameter(command, "financialYear", financialYear);
        AddParameter(command, "startingSequence", startingSequence);
        AddParameter(command, "createdBy", _tenantContext.UserId);
        var result = await command.ExecuteScalarAsync(ct);
        if (result is null || result == DBNull.Value) throw new InvalidOperationException("Voucher sequence allocation returned no value.");
        return Convert.ToInt64(result);
    }

    public Task ExecuteSqlRawAsync(string query, CancellationToken ct) => Database.ExecuteSqlRawAsync(query, ct);
    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default) => Database.BeginTransactionAsync(ct);
}
