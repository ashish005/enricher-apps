using System.Text.Json;
using Shared.Core;

namespace Shared.Infra.Messaging;

/// <summary>Shared JSON settings for envelope (de)serialization on the wire and in the outbox.</summary>
public static class MessageSerializer
{
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    public static string Serialize<T>(MessageEnvelope<T> envelope) => JsonSerializer.Serialize(envelope, Options);

    /// <summary>Deserializes a full envelope; returns the typed envelope object (MessageEnvelope&lt;T&gt;).</summary>
    public static object DeserializeEnvelope(string json, Type payloadType)
    {
        var envelopeType = typeof(MessageEnvelope<>).MakeGenericType(payloadType);
        return JsonSerializer.Deserialize(json, envelopeType, Options)
            ?? throw new InvalidOperationException($"Unable to deserialize message envelope for '{payloadType.FullName}'.");
    }
}
