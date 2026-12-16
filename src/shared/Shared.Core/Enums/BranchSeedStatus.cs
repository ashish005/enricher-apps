namespace Shared.Core;

public enum BranchSeedStatus
{
    None = 0,
    Pending = 1,
    Queued = 2,
    Seeded = 3,
    SeedFailed = 4,
    UnknownCountry = 5,
    Disabled = 6
}