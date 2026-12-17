using System.ComponentModel.DataAnnotations;

namespace Shared.Core;

/// <summary>
/// Distributed mutual-exclusion lock leased from the database. Multiple worker
/// replicas contend on the same <see cref="Resource"/>; only the holder whose
/// <see cref="LockedUntil"/> is in the future may proceed. Expired locks are
/// reclaimed by any replica (fencing by holder identity + expiry).
/// </summary>
public class DistributedLock
{
    public int Id { get; set; }

    /// <summary>Logical resource being locked, e.g. "payout:driver:42" or "rental:branch:7".</summary>
    [StringLength(200)]
    public string Resource { get; set; } = null!;

    /// <summary>Worker/instance id that currently holds the lock.</summary>
    [StringLength(200)]
    public string LockedBy { get; set; } = null!;

    /// <summary>UTC instant after which the lease expires and may be stolen.</summary>
    public DateTimeOffset LockedUntil { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}
