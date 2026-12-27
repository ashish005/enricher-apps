namespace Shared.Core;

/// <summary>
/// App-specific tenant seed contract. Each application implements its own seeding
/// logic (global masters, country masters, demo data) and registers it as
/// <see cref="ISeedTenantService"/>. The shared <see cref="BranchSeedWorker"/>
/// polls for unseeded branches and delegates to this service.
/// </summary>
public interface ISeedTenantService
{
    Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default);
}
