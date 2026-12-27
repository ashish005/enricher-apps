using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using RMS.DomainEntities;

namespace RMS.BAL.Seed.UnitOfWork.SeedTenant;

/// <summary>
/// Catalog-based seeder for RMS master data.
/// Each SeedXxxAsync method loads existing entities into a dictionary keyed by Code,
/// upserts catalog definitions, and returns the dictionary for downstream FK lookups.
/// No SaveChangesAsync inside individual seeders — caller commits atomically.
/// Follows enricher-ai-extension's ICatalogSeeder pattern.
/// </summary>
public interface ICatalogSeeder
{
    Task<Dictionary<string, ProjectType>> SeedProjectTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, ProjectCategory>> SeedProjectCategoriesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, ProjectDivision>> SeedProjectDivisionsAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, ProjectBillingType>> SeedProjectBillingTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, ProjectResourceType>> SeedProjectResourceTypesAsync(Guid orgId, CancellationToken ct = default);
    Task<Dictionary<string, OrgWorkflow>> SeedOrgWorkflowsAsync(Guid orgId, Guid orgBranchId, CancellationToken ct = default);
}

public sealed partial class CatalogSeeder(IAppDbContext db, ILogger<CatalogSeeder> logger) : ICatalogSeeder
{
}
