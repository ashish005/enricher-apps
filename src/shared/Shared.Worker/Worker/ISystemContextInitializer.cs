using Shared.Infra;
namespace Shared.Worker;

internal interface ISystemContextInitializer
{
    Task InitializeAsync(Guid orgId, Guid orgBranchId, CancellationToken ct);
    void Clear();
}

internal sealed class SystemContextInitializer(ITenantContext tenantContext) : ISystemContextInitializer
{
    public async Task InitializeAsync(Guid orgId, Guid orgBranchId, CancellationToken ct)
    {
        ValidateIds(orgId, orgBranchId);

        // var branch = await store.GetActiveBranchAsync(orgId, orgBranchId, ct);
        // if (branch is null)
        // {
        //     throw SecurityErrors.InvalidBranch();
        // }

        tenantContext.SetSystemForTenantContext(orgId, orgBranchId, RoboUser.UserId);
    }

    private static void ValidateIds(Guid orgId, Guid orgBranchId)
    {
        if (orgId == Guid.Empty || orgBranchId == Guid.Empty)
        {
            throw SecurityErrors.InvalidTenant();
        }
    }

    public void Clear() => tenantContext.Clear();
}