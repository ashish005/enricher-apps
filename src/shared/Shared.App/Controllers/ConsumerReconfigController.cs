using Microsoft.AspNetCore.Mvc;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.App.Controllers;

/// <summary>
/// Reconfigures running message consumers at runtime — switch which channel
/// (Kafka topic, SNS topic, SQS queue, etc.) a consumer drains without restarting.
/// Publishes a <see cref="ReconfigureConsumerReq"/> to the transactional outbox;
/// the worker's outbox processor drains it and <see cref="Shared.BAL.Services.OutboxHandlers.ReconfigureConsumerHandler"/>
/// applies the change.
/// </summary>
[ApiController]
[Route("api/consumers")]
public sealed class ConsumerReconfigController(IMessagePublisher publisher) : ControllerBase
{
    /// <summary>
    /// Gets the current destination/provider for a registered consumer.
    /// </summary>
    [HttpGet("{consumerName}/config")]
    public IActionResult GetConfig(string consumerName)
    {
        return Ok(new { consumerName = consumerName, status = "use worker endpoint for live config" });
    }

    /// <summary>
    /// Switches a consumer to a new destination/provider at runtime.
    /// </summary>
    /// <param name="consumerName">Name of the registered consumer (from <c>AddMessageConsumer</c>).</param>
    /// <param name="req">New destination and provider.</param>
    [HttpPost("{consumerName}/reconfigure")]
    public async Task<IActionResult> Reconfigure(
        string consumerName,
        [FromBody] ReconfigureConsumerReq req,
        CancellationToken ct)
    {
        var envelope = new MessageEnvelope<ReconfigureConsumerReq>(
            MessageId: Guid.NewGuid(),
            MessageType: nameof(ReconfigureConsumerReq),
            OrgId: Guid.Empty,
            OrgBranchId: Guid.Empty,
            Priority: MessagePriority.Normal,
            Payload: req with { ConsumerName = consumerName },
            ActorType: MessageActorType.System,
            UserId: null,
            CorrelationId: null,
            CausationId: null);

        await publisher.PublishAsync(envelope, ct);

        return Accepted(new
        {
            consumerName = consumerName,
            destination = req.Destination,
            provider = req.ProviderName,
            status = "reconfiguration queued via outbox"
        });
    }
}
