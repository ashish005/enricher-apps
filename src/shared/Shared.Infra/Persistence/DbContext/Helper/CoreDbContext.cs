using Microsoft.EntityFrameworkCore;
using DbCtx = Microsoft.EntityFrameworkCore.DbContext;
using Microsoft.Extensions.Logging;
using System.Data;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;
using Shared.Core;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Storage;

namespace Shared.Infra.Persistence.DbContext;

public class CoreDbContext : DbCtx
{
    protected readonly ILogger _logger;
    protected const string decimalTypeVal = "decimal(18,4)";
    protected readonly ITenantContext _tenantContext;

    // Internal tenant-mapping projection (ai-ext org/branch/user). Every app context
    // inherits these — each service keeps its own local copy; no cross-service DB access.
    // OrgUnit.Id / OrgBranch.Id / OrgUser.Id are the internal surrogates exposed through
    // ITenantContext; OrgIdRef / OrgBranchIdRef / ExternalUserRef hold the external refs.
    public DbSet<OrgUnit> OrgUnits => Set<OrgUnit>();
    public DbSet<OrgBranch> OrgBranches => Set<OrgBranch>();
    public DbSet<OrgUser> OrgUsers => Set<OrgUser>();
    public DbSet<OrgMember> OrgMembers => Set<OrgMember>();

    // Messaging — outbox (producer side), inbox (consumer dedup), routes (DB-driven dispatch)
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();
    public DbSet<MessageRoute> MessageRoutes => Set<MessageRoute>();

    // Distributed coordination — DB-lease mutual exclusion for worker replicas
    public DbSet<DistributedLock> DistributedLocks => Set<DistributedLock>();

    // Admin / audit
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<AutomationJob> AutomationJobs => Set<AutomationJob>();

    /// <summary>
    /// Exposes the tenant context for the model cache key factory.
    /// Not intended for direct use in application code.
    /// </summary>
    public ITenantContext TenantContextAccessor => _tenantContext;

    public CoreDbContext(DbContextOptions options, ITenantContext tenantContext, ILogger logger) : base(options)
    {
        _logger = logger;
        _tenantContext = tenantContext;
    }

    /// <summary>Schema owning this context's tables (e.g. "tms", "edu", "enricher").</summary>
    public virtual string Schema => "enricher";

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

    public Task<int> ExecuteSqlAsync(FormattableString sql, CancellationToken ct) => Database.ExecuteSqlInterpolatedAsync(sql, ct);
    public bool HasActiveTransaction => Database.CurrentTransaction is not null;
    public void ClearTracked() => ChangeTracker.Clear();
    public Task<List<T>> SqlQueryAsync<T>(FormattableString sql, CancellationToken ct) => Database.SqlQuery<T>(sql).ToListAsync(ct);
    public Task ExecuteSqlRawAsync(string query, CancellationToken ct) => Database.ExecuteSqlRawAsync(query, ct);

    /// <summary>
    /// Runs a raw SQL statement with inline identifiers (e.g. schema/table names) and
    /// parameterized values. <paramref name="sql"/> must use <c>@p0</c>…<c>@pN</c> markers
    /// that align positionally with <paramref name="parameters"/>. Executes on the
    /// context's connection, so it participates in any ambient transaction and stays
    /// atomic with the surrounding unit of work.
    /// </summary>
    public async Task<int> ExecuteSqlRawAsync(string sql, object[] parameters, CancellationToken ct)
    {
        var connection = Database.GetDbConnection();
        var ownsConnection = connection.State != ConnectionState.Open;
        if (ownsConnection)
            await connection.OpenAsync(ct);
        try
        {
            await using var command = connection.CreateCommand();
            command.CommandText = sql;
            for (var i = 0; i < parameters.Length; i++)
            {
                var parameter = command.CreateParameter();
                parameter.ParameterName = $"@p{i}";
                parameter.Value = parameters[i] ?? DBNull.Value;
                command.Parameters.Add(parameter);
            }
            return await command.ExecuteNonQueryAsync(ct);
        }
        finally
        {
            if (ownsConnection && connection.State == ConnectionState.Open)
                await connection.CloseAsync();
        }
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        base.ConfigureConventions(builder);
    }

