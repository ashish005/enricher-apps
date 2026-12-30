// using System.Collections.Generic;
// using System.Threading.Tasks;

// namespace Shared.BAL;

// public interface ITenantService
// {
//     Guid CurrentOrgId { get; }
//     Guid CurrentOrgBranchId { get; }
//     IReadOnlySet<string> Permissions { get; }
//     bool HasPermission(string permission);
//     Task<bool> IsTenantActiveAsync(Guid orgId, CancellationToken ct = default);
// }
