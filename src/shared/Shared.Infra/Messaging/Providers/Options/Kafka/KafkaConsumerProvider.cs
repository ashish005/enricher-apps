using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.Infra.Messaging.Providers.Kafka;

/// <summary>
/// Kafka consumer: one IConsumer per destination subscription. Offsets commit only on
/// Acknowledge; Abandon seeks back so the message is redelivered promptly.
/// </summary>
public sealed class KafkaConsumerProvider : IMessageConsumerProvider
{
    private readonly KafkaMessagingOptions _options;
    private readonly ILogger<KafkaConsumerProvider> _logger;

    public KafkaConsumerProvider(IOptions<MessagingOptions> options, ILogger<KafkaConsumerProvider> logger)
    {
        _options = options.Value.Kafka;
        _logger = logger;
    }

    public MessageProvider Provider => MessageProvider.Kafka;

    public async IAsyncEnumerable<ConsumedMessage> ConsumeAsync(
        string destination, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var consumer = new ConsumerBuilder<string, string>(new ConsumerConfig
        {
            BootstrapServers = _options.BootstrapServers,
            GroupId = _options.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false,
            EnableAutoOffsetStore = false,
            SessionTimeoutMs = _options.SessionTimeoutMs,
            MaxPollIntervalMs = _options.MaxPollIntervalMs,
        }).Build();

        consumer.Subscribe(destination);
        _logger.LogInformation("Kafka consumer subscribed to {Topic} (group {GroupId})", destination, _options.GroupId);

        while (!ct.IsCancellationRequested)
        {
            ConsumeResult<string, string> result;
            try
            {
                result = consumer.Consume(ct);
            }
            catch (OperationCanceledException) { break; }
            catch (ConsumeException ex)
            {
                _logger.LogWarning(ex, "Kafka consume error on {Topic}; retrying", destination);
                await Task.Delay(TimeSpan.FromSeconds(1), ct);
                continue;
            }

            if (result.IsPartitionEOF) continue;

            var partition = result.TopicPartitionOffset;
            yield return new ConsumedMessage
            {
                Destination = destination,
                SerializedEnvelope = result.Message.Value,
                AcknowledgeAsync = _ =>
                {
                    try { consumer.Commit(result); }
                    catch (KafkaException ex) { _logger.LogWarning(ex, "Kafka commit failed for {Topic}@{Offset}", destination, result.Offset.Value); }
                    return Task.CompletedTask;
                },
                AbandonAsync = _ =>
                {
                    try { consumer.Seek(partition); }
                    catch (KafkaException ex) { _logger.LogWarning(ex, "Kafka seek-back failed for {Topic}@{Offset}", destination, result.Offset.Value); }
                    return Task.CompletedTask;
                },
            };
        }

        try { consumer.Close(); } catch { /* shutting down */ }
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
