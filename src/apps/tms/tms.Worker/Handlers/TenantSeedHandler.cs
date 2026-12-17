using TMS.BAL.Services;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging.Handlers;

namespace TMS.Worker.Handlers;

/// <summary>
/// Handles tenant seed requests from the outbox.
/// </summary>
public sealed class TenantSeedHandler(ILogger<TenantSeedHandler> logger) : OutboxHandlerBase<SeedReq>
{
    public override async Task HandleAsync(IServiceProvider services, SeedReq payload, OutboxMessage message, CancellationToken ct)
    {
        var seedService = services.GetRequiredService<ITenantSeedService>();
        await seedService.SeedBranchAsync(payload, ct);

        logger.LogInformation("TenantSeedHandler completed seeding for branch {BranchId} (org {OrgId})",
            payload.OrgBranchId, payload.OrgId);
    }
}
