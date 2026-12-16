using Shared.Core;

namespace Shared.Infra.Messaging;

/// <summary>Application-facing publish API. Routes each envelope through the
/// MessageRoute table to the configured provider.</summary>
public interface IMessagePublisher
{
    /// <summary>Publishes an envelope. For the Background provider the row is added to the
    /// ambient unit of work — it commits atomically with the caller's SaveChanges/transaction.</summary>
    Task PublishAsync<T>(MessageEnvelope<T> envelope, CancellationToken ct = default);

    /// <summary>Re-publishes an already-serialized envelope (broker-to-broker forwarding).</summary>
    Task PublishEnvelopeAsync(Type payloadType, string serializedEnvelope, CancellationToken ct = default);
}

/// <summary>
/// Routes envelopes to the provider selected by the MessageRoute table.
/// The serialized envelope is what crosses the wire — providers never see the CLR type.
/// </summary>
public sealed class RoutingMessagePublisher(
    IMessageRouteResolver routeResolver,
    IEnumerable<IMessagePublisherProvider> providers,
    ILogger<RoutingMessagePublisher> logger) : IMessagePublisher
{
    public async Task PublishAsync<T>(MessageEnvelope<T> envelope, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        var serialized = MessageSerializer.Serialize(envelope);
        await PublishCoreAsync(typeof(T), serialized, ct);
    }

    public async Task PublishEnvelopeAsync(Type payloadType, string serializedEnvelope, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(payloadType);
        ArgumentException.ThrowIfNullOrWhiteSpace(serializedEnvelope);
        await PublishCoreAsync(payloadType, serializedEnvelope, ct);
    }

    private async Task PublishCoreAsync(Type payloadType, string serializedEnvelope, CancellationToken ct)
    {
        var route = await routeResolver.ResolveAsync(MessageDirection.Publish, new MessageRoutingContext(payloadType), ct);

        var provider = providers.FirstOrDefault(p => p.Provider == route.Provider)
            ?? throw new InvalidOperationException(
                $"No publisher registered for provider '{route.Provider}' (message '{payloadType.FullName}'). " +
                "Enable the provider in Messaging configuration.");

        var destination = route.Destination ?? throw new InvalidOperationException($"Message route for '{payloadType.FullName}' has no destination.");

        await provider.PublishAsync(destination, serializedEnvelope, ct);

        logger.LogDebug("Published {PayloadType} via {Provider} to {Destination}", payloadType.FullName, route.Provider, destination);
    }
}