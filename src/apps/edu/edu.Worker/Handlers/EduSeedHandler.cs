using Edu.BAL.Services;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging.Handlers;
using Shared.Worker;

namespace Edu.Worker.Handlers;

/// <summary>
/// Handles edu seed requests from the outbox.
/// </summary>
public sealed class EduSeedHandler(ILogger<EduSeedHandler> logger) : OutboxHandlerBase<SeedReq>
{
    public override async Task HandleAsync(IServiceProvider services, SeedReq payload, OutboxMessage message, CancellationToken ct)
    {
        var seeder = services.GetRequiredService<IEduMasterSeeder>();
        await seeder.SeedOrgAsync(payload.OrgId, ct);

        logger.LogInformation("EduSeedHandler completed seeding for org {OrgId}", payload.OrgId);
    }
}