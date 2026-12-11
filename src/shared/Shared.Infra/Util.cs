using System.Text.Json;
namespace Shared.Infra;
public static class Util 
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    public static object Deserialize(Type type, string serializedEnvelope) => JsonSerializer.Deserialize(serializedEnvelope, type, JsonOptions)!;

    public static T Deserialize<T>(string serializedEnvelope) => JsonSerializer.Deserialize<T>(serializedEnvelope, JsonOptions)!;

    public static string Serialize(object envelope) => JsonSerializer.Serialize(envelope, JsonOptions);
}
