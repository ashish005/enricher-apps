using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Core;
using Shared.Infra.Services;

namespace Shared.Worker;

/// <summary>
/// Extension to register dynamic channel reconfiguration infrastructure.
/// This enables all apps to switch which channel (Kafka topic, SNS topic,
/// SQS queue, etc.) a message consumer drains at runtime without restarting.
///
/// Usage in any app's worker/Program.cs:
///     builder.Services.AddDynamicChannelReconfiguration(configuration);
///     builder.Services.AddOutboxHandler<ReconfigureConsumerHandler>(); // app-specific handler
///
/// Usage in any app's API/Program.cs:
///     builder.Services.AddControllers()
///         .AddApplicationPart(typeof(ConsumerReconfigController).Assembly);
/// </summary>
public static class DynamicChannelReconfigurationExtensions
{
    /// <summary>
    /// Registers the outbox handler for <see cref="ReconfigureConsumerReq"/>,
    /// the consumer reconfigurer singleton, and wires up runtime channel switching.
    /// Call once per worker application.
    /// </summary>
    public static IServiceCollection AddDynamicChannelReconfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register the outbox handler that processes ReconfigureConsumerReq
        services.AddOutboxHandler<ReconfigureConsumerHandler>();

        // Register the runtime reconfigurer singleton
        services.AddConsumerReconfigurer();

        return services;
    }
}
