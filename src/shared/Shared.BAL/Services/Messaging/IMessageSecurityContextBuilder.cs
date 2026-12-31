using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra;

namespace Shared.BAL.Services;

public interface IMessageSecurityContextBuilder
{
    bool IsInitialized { get; }
    void Clear();
    Task InitializeAsync(MessageEnvelopeBase envelope, CancellationToken cancellationToken);
}

public sealed class MessageSecurityContextBuilder(IAppDbContext db, ITenantContext tenantContext) : IMessageSecurityContextBuilder
{
    public async Task InitializeAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(envelope);

        if (envelope.MessageId == Guid.Empty) throw SecurityErrors.InvalidMessage();

        if (envelope.OrgUnitId == Guid.Empty) throw SecurityErrors.InvalidTenant();
        // Already initialized (e.g. API intake inside a request): only allow the same tenant.
        if (tenantContext.IsInitialized)
        {
            if (
                tenantContext.OrgId != envelope.OrgUnitId ||
                (envelope.OrgBranchId != Guid.Empty && tenantContext.OrgBranchId != envelope.OrgBranchId)
            )
                throw SecurityErrors.TenantAccessDenied();
            return;
        }

        var branch = await db.Set<OrgBranch>().AsNoTracking().SingleOrDefaultAsync(b => b.OrgUnitIdRef == envelope.OrgUnitId && b.OrgBranchIdRef == envelope.OrgBranchId && !b.IsDeleted, ct);
        if (branch is null)
        {
            throw SecurityErrors.InvalidBranch();
        }

        if (envelope.ActorType == MessageActorType.System)
        {
            if (envelope.UserId is { } userId && userId != RoboUser.UserId)
                throw SecurityErrors.InvalidSystemUser();

            tenantContext.SetSystemForTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef);
            tenantContext.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
        }
        else
        {
            if (envelope.UserId is not { } userId || userId == Guid.Empty)
                throw SecurityErrors.UserNotFound();

            tenantContext.SetApiTenantContext(branch.OrgUnitIdRef, branch.OrgBranchIdRef, userId, userId.ToString(), new HashSet<Guid>(), new HashSet<string>(StringComparer.OrdinalIgnoreCase));
            tenantContext.SetLocationContext(branch.CountryCode, branch.TimeZoneId);
        }
    }

    public bool IsInitialized => tenantContext.IsInitialized;

    public void Clear() => tenantContext.Clear();
}