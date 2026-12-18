namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.SeedRequest;

/// <summary>
/// Seed request for TMS master data - follows the same pattern as
/// enricher-ai-extension's SeedTenantReq.
/// </summary>
public sealed record SeedTenantReq
{
    public required Guid OrgId { get; init; }
    public required Guid OrgBranchId { get; init; }
    public required int CountryId { get; init; }
    public required string CountryCode { get; init; }
    public required string CurrencyCode { get; init; }
    public required string TimeZoneId { get; init; }
    public bool EnableDemo { get; init; } = false;
}