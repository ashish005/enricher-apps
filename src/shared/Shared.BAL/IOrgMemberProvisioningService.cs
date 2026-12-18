using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Shared.Core;

namespace Shared.BAL;

public sealed record OrgMemberSeedDefinition
{
    public required string ExternalSubject { get; init; }
    public required string Email { get; init; }
    public required string DisplayName { get; init; }
    public required string UserTypeCode { get; init; }
    public required string RoleCode { get; init; }
    public bool AllBranches { get; init; }
    public IReadOnlyCollection<Guid> BranchIds { get; init; } = [];

    public IReadOnlyCollection<string> PermissionCodes { get; init; } = [];
    public string? AccountName { get; init; }
    public string? AccountCode { get; init; }
    public string AccountGroupCode =>
        UserTypeCode switch
        {
            USER_TYPE.EMPLOYEE => "employee_receivables",
            USER_TYPE.CUSTOMER => "customer_receivables",
            USER_TYPE.VENDOR => "supplier_payables",

            _ => throw new InvalidOperationException(
                $"No account group mapping exists for user type '{UserTypeCode}'.")
        };

    public bool CreateAccount { get; init; } = true;
}

public interface IOrgMemberProvisioningService
{
    Task ProvisionMemberAsync(OrgMemberSeedDefinition definition, CancellationToken ct = default);
}