    /// <summary>
    /// Shared model configuration applied by every app context. Configures the
    /// tenant-mapping entities (unique find-or-create keys); app contexts call this
    /// via base.OnModelCreatingExtension(builder) before their own configuration.
    /// </summary>
    protected virtual void OnModelCreatingExtension(ModelBuilder builder)
    {
        builder.Entity<OrgUnit>()
            .HasIndex(x => x.OrgIdRef).IsUnique();
        builder.Entity<OrgBranch>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchIdRef }).IsUnique()
            .HasFilter("\"IsDeleted\" = false");
        builder.Entity<OrgUser>()
            .HasIndex(x => x.ExternalUserRef).IsUnique();
        builder.Entity<OrgMember>()
            .HasIndex(x => new { x.OrgUserId, x.OrgUnitId }).IsUnique()
            .HasFilter("\"IsDeleted\" = false");

        // OutboxMessage configuration
        builder.Entity<OutboxMessage>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.Status, x.NextRetryAt, x.LockedUntil, x.Priority, x.CreatedAt })
                .HasDatabaseName("IX_OutboxMessages_ClaimPending");
            e.HasIndex(x => x.Destination)
                .HasDatabaseName("IX_OutboxMessages_Destination");
            e.HasIndex(x => x.IdempotencyKey)
                .IsUnique()
                .HasFilter("\"IdempotencyKey\" IS NOT NULL")
                .HasDatabaseName("UX_OutboxMessages_IdempotencyKey");
            e.Property(x => x.Payload).HasColumnType("jsonb");
            e.Property(x => x.Status)
                .HasDefaultValue(OutboxStatus.Pending)
                .HasSentinel(OutboxStatus.None);
        });

        // DomainEvent is an abstract base record for domain events, not an entity.
        builder.Ignore<DomainEvent>();

        // InboxMessage configuration — the dedup unique index is what makes TryClaimAsync atomic.
        builder.Entity<InboxMessage>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.MessageId, x.Consumer })
                .IsUnique()
                .HasDatabaseName("UX_InboxMessages_Dedup");
            e.HasIndex(x => new { x.Status, x.LockedUntil })
                .HasDatabaseName("IX_InboxMessages_Reclaim");
            e.Property(x => x.MessageType).HasMaxLength(400);
            e.Property(x => x.Consumer).HasMaxLength(200);
        });

        // MessageRoute configuration
        builder.Entity<MessageRoute>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.MessageType, x.Direction, x.Enabled })
                .HasDatabaseName("IX_MessageRoutes_Resolve");
        });

        // DistributedLock configuration — shared DB-lease mutual exclusion
        builder.Entity<DistributedLock>(e =>
        {
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Resource).IsUnique();
            e.HasIndex(x => x.LockedUntil);
        });

        builder.Entity<AutomationJob>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.WorkerName, x.Status });
        builder.Entity<AutomationJob>()
            .HasIndex(x => new { x.BusinessDate, x.Status });

        builder.Entity<AuditLog>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.EntityType, x.EntityId });
        builder.Entity<AuditLog>()
            .HasIndex(x => x.ChangedAt);
    }

    /// <summary>
    /// Applies global query filters to all entities inheriting from
    /// <see cref="OrgEntityAudit"/> or <see cref="OrgBranchEntityAudit"/>.
    /// System context bypasses all filters. Call this from OnModelCreating
    /// after base.OnModelCreatingExtension(builder).
    ///
    /// Important: tenant values are captured as local constants (not the scoped
    /// ITenantContext reference) so the expression tree is safe for EF model caching.
    /// The IModelCacheKeyFactory must include these values in the cache key.
    /// </summary>
    protected void ApplyTenantQueryFilters(ModelBuilder builder)
    {
        if (_tenantContext.IsSystemContext)
            return; // System context (workers/design-time) bypasses all filters.

        if (!_tenantContext.IsInitialized)
        {
            // Fail closed: no tenant context → tenant entities match nothing.
            // Design-time/migrations never execute queries, so DDL is unaffected.
            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                var clrType = entityType.ClrType;
                if (clrType is null || clrType.IsAbstract) continue;
                if (!typeof(OrgEntityAudit).IsAssignableFrom(clrType)) continue; // OrgBranch derives from Org

                var parameter = Expression.Parameter(clrType, "e");
                var lambda = Expression.Lambda(Expression.Constant(false), parameter);
                builder.Entity(clrType).HasQueryFilter(lambda);
            }
            return;
        }

        // Capture tenant values as constants — NOT the scoped ITenantContext reference.
        // This ensures the expression tree is immutable and safe for model caching.
        var orgId = _tenantContext.OrgId ?? Guid.Empty;
        var orgBranchId = _tenantContext.OrgBranchId ?? Guid.Empty;
        var isSystemContext = _tenantContext.IsSystemContext;

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;
            if (clrType is null || clrType.IsAbstract) continue;

            var isOrgBranch = typeof(OrgBranchEntityAudit).IsAssignableFrom(clrType);
            var isOrgEntity = typeof(OrgEntityAudit).IsAssignableFrom(clrType);

            if (!isOrgEntity && !isOrgBranch) continue;

            var parameter = Expression.Parameter(clrType, "e");

            // !isSystemContext (captured as constant bool)
            var notSystem = Expression.Not(Expression.Constant(isSystemContext));

            Expression filter;

            if (isOrgBranch)
            {
                // e.OrgUnitId == orgId
                var orgUnitIdProp = Expression.Property(parameter, nameof(OrgEntityAudit.OrgUnitId));
                var orgMatch = Expression.Equal(orgUnitIdProp, Expression.Constant(orgId));

                if (orgBranchId == Guid.Empty)
                {
                    // Org-level user: see all branches within the org
                    filter = orgMatch;
                }
                else
                {
                    // Branch-level user: see only their branch
                    var orgBranchIdProp = Expression.Property(parameter, nameof(OrgBranchEntityAudit.OrgBranchId));
                    var branchMatch = Expression.Equal(orgBranchIdProp, Expression.Constant(orgBranchId));
                    filter = Expression.AndAlso(orgMatch, branchMatch);
                }
            }
            else
            {
                // e.OrgUnitId == orgId
                var orgUnitIdProp = Expression.Property(parameter, nameof(OrgEntityAudit.OrgUnitId));
                filter = Expression.Equal(orgUnitIdProp, Expression.Constant(orgId));
            }

            var combined = Expression.AndAlso(notSystem, filter);
            var lambda = Expression.Lambda(combined, parameter);

            builder.Entity(clrType).HasQueryFilter(lambda);
        }
    }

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

    protected override void OnModelCreating(ModelBuilder builder)
    {
        OnModelCreatingExtension(builder);

        ApplyTenantQueryFilters(builder);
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

    private async Task<long> GetLockIdAsync(DbConnection connection, DbTransaction transaction, string lockName, CancellationToken ct)
    {
        var qualifiedTable = $"{QuoteIdentifier(Schema)}.{QuoteIdentifier("DatabaseAdvisoryLocks")}";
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

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default) => Database.BeginTransactionAsync(ct);
}
