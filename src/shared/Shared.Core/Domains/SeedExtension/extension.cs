using System.ComponentModel.DataAnnotations;
namespace Shared.Core;

public abstract class SeedExtension : BaseEntityAudit
{
    public bool SeedApplied { get; set; }
    public DateTimeOffset? SeedAppliedAt { get; set; }

    [StringLength(30)] public string? SeedStatus { get; set; }

    public SeedStatus SeedStatusEnum { get; set; } = SeedStatus.None;
    public DateTimeOffset? SeedRequestedAt { get; set; }
    public DateTimeOffset? SeedNextAttemptAt { get; set; }

    public void MarkSeedQueued(DateTimeOffset now)
    {
        SeedStatusEnum = SeedStatus.Queued;
        SeedStatus = "Queued";
        SeedNextAttemptAt = now.AddMinutes(2);
    }

    public void MarkSeedPending(DateTimeOffset now)
    {
        SeedStatusEnum = SeedStatus.Pending;
        SeedStatus = "Pending";
        SeedRequestedAt = now;
        SeedNextAttemptAt = null;
    }

    public void MarkSeeded(DateTimeOffset now)
    {
        SeedApplied = true;
        SeedAppliedAt = now;
        SeedStatusEnum = SeedStatus.Seeded;
        SeedStatus = "Seeded";
        SeedNextAttemptAt = null;
    }

    public void MarkSeedFailed(DateTimeOffset now, TimeSpan retryDelay)
    {
        SeedStatusEnum = SeedStatus.SeedFailed;
        SeedStatus = "SeedFailed";
        SeedNextAttemptAt = now.Add(retryDelay);
    }

    public void MarkDisabled()
    {
        SeedStatusEnum = SeedStatus.Disabled;
        SeedStatus = "Disabled";
        SeedNextAttemptAt = null;
    }
}

public enum SeedStatus
{
    None = 0,
    Pending = 1,
    Queued = 2,
    Seeded = 3,
    SeedFailed = 4,
    Disabled = 6
}