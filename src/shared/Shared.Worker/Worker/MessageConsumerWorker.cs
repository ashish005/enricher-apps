using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.Worker;

/// <summary>Consumer-side registration: which provider destination this worker drains.</summary>
public sealed class MessageConsumerRegistration
{
    public required string ConsumerName { get; init; }
    public required MessageProvider Provider { get; init; }
    public required string Destination { get; init; }
}

/// <summary>Maps a payload type name to a handler invoker for broker-delivered envelopes.</summary>
public sealed record MessageHandlerRegistration(
    string PayloadTypeName,
    Func<IServiceProvider, IMessageHandlerInvoker> CreateInvoker);

public interface IMessageHandlerInvoker
{
    Task HandleAsync(IServiceProvider services, object envelope, CancellationToken ct);
}

/// <summary>
/// Drains one provider destination and feeds each envelope through the inbox pipeline
/// (security rebuild → dedup claim → handler → ack bookkeeping). Provider faults
/// restart the consume loop after a backoff until shutdown.
/// </summary>
public sealed class MessageConsumerProcessor
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MessageConsumerProcessor> _logger;
    private readonly MessageConsumerRegistration _registration;
    private readonly IReadOnlyList<IMessageConsumerProvider> _providers;
    private readonly IReadOnlyDictionary<string, MessageHandlerRegistration> _handlers;

    public string ConsumerName => _registration.ConsumerName;

    public MessageConsumerProcessor(
        IServiceScopeFactory scopeFactory,
        ILogger<MessageConsumerProcessor> logger,
        MessageConsumerRegistration registration,
        IEnumerable<IMessageConsumerProvider> providers,
        IEnumerable<MessageHandlerRegistration> handlers)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _registration = registration;
        _providers = providers.ToList();
        _handlers = handlers
            .GroupBy(h => h.PayloadTypeName, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.Ordinal);
    }

    public async Task RunAsync(CancellationToken stoppingToken)
    {
        var provider = _providers.FirstOrDefault(p => p.Provider == _registration.Provider);
        if (provider is null)
        {
            _logger.LogError(
                "Message consumer '{Consumer}' cannot start: no {Provider} consumer provider registered. " +
                "Enable it in Messaging configuration.", _registration.ConsumerName, _registration.Provider);
            return;
        }

        if (_handlers.Count == 0)
        {
            _logger.LogWarning("Message consumer '{Consumer}' has no registered message handlers", _registration.ConsumerName);
        }

        _logger.LogInformation("Message consumer '{Consumer}' started on {Provider}/{Destination}",
            _registration.ConsumerName, _registration.Provider, _registration.Destination);

        // Restart loop: a broker outage or provider fault must not permanently kill the
        // consumer — re-subscribe after a backoff until shutdown is requested.
        var restartDelay = TimeSpan.FromSeconds(5);
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await foreach (var consumed in provider.ConsumeAsync(_registration.Destination, stoppingToken))
                {
                    InboxProcessingResult result;
                    try
                    {
                        result = await ProcessConsumedAsync(consumed, stoppingToken);
                    }
                    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Consumer '{Consumer}' failed on message from {Destination}",
                            _registration.ConsumerName, consumed.Destination);
                        result = InboxProcessingResult.Retry;
                    }

                    try
                    {
                        if (result is InboxProcessingResult.Processed or InboxProcessingResult.AlreadyProcessed or InboxProcessingResult.DeadLetter)
                            await consumed.AcknowledgeAsync(stoppingToken);
                        else if (consumed.AbandonAsync is not null)
                            await consumed.AbandonAsync(stoppingToken);
                        // Retry with no AbandonAsync: broker redelivery policy applies (visibility timeout / restart).
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Ack/abandon failed for consumer '{Consumer}'", _registration.ConsumerName);
                    }
                }

                // Enumerable completed without cancellation — treat as a fault and restart.
                _logger.LogWarning("Consumer '{Consumer}' stream ended; restarting in {Delay}", _registration.ConsumerName, restartDelay);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break; // normal shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Message consumer '{Consumer}' faulted; restarting in {Delay}",
                    _registration.ConsumerName, restartDelay);
            }

            try { await Task.Delay(restartDelay, stoppingToken); }
            catch (OperationCanceledException) { break; }
        }

        _logger.LogInformation("Message consumer '{Consumer}' stopped", _registration.ConsumerName);
    }

    private async Task<InboxProcessingResult> ProcessConsumedAsync(ConsumedMessage consumed, CancellationToken ct)
    {
        // Envelope header peek — MessageType is the payload CLR type name by convention.
        // Malformed JSON is a poison message: dead-letter (ack) rather than retry forever.
        string? messageType;
        try
        {
            using var doc = JsonDocument.Parse(consumed.SerializedEnvelope);
            messageType = doc.RootElement.TryGetProperty("messageType", out var mt) ? mt.GetString() : null;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning("Consumer '{Consumer}': malformed envelope JSON on {Destination}: {Error}",
                _registration.ConsumerName, consumed.Destination, ex.Message);
            return InboxProcessingResult.DeadLetter;
        }

        var payloadType = MessageTypeResolver.Resolve(messageType);
        if (payloadType is null || !_handlers.TryGetValue(payloadType.FullName ?? payloadType.Name, out var registration))
        {
            _logger.LogWarning("Consumer '{Consumer}': no handler for message type '{MessageType}' on {Destination}; acknowledging to avoid poison loop",
                _registration.ConsumerName, messageType, consumed.Destination);
            return InboxProcessingResult.DeadLetter;
        }

        await using var scope = _scopeFactory.CreateAsyncScope();
        var services = scope.ServiceProvider;

        object envelopeObj;
        try
        {
            envelopeObj = MessageSerializer.DeserializeEnvelope(consumed.SerializedEnvelope, payloadType);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or NotSupportedException)
        {
            _logger.LogWarning("Consumer '{Consumer}': failed to deserialize envelope for '{MessageType}' on {Destination}: {Error}",
                _registration.ConsumerName, messageType, consumed.Destination, ex.Message);
            return InboxProcessingResult.DeadLetter;
        }

        var envelopeBase = (MessageEnvelopeBase)envelopeObj;
        var invoker = registration.CreateInvoker(services);

        var routeResolver = services.GetService<IMessageRouteResolver>();
        var maxAttempts = routeResolver is null ? (int?)null : (await routeResolver.ResolveAsync(
            MessageDirection.Consume, new MessageRoutingContext(payloadType), ct)).MaxAttempts;

        var inboxProcessor = services.GetRequiredService<IInboxProcessor>();
        return await inboxProcessor.ProcessAsync(
            envelopeBase, _registration.ConsumerName,
            innerCt => invoker.HandleAsync(services, envelopeObj, innerCt),
            maxAttempts, ct);
    }
}

