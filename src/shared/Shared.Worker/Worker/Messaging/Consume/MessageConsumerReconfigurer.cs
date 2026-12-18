using Microsoft.Extensions.Logging;
using Shared.Core;

namespace Shared.Worker;

/// <summary>
/// Tracks all registered <see cref="MessageConsumerProcessor"/> instances and
/// dispatches reconfiguration requests to them.
/// </summary>
public sealed class MessageConsumerReconfigurer : IMessageConsumerReconfigurer
{
    private readonly Dictionary<string, ReconfigurableConsumer> _consumers = new();
    private readonly ILogger<MessageConsumerReconfigurer> _logger;

    public MessageConsumerReconfigurer(ILogger<MessageConsumerReconfigurer> logger)
    {
        _logger = logger;
    }

    /// <summary>Registers a consumer processor for reconfiguration.</summary>
    public void Register(string consumerName, MessageConsumerProcessor processor)
    {
        lock (_consumers)
        {
            if (_consumers.ContainsKey(consumerName))
            {
                throw new InvalidOperationException(
                    $"Consumer '{consumerName}' is already registered for reconfiguration.");
            }
            _consumers[consumerName] = new ReconfigurableConsumer(processor);
            _logger.LogInformation("Consumer '{ConsumerName}' registered for runtime reconfiguration", consumerName);
        }
    }

    public Task ReconfigureAsync(string consumerName, string destination, MessageProvider provider, CancellationToken ct = default)
    {
        ReconfigurableConsumer? consumer;
        lock (_consumers)
        {
            if (!_consumers.TryGetValue(consumerName, out consumer))
            {
                throw new InvalidOperationException(
                    $"Consumer '{consumerName}' is not registered for reconfiguration.");
            }
        }

        _logger.LogInformation(
            "Reconfiguring consumer '{ConsumerName}' to destination '{Destination}' (provider {Provider})",
            consumerName, destination, provider);

        return consumer.ReconfigureAsync(destination, provider, ct);
    }

    public (string Destination, MessageProvider Provider) GetConfiguration(string consumerName)
    {
        lock (_consumers)
        {
            if (!_consumers.TryGetValue(consumerName, out var consumer))
            {
                throw new InvalidOperationException(
                    $"Consumer '{consumerName}' is not registered for reconfiguration.");
            }
            return consumer.GetConfiguration();
        }
    }

    private sealed class ReconfigurableConsumer
    {
        private readonly MessageConsumerProcessor _processor;
        private string _destination = string.Empty;
        private MessageProvider _provider = MessageProvider.Background;

        public ReconfigurableConsumer(MessageConsumerProcessor processor)
        {
            _processor = processor;
        }

        public Task ReconfigureAsync(string destination, MessageProvider provider, CancellationToken ct)
        {
            _destination = destination;
            _provider = provider;
            return _processor.ReconfigureAsync(destination, provider, ct);
        }

        public (string Destination, MessageProvider Provider) GetConfiguration()
            => (_destination, _provider);
    }
}
