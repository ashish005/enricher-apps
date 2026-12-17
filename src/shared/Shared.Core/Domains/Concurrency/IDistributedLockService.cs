namespace Shared.Core;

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