/// <summary>
/// Thin hosted shell for a broker consumer. All logic lives in
/// <see cref="MessageConsumerProcessor"/>; this worker only owns the host lifecycle.
/// </summary>
public sealed class MessageConsumerWorker(
    MessageConsumerProcessor processor,
    ILogger<MessageConsumerWorker> logger) : BackgroundService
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

public static class MessageConsumerWorkerExtensions
{
    /// <summary>Registers a message handler for broker-delivered envelopes.</summary>
    public static IServiceCollection AddMessageHandler<TPayload, THandler>(this IServiceCollection services)
        where TPayload : class
        where THandler : class, IMessageHandler<TPayload>
    {
        services.AddScoped<THandler>();
        services.AddScoped<IMessageHandler<TPayload>>(sp => sp.GetRequiredService<THandler>());
        services.AddSingleton(new MessageHandlerRegistration(
            typeof(TPayload).FullName ?? typeof(TPayload).Name,
            sp => new TypedMessageHandlerInvoker<TPayload>(sp.GetRequiredService<IMessageHandler<TPayload>>())));
        return services;
    }

    /// <summary>Starts a hosted consumer draining provider/destination into the inbox pipeline.</summary>
    public static IServiceCollection AddMessageConsumer(
        this IServiceCollection services,
        string consumerName,
        MessageProvider provider,
        string destination)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(consumerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);

        var registration = new MessageConsumerRegistration
        {
            ConsumerName = consumerName,
            Provider = provider,
            Destination = destination,
        };

        services.AddSingleton(registration);
        services.AddHostedService(sp => new MessageConsumerWorker(
            new MessageConsumerProcessor(
                sp.GetRequiredService<IServiceScopeFactory>(),
                sp.GetRequiredService<ILogger<MessageConsumerProcessor>>(),
                registration,
                sp.GetServices<IMessageConsumerProvider>(),
                sp.GetServices<MessageHandlerRegistration>()),
            sp.GetRequiredService<ILogger<MessageConsumerWorker>>()));

        return services;
    }

    private sealed class TypedMessageHandlerInvoker<TPayload>(IMessageHandler<TPayload> handler) : IMessageHandlerInvoker
        where TPayload : class
    {
        public Task HandleAsync(IServiceProvider services, object envelope, CancellationToken ct)
            => handler.HandleAsync((MessageEnvelope<TPayload>)envelope, ct);
    }
}
