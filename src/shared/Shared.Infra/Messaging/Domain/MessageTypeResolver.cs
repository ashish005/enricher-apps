using System.Collections.Concurrent;

namespace Shared.Infra.Messaging;

/// <summary>
/// Resolves message payload CLR types from their serialized type name
/// (assembly-qualified or full name), with a process-wide cache and an
/// AppDomain assembly scan fallback for types Type.GetType can't find.
/// </summary>
public static class MessageTypeResolver
{
    private static readonly ConcurrentDictionary<string, Type?> Cache = new(StringComparer.Ordinal);

    public static Type? Resolve(string? typeName)
    {
        if (string.IsNullOrWhiteSpace(typeName)) return null;
        return Cache.GetOrAdd(typeName, static name =>
        {
            var type = Type.GetType(name);
            if (type is not null) return type;

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                type = assembly.GetType(name);
                if (type is not null) return type;
            }
            return null;
        });
    }
}
