using Microsoft.EntityFrameworkCore;
using Tms.Infra.Persistence;

namespace Tms.BAL.Seed;

/// <summary>
/// Natural-key seeding primitives, shared by every seeder (DRY). Seed workers run
/// under system-for-tenant context (EF tenant filters bypassed), so all seed queries
/// must be explicitly org-scoped by the caller.
/// </summary>
internal static class SeedHelper
{
    /// <summary>Returns the first match of <paramref name="scopedQuery"/> or inserts a new row.</summary>
    public static async Task<T> EnsureAsync<T>(
        AppDbContext db,
        IQueryable<T> scopedQuery,
        Func<T> create,
        CancellationToken ct = default) where T : class
    {
        var existing = await scopedQuery.FirstOrDefaultAsync(ct);
        if (existing is not null) return existing;
        var entity = create();
        db.Add(entity);
        // Save immediately so callers composing rows from returned entities use real
        // FK ids (plan heads, trip-sheet heads, availability overlays) instead of 0.
        await db.SaveChangesAsync(ct);
        return entity;
    }

    /// <summary>Org-scoped query root for tenant master entities.</summary>
    public static IQueryable<T> ForOrg<T>(AppDbContext db, Guid orgId) where T : Shared.Core.Domains.OrgEntityAudit
        => db.Set<T>().Where(x => x.OrgUnitId == orgId);
}
