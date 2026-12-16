using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Messaging;
using Shared.Infra.Messaging.Providers;
using Shared.Infra.Messaging.Providers.Aws;
using Shared.Infra.Messaging.Providers.Kafka;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterSharedInfraServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITimeZoneService, TimeZoneService>();
        services.AddScoped<IOutboxMessageWriter, OutboxMessageWriter>();
        services.AddScoped<IEnricherAiClient, EnricherAiClient>();

        // ---------- Messaging ----------
        services.AddMemoryCache();
        var messaging = configuration.GetSection(MessagingOptions.SectionName).Get<MessagingOptions>() ?? new MessagingOptions();
        services.AddSingleton(Microsoft.Extensions.Options.Options.Create(messaging));
        services.AddSingleton(messaging);

        services.AddScoped<IMessageRouteResolver, DatabaseMessageRouteResolver>();
        services.AddScoped<IMessageSecurityContextBuilder, MessageSecurityContextBuilder>();
        services.AddScoped<IInboxStore, InboxStore>();
        services.AddScoped<IOutboxStore, OutboxStore>();
        services.AddScoped<IInboxProcessor, InboxProcessor>();
        services.AddScoped<IMessagePublisher, RoutingMessagePublisher>();

        // In-process bus — always available, selected only by explicit routes.
        services.AddSingleton<ChannelMessageBus>();
        services.AddSingleton<IMessagePublisherProvider>(sp => sp.GetRequiredService<ChannelMessageBus>());
        services.AddSingleton<IMessageConsumerProvider>(sp => sp.GetRequiredService<ChannelMessageBus>());

        if (messaging.Kafka.Enabled)
        {
            services.AddSingleton<KafkaPublisherProvider>();
            services.AddSingleton<IMessagePublisherProvider>(sp => sp.GetRequiredService<KafkaPublisherProvider>());
            services.AddSingleton<KafkaConsumerProvider>();
            services.AddSingleton<IMessageConsumerProvider>(sp => sp.GetRequiredService<KafkaConsumerProvider>());
        }

        if (messaging.Aws.Enabled)
        {
            services.AddSingleton<SnsPublisherProvider>();
            services.AddSingleton<IMessagePublisherProvider>(sp => sp.GetRequiredService<SnsPublisherProvider>());
            services.AddSingleton<SqsConsumerProvider>();
            services.AddSingleton<IMessageConsumerProvider>(sp => sp.GetRequiredService<SqsConsumerProvider>());
        }

        // ---------- Messaging ----------
        return services;
    }
}
