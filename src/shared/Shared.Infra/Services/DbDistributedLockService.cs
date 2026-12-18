using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra.Services;

/// <summary>Database-leased distributed mutual exclusion for worker coordination.</summary>
public interface IDistributedLockService
{
    /// <summary>
    /// Attempts to acquire an exclusive lease on <paramref name="resource"/>.
    /// Returns true when the caller is the holder. Reclaims expired leases.
    /// </summary>
    Task<bool> TryAcquireAsync(string resource, string holder, TimeSpan ttl, CancellationToken ct = default);

    /// <summary>Releases the lock only if still held by <paramref name="holder"/>.</summary>
    Task ReleaseAsync(string resource, string holder, CancellationToken ct = default);
}

/// <summary>
/// PostgreSQL-backed distributed lock using a lease table with atomic claim +
/// expiry reclamation. Safe across worker replicas because UPDATE takes a
/// row-level lock and the PK on Resource serialises first-time inserts.
/// Works against any <see cref="IAppDbContext"/> implementation (schema-relative).
/// </summary>
public sealed class DbDistributedLockService(IAppDbContext db) : IDistributedLockService
{
    public async Task<bool> TryAcquireAsync(string resource, string holder, TimeSpan ttl, CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;
        var until = now.Add(ttl);
        var schema = db.Schema;

        // Claim an expired (or never-created) row. UPDATE takes a row lock so
        // only one replica can succeed when a row is expired.
        var claimed = await db.ExecuteSqlAsync(
            $$"""
            UPDATE {{schema}}."DistributedLocks"
            SET "LockedUntil" = {0}, "LockedBy" = {1}, "UpdatedAt" = {2}
            WHERE "Resource" = {3} AND ("LockedUntil" IS NULL OR "LockedUntil" < {4})
            """,
            ct);

        if (claimed > 0) return true;

        // No row to claim (row is fresh-held by another replica, or absent).
        // Attempt first-time insert; if another replica inserted first we lose
        // the unique constraint on Resource and treat it as not acquired.
        try
        {
            var inserted = await db.ExecuteSqlAsync(
                $$"""
                INSERT INTO {{schema}}."DistributedLocks" ("Resource", "LockedBy", "LockedUntil", "CreatedAt", "UpdatedAt")
                VALUES ({0}, {1}, {2}, {3}, {3})
                ON CONFLICT ("Resource") DO NOTHING
                """,
                ct);
            return inserted > 0;
        }
        catch (Npgsql.PostgresException ex) when (ex.SqlState == "23505") // unique_violation
        {
            return false;
        }
    }

    public Task ReleaseAsync(string resource, string holder, CancellationToken ct = default)
    {
        var schema = db.Schema;
        return db.ExecuteSqlAsync(
            $$"""
            DELETE FROM {{schema}}."DistributedLocks"
            WHERE "Resource" = {0} AND "LockedBy" = {1}
            """, ct);
    }
}
