using System.Collections.Concurrent;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra.Messaging;

namespace Shared.Infra.Messaging.Providers;

/// <summary>
/// In-process message bus with one channel per destination. Useful for worker-internal
/// fan-out and tests; it does NOT cross process boundaries, so routes should only
/// select MessageProvider.Channel for intra-process delivery.
/// </summary>
public sealed class ChannelMessageBus : IMessagePublisherProvider, IMessageConsumerProvider
{
    private readonly ConcurrentDictionary<string, Channel<ConsumedMessage>> _channels = new(StringComparer.Ordinal);
    private readonly ILogger<ChannelMessageBus> _logger;

    public ChannelMessageBus(ILogger<ChannelMessageBus> logger) => _logger = logger;

    public MessageProvider Provider => MessageProvider.Channel;

    private Channel<ConsumedMessage> ChannelFor(string destination) =>
        _channels.GetOrAdd(destination, _ => Channel.CreateUnbounded<ConsumedMessage>(
            new UnboundedChannelOptions { SingleReader = false, SingleWriter = false }));

    public async Task PublishAsync(string destination, string serializedEnvelope, CancellationToken ct = default)
    {
        var channel = ChannelFor(destination);
        var written = await channel.Writer.WaitToWriteAsync(ct);
        if (!written) throw new InvalidOperationException($"Channel for destination '{destination}' is completed.");
        channel.Writer.TryWrite(new ConsumedMessage
        {
            Destination = destination,
            SerializedEnvelope = serializedEnvelope,
            AcknowledgeAsync = _ => Task.CompletedTask,
            AbandonAsync = async c => { await PublishAsync(destination, serializedEnvelope, c); },
        });
    }

    public async IAsyncEnumerable<ConsumedMessage> ConsumeAsync(string destination, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        var channel = ChannelFor(destination);
        await foreach (var message in channel.Reader.ReadAllAsync(ct))
            yield return message;
    }

    public ValueTask DisposeAsync()
    {
        foreach (var channel in _channels.Values)
            channel.Writer.TryComplete();
        return ValueTask.CompletedTask;
    }
}
