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

public sealed class MessageSecurityContextBuilder(IAppDbContext db, ITenantContext tenantContext) : IMessageSecurityContextBuilder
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
            if (tenantContext.OrgId != envelope.OrgUnitId ||
                (envelope.OrgBranchId != Guid.Empty && tenantContext.OrgBranchId != envelope.OrgBranchId))
                throw SecurityErrors.TenantAccessDenied();
            return;
        }

        if (envelope.ActorType == MessageActorType.System)
        {
            await InitializeSystemAsync(envelope, ct);
            return;
        }

        await InitializeUserAsync(envelope, ct);
    }

    private async Task InitializeSystemAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        if (envelope.UserId is { } userId && userId != RoboUser.UserId)
            throw SecurityErrors.InvalidSystemUser();

        if (envelope.OrgBranchId != Guid.Empty)
        {
            var branchActive = await db.Set<OrgBranch>().AsNoTracking().AnyAsync(b =>
                b.OrgBranchIdRef == envelope.OrgBranchId && b.OrgUnitIdRef == envelope.OrgUnitId &&
                b.IsActive && !b.IsDeleted, ct);
            if (!branchActive)
                throw SecurityErrors.InvalidBranch();
        }

        tenantContext.SetSystemForTenantContext(envelope.OrgUnitId, envelope.OrgBranchId);
    }

    private async Task InitializeUserAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        if (envelope.UserId is not { } userId || userId == Guid.Empty)
            throw SecurityErrors.UserNotFound();

        string? countryCode = null;
        string? timeZoneId = null;
        if (envelope.OrgBranchId != Guid.Empty)
        {
            var branch = await db.Set<OrgBranch>().AsNoTracking()
                .Where(b => b.OrgBranchIdRef == envelope.OrgBranchId && b.OrgUnitIdRef == envelope.OrgUnitId)
                .Select(b => new { b.CountryCode, b.TimeZoneId })
                .SingleOrDefaultAsync(ct);
            countryCode = branch?.CountryCode;
            timeZoneId = branch?.TimeZoneId;
        }

        // Permission/role claims are not resolvable off-request; handlers that need them
        // must re-resolve via the identity service. Membership is no longer verified
        // (OrgUser/OrgMember entities removed — tenant isolation via OrgBranch validation).
        tenantContext.SetUserContext(
            userId,
            userId.ToString(),
            envelope.OrgUnitId,
            envelope.OrgBranchId,
            new HashSet<Guid>(),
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            countryCode,
            timeZoneId);
    }
}
