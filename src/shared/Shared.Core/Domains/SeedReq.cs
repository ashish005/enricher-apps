namespace Shared.Core;

public class SeedReq
{
    public Guid OrgId { get; set; }
    public Guid OrgBranchId { get; set; }
    public bool ApplyDemoSeed { get; set; }
}