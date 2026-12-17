using Microsoft.Extensions.Logging;

namespace Shared.Worker;

/// <summary>
/// Thin hosted shell for a broker consumer. All logic lives in
/// <see cref="MessageConsumerProcessor"/>; this worker only owns the host lifecycle.
/// </summary>
public sealed class MessageConsumerWorker(MessageConsumerProcessor processor, ILogger<MessageConsumerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("MessageConsumerWorker '{Consumer}' started", processor.ConsumerName);
        try
        {
            await processor.RunAsync(stoppingToken);
        }
        finally
        {
            logger.LogInformation("MessageConsumerWorker '{Consumer}' stopped", processor.ConsumerName);
        }
    }
}