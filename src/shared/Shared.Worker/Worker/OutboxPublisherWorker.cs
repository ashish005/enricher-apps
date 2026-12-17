using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Shared.Worker;

/// <summary>
/// Thin hosted shell for the outbox drain loop. All logic lives in
/// <see cref="IOutboxProcessor"/>; this worker only owns the host lifecycle.
/// </summary>
public sealed class OutboxPublisherWorker(
    IOutboxProcessor processor,
    ILogger<OutboxPublisherWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("OutboxPublisherWorker started");
        try
        {
            await processor.RunAsync(stoppingToken);
        }
        finally
        {
            logger.LogInformation("OutboxPublisherWorker stopped");
        }
    }
}
