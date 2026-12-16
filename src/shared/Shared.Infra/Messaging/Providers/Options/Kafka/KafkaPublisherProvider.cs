using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.Infra.Messaging.Providers.Kafka;

/// <summary>Kafka publisher: destination is the topic name.</summary>
public sealed class KafkaPublisherProvider : IMessagePublisherProvider, IAsyncDisposable
{
    private readonly KafkaMessagingOptions _options;
    private readonly ILogger<KafkaPublisherProvider> _logger;
    private IProducer<string, string>? _producer;

    public KafkaPublisherProvider(IOptions<MessagingOptions> options, ILogger<KafkaPublisherProvider> logger)
    {
        _options = options.Value.Kafka;
        _logger = logger;
    }

    public MessageProvider Provider => MessageProvider.Kafka;

    private IProducer<string, string> Producer => _producer ??= new ProducerBuilder<string, string>(new ProducerConfig
    {
        BootstrapServers = _options.BootstrapServers,
        Acks = Enum.TryParse<Acks>(_options.Acks, true, out var acks) ? acks : Acks.All,
        EnableIdempotence = _options.EnableIdempotence,
    }).Build();

    public async Task PublishAsync(string destination, string serializedEnvelope, CancellationToken ct = default)
    {
        var result = await Producer.ProduceAsync(destination, new Message<string, string>
        {
            Value = serializedEnvelope,
        }, ct);
        _logger.LogDebug("Published to Kafka topic {Topic} partition {Partition} offset {Offset}",
            result.Topic, result.Partition, result.Offset.Value);
    }

    public ValueTask DisposeAsync()
    {
        _producer?.Flush(TimeSpan.FromSeconds(5));
        _producer?.Dispose();
        return ValueTask.CompletedTask;
    }
}