
using Shared.Infra;
using Shared.Core;

public interface ISeedTenantService
{
    /// <summary>
    /// Idempotent per-branch seed: EV global masters + the branch country's Tier C set
    /// (+ demo data when Seed__DemoEnabled). Stamps OrgBranch.SeedAppliedAt/SeedStatus.
    /// Runs under system-for-tenant context; every query is explicitly org-scoped.
    /// </summary>
    Task SeedTenantAsync(SeedTenantReq request, CancellationToken cancellationToken = default);
}