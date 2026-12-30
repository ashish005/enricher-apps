using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Core;

namespace Shared.BAL;

public interface IMessageSecurityContextBuilder
{
    Task InitializeAsync(MessageEnvelopeBase envelope, CancellationToken cancellationToken);
}

public sealed class MessageSecurityContextBuilder(IAppDbContext db, ITenantContextService tenantContextService) : IMessageSecurityContextBuilder
{
    public async Task InitializeAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(envelope);

        if (envelope.MessageId == Guid.Empty) throw SecurityErrors.InvalidMessage();

        if (envelope.OrgUnitId == Guid.Empty) throw SecurityErrors.InvalidTenant();
        // Already initialized (e.g. API intake inside a request): only allow the same tenant.
        if (_context.IsInitialized)
        {
            if (
                _context.OrgId != envelope.OrgUnitId ||
                (envelope.OrgBranchId != Guid.Empty && _context.OrgBranchId != envelope.OrgBranchId)
            )
                throw SecurityErrors.TenantAccessDenied();
            return;
        }

        await tenantContextService.InitializeEnvelopeAsync(envelope, ct);
    }
}