namespace Shared.Core;

public sealed record SeedReq
{
    public Guid OrgId { get; init; }
    public Guid OrgBranchId { get; init; }
    public bool ApplyDemoSeed { get; set; }
}