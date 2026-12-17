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
/// DI registration for broker consumers and their message handlers.
/// </summary>
public static class MessageConsumerRegistrationExtensions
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
