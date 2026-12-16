using System.ComponentModel.DataAnnotations;
using Shared.Core.Enums;

namespace Shared.Core;

public class OrgBranch : BaseEntityAudit
{
    public Guid Id { get; set; }
    public Guid OrgUnitId { get; set; }
    public Guid OrgBranchIdRef { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    public int CountryId { get; set; }

    [StringLength(100)]
    public string? TimeZoneId { get; set; }
    public bool ApplyDemoSeed { get; set; }

    public bool SeedApplied { get; set; }
    public DateTimeOffset? SeedAppliedAt { get; set; }
    public BranchSeedStatus SeedStatusEnum { get; set; } = BranchSeedStatus.None;
    public string? SeedStatus { get; set; }
    public DateTimeOffset? SeedRequestedAt { get; set; }
    public DateTimeOffset? SeedNextAttemptAt { get; set; }

    public void MarkSeedQueued(DateTimeOffset now)
    {
        SeedStatusEnum = BranchSeedStatus.Queued;
        SeedStatus = "Queued";
        SeedNextAttemptAt = now.AddMinutes(2);
    }

    public void MarkSeedPending(DateTimeOffset now)
    {
        SeedStatusEnum = BranchSeedStatus.Pending;
        SeedStatus = "Pending";
        SeedRequestedAt = now;
        SeedNextAttemptAt = null;
    }

    public void MarkSeeded(DateTimeOffset now)
    {
        SeedApplied = true;
        SeedAppliedAt = now;
        SeedStatusEnum = BranchSeedStatus.Seeded;
        SeedStatus = "Seeded";
        SeedNextAttemptAt = null;
    }

    public void MarkSeedFailed(DateTimeOffset now, TimeSpan retryDelay)
    {
        SeedStatusEnum = BranchSeedStatus.SeedFailed;
        SeedStatus = "SeedFailed";
        SeedNextAttemptAt = now.Add(retryDelay);
    }

    public void MarkUnknownCountry()
    {
        SeedStatusEnum = BranchSeedStatus.UnknownCountry;
        SeedStatus = "UnknownCountry";
        SeedApplied = true;
        SeedNextAttemptAt = null;
    }

    public void MarkDisabled()
    {
        SeedStatusEnum = BranchSeedStatus.Disabled;
        SeedStatus = "Disabled";
        SeedNextAttemptAt = null;
    }
}