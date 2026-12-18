using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging.Handlers;

namespace Shared.Infra.Services;

/// <summary>
/// Handles <see cref="ReconfigureConsumerReq"/> by switching a running message
/// consumer to a new destination/provider at runtime. Published to the outbox by
/// the API; processed here by the worker's outbox processor.
/// </summary>
public sealed class ReconfigureConsumerHandler(
    IMessageConsumerReconfigurer reconfigurer,
    ILogger<ReconfigureConsumerHandler> logger)
    : OutboxHandlerBase<ReconfigureConsumerReq>
{
    public override async Task HandleAsync(
        IServiceProvider services,
        ReconfigureConsumerReq payload,
        OutboxMessage message,
        CancellationToken ct)
    {
        using var _ = logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = message.CorrelationId ?? message.MessageId.ToString(),
            ["CausationId"] = message.CausationId ?? string.Empty,
            ["MessageType"] = message.MessageType,
            ["OutboxMessageId"] = message.Id,
            ["ConsumerName"] = payload.ConsumerName,
            ["Destination"] = payload.Destination,
            ["Provider"] = payload.ProviderName,
        });

        try
        {
            await reconfigurer.ReconfigureAsync(payload.ConsumerName, payload.Destination, payload.Provider, ct);

            logger.LogInformation(
                "Consumer '{ConsumerName}' reconfigured to {Provider}/{Destination}",
                payload.ConsumerName, payload.Provider, payload.Destination);
        }
        catch (InvalidOperationException ex)
        {
            logger.LogWarning(ex, "Failed to reconfigure consumer '{ConsumerName}': {Error}",
                payload.ConsumerName, ex.Message);
            throw; // dead-letter after max attempts
        }
    }
}
