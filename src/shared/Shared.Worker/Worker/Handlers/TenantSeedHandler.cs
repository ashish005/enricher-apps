using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging.Handlers;
using Shared.Infra.Services.Abstraction;

namespace Shared.Infra.Handlers;

/// <summary>
/// Handles tenant seed requests from the outbox.
/// </summary>
public sealed class TenantSeedHandler(ILogger<TenantSeedHandler> logger) : OutboxHandlerBase<SeedReq>
{
    public override async Task HandleAsync(IServiceProvider services, SeedReq payload, OutboxMessage message, CancellationToken ct)
    {
        logger.LogInformation("TenantSeedHandler started seeding for branch {BranchId} (org {OrgId})", payload.OrgBranchId, payload.OrgId);

        await services.GetRequiredService<SeedHelper>().SeedBranchAsync(payload, ct);

        logger.LogInformation("TenantSeedHandler completed seeding for branch {BranchId} (org {OrgId})", payload.OrgBranchId, payload.OrgId);
    }
}