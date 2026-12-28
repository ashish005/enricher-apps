using System.ComponentModel.DataAnnotations;

namespace Shared.Core;

public class OrgBranch : BaseEntityAudit
{
    public Guid Id { get; set; }
    public Guid OrgUnitIdRef { get; set; }
    public Guid OrgBranchIdRef { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }
    [StringLength(20)]
    public string? CountryCode { get; set; }

    [StringLength(100)]
    public string? TimeZoneId { get; set; }
    public bool ApplyDemoSeed { get; set; }
    public bool SeedApplied { get; set; }
    public DateTimeOffset? SeedAppliedAt { get; set; }
    public SeedStatus SeedStatusEnum { get; set; } = SeedStatus.None;
    public string? Status { get; set; }
    public DateTimeOffset? SeedRequestedAt { get; set; }
    public DateTimeOffset? SeedNextAttemptAt { get; set; }

    public void MarkSeedQueued(DateTimeOffset now)
    {
        SeedStatusEnum = SeedStatus.Queued;
        Status = "Queued";
        SeedNextAttemptAt = now.AddMinutes(2);
    }

    public void MarkSeedPending(DateTimeOffset now)
    {
        SeedStatusEnum = SeedStatus.Pending;
        Status = "Pending";
        SeedRequestedAt = now;
        SeedNextAttemptAt = null;
    }

    public void MarkSeeded(DateTimeOffset now)
    {
        SeedApplied = true;
        SeedAppliedAt = now;
        SeedStatusEnum = SeedStatus.Seeded;
        Status = "Seeded";
        SeedNextAttemptAt = null;
    }

    public void MarkSeedFailed(DateTimeOffset now, TimeSpan retryDelay)
    {
        SeedStatusEnum = SeedStatus.SeedFailed;
        Status = "Seed Failed";
        SeedNextAttemptAt = now.Add(retryDelay);
    }

    public void MarkDisabled()
    {
        SeedStatusEnum = SeedStatus.Disabled;
        Status = "Disabled";
        SeedNextAttemptAt = null;
    }

    public SeedReq GetSeedReq() => new SeedReq { OrgId = OrgUnitIdRef, OrgBranchId = OrgBranchIdRef, ApplyDemoSeed = ApplyDemoSeed };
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