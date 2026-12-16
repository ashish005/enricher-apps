using Microsoft.EntityFrameworkCore;
using Shared.Worker;
public sealed class HmsWorker(IServiceScopeFactory scopeFactory, ILogger<HmsWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(HmsWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(1);
    protected override int BatchSize => 50;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        logger.LogInformation("Hms worker cycle started.");
    }
}
