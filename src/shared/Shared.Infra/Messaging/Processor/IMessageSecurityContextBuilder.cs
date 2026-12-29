using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra.Messaging;

/// <summary>
/// Rebuilds the tenant context carried by a message envelope.
/// System messages must come from the robot user; the OrgBranch is validated
/// against the system (OrgUnitIdRef + OrgBranchIdRef). No OrgUser/OrgMember
/// lookup is performed (those entities are not used).
/// </summary>
public interface IMessageSecurityContextBuilder
{
    Task InitializeAsync(MessageEnvelopeBase envelope, CancellationToken cancellationToken);
}

public sealed class MessageSecurityContextBuilder(IAppDbContext db, ITenantContextService tenantContextService) : IMessageSecurityContextBuilder
{
    public async Task InitializeAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        if (envelope.MessageId == Guid.Empty)
            throw SecurityErrors.InvalidMessage();
        if (envelope.OrgUnitId == Guid.Empty)
            throw SecurityErrors.InvalidTenant();

        // Already initialized (e.g. API intake inside a request): only allow the same tenant.
        if (tenantContext.IsInitialized)
        {
            if (
                tenantContext.OrgId != envelope.OrgUnitId ||
                (
                    envelope.OrgBranchId != Guid.Empty && tenantContext.OrgBranchId != envelope.OrgBranchId
                )
            )
                throw SecurityErrors.TenantAccessDenied();
            return;
        }

        await tenantContextService.InitializeEnvelopeAsync(envelope, ct);
    }
}
