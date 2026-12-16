using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Shared.Core;

namespace Shared.BAL;

public interface IOrgMemberProvisioningService
{
    Task ProvisionMemberAsync(OrgMemberSeedDefinition definition, CancellationToken ct = default);
}
