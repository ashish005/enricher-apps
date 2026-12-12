using Microsoft.EntityFrameworkCore;
using Shared.Infra.Worker;
public sealed class TmsWorker(IServiceScopeFactory scopeFactory, ILogger<TmsWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(1);
    private const int BatchSize = 50;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        logger.LogInformation("Tms worker cycle started.");
    }
}
