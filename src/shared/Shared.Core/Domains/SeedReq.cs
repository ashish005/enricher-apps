namespace Shared.Core;

public sealed record SeedReq
{
    public Guid OrgId { get; init; }
    public Guid OrgBranchId { get; init; }
    public bool ApplyDemoSeed { get; set; }

    public bool IsValid
    {
        get
        {
            return !(OrgId == Guid.Empty || OrgBranchId == Guid.Empty);
        }
    }
}

/// <summary>
/// Seed request for TMS master data - follows the same pattern as
/// enricher-ai-extension's SeedTenantReq.
/// </summary>
public sealed record SeedTenantReq
{
    public required Guid OrgId { get; init; }
    public required Guid OrgBranchId { get; init; }
    public string CountryCode { get; init; } = string.Empty;
    public string CurrencyCode { get; init; } = string.Empty;
    public string TimeZoneId { get; init; } = string.Empty;
    public bool EnableDemo { get; init; } = false;
}