using Microsoft.EntityFrameworkCore;
using Shared.Infra.Worker;
public sealed class RmsWorker(IServiceScopeFactory scopeFactory, ILogger<RmsWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval => TimeSpan.FromMinutes(1);
    private const int BatchSize = 50;

    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        logger.LogInformation("Rms worker cycle started.");
    }
}
