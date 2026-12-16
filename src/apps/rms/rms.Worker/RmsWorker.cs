using Microsoft.EntityFrameworkCore;
using Shared.Worker;
public sealed class RmsWorker(IServiceScopeFactory scopeFactory, ILogger<RmsWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override string WorkerName => nameof(RmsWorker);
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(1);
    protected override int BatchSize => 50;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        logger.LogInformation("Rms worker cycle started.");
    }
}
