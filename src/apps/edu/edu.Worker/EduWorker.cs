using Microsoft.EntityFrameworkCore;
using Shared.Infra.Worker;
public sealed class EduWorker(IServiceScopeFactory scopeFactory, ILogger<EduWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(1);
    private const int BatchSize = 50;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        logger.LogInformation("Edu worker cycle started.");
    }
}
