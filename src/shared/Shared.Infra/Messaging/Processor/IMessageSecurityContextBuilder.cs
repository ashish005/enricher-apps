using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra.Messaging;

/// <summary>
/// Rebuilds the tenant context carried by a message envelope and validates that the
/// claimed actor may act on that tenant/branch. System messages must come from the
/// robot user; user messages require an active OrgMember row for the org (and branch
/// when the envelope is branch-scoped).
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
                b.Id == envelope.OrgBranchId && b.OrgUnitId == envelope.OrgUnitId &&
                b.IsActive && !b.IsDeleted, ct);
            if (!branchActive)
                throw SecurityErrors.InvalidBranch();
        }

        tenantContext.SetSystemForTenantContext(envelope.OrgUnitId, envelope.OrgBranchId, RoboUser.UserId);
    }

    private async Task InitializeUserAsync(MessageEnvelopeBase envelope, CancellationToken ct)
    {
        if (envelope.UserId is not { } userId || userId == Guid.Empty)
            throw SecurityErrors.UserNotFound();

        var user = await db.Set<OrgUser>().AsNoTracking()
            .SingleOrDefaultAsync(u => u.Id == userId, ct)
            ?? throw SecurityErrors.UserNotFound();

        // OrgMember is the orgId verification record; IsActive=false / IsDeleted denies.
        var member = await db.Set<OrgMember>().AsNoTracking()
            .Where(m => m.OrgUserId == userId && m.OrgUnitId == envelope.OrgUnitId && m.IsActive && !m.IsDeleted)
            .OrderByDescending(m => m.OrgBranchId == envelope.OrgBranchId)
            .FirstOrDefaultAsync(ct)
            ?? throw SecurityErrors.TenantAccessDenied();

        if (envelope.OrgBranchId != Guid.Empty &&
            member.OrgBranchId != Guid.Empty &&
            member.OrgBranchId != envelope.OrgBranchId)
            throw SecurityErrors.TenantAccessDenied();

        string? countryCode = null;
        string? timeZoneId = null;
        if (envelope.OrgBranchId != Guid.Empty)
        {
            var branch = await db.Set<OrgBranch>().AsNoTracking()
                .Where(b => b.Id == envelope.OrgBranchId && b.OrgUnitId == envelope.OrgUnitId)
                .Select(b => new { b.CountryCode, b.TimeZoneId })
                .SingleOrDefaultAsync(ct);
            countryCode = branch?.CountryCode;
            timeZoneId = branch?.TimeZoneId;
        }

        // Permission/role claims are not resolvable off-request; handlers that need them
        // must re-resolve via the identity service. Membership is verified above.
        tenantContext.SetUserContext(
            userId,
            user.Email ?? user.ExternalUserRef.ToString(),
            envelope.OrgUnitId,
            envelope.OrgBranchId,
            new HashSet<Guid>(),
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            countryCode,
            timeZoneId);
    }
}
