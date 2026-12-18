using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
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
/// DI registration for broker consumers and their message handlers.
/// </summary>
public static class MessageConsumerRegistrationExtensions
{
    /// <summary>Registers a message handler for broker-delivered envelopes.</summary>
    /// <exception cref="InvalidOperationException">Thrown if a handler for <see cref="TPayload"/> is already registered.</exception>
    public static IServiceCollection AddMessageHandler<TPayload, THandler>(this IServiceCollection services)
        where TPayload : class
        where THandler : class, IMessageHandler<TPayload>
    {
        var payloadTypeName = typeof(TPayload).FullName ?? typeof(TPayload).Name;

        var alreadyRegistered = services.Any(sd =>
            sd.ServiceType == typeof(IMessageHandler<TPayload>) ||
            (sd.ServiceType == typeof(MessageHandlerRegistration) &&
             sd is { ImplementationInstance: MessageHandlerRegistration reg } &&
             reg.PayloadTypeName == payloadTypeName));

        if (alreadyRegistered)
        {
            throw new InvalidOperationException(
                $"A message handler for payload type '{payloadTypeName}' is already registered. " +
                "Call AddMessageHandler only once per payload type.");
        }

        services.AddScoped<THandler>();
        services.AddScoped<IMessageHandler<TPayload>>(sp => sp.GetRequiredService<THandler>());
        services.AddSingleton(new MessageHandlerRegistration(
            payloadTypeName,
            sp => new TypedMessageHandlerInvoker<TPayload>(sp.GetRequiredService<IMessageHandler<TPayload>>())));
        return services;
    }

    /// <summary>Starts a hosted consumer draining provider/destination into the inbox pipeline.</summary>
    /// <exception cref="InvalidOperationException">Thrown if a consumer for the same destination is already registered.</exception>
    public static IServiceCollection AddMessageConsumer(
        this IServiceCollection services,
        IConfiguration configuration,
        string consumerName,
        MessageProvider provider,
        string destination,
        Action<MessageConsumerOptions>? configure = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(consumerName);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);

        var options = new MessageConsumerOptions();
        configuration.GetSection($"MessageConsumer:{consumerName}").Bind(options);
        configure?.Invoke(options);

        services.AddSingleton(options);

        var registration = new MessageConsumerRegistration
        {
            ConsumerName = consumerName,
            Provider = provider,
            Destination = destination,
        };

        services.AddSingleton(registration);
        services.AddHostedService(sp =>
        {
            var processor = new MessageConsumerProcessor(
                sp.GetRequiredService<IServiceScopeFactory>(),
                sp.GetRequiredService<ILogger<MessageConsumerProcessor>>(),
                registration,
                sp.GetServices<IMessageConsumerProvider>(),
                sp.GetServices<MessageHandlerRegistration>(),
                sp.GetRequiredService<IOptionsSnapshot<MessageConsumerOptions>>(),
                sp.GetService<WorkerOptions>());

            // Register with the reconfigurer so the consumer can be switched at runtime
            var reconfigurer = sp.GetRequiredService<MessageConsumerReconfigurer>();
            reconfigurer.Register(consumerName, processor);

            return processor;
        });

        return services;
    }

    /// <summary>
    /// Registers the <see cref="IMessageConsumerReconfigurer"/> as a singleton so
    /// consumers can be reconfigured at runtime (change destination/provider without restart).
    /// </summary>
    public static IServiceCollection AddConsumerReconfigurer(this IServiceCollection services)
    {
        if (services.Any(sd => sd.ServiceType == typeof(IMessageConsumerReconfigurer)))
            return services;

        services.AddSingleton<IMessageConsumerReconfigurer, MessageConsumerReconfigurer>();
        return services;
    }

    private sealed class TypedMessageHandlerInvoker<TPayload>(IMessageHandler<TPayload> handler) : IMessageHandlerInvoker
        where TPayload : class
    {
        public Task HandleAsync(IServiceProvider services, object envelope, CancellationToken ct)
            => handler.HandleAsync((MessageEnvelope<TPayload>)envelope, ct);
    }
}
