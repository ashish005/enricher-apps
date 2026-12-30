using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Core;

namespace Shared.Infra.Messaging;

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

        await tenantContextService.InitializeEnvelopeAsync(envelope, ct);
    }
}