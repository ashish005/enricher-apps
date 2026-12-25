using Microsoft.Extensions.Options;

namespace Edu.BAL.Providers;

public interface IProviderRegistry
{
    IProvider Find(ProviderType type, string? name = null);
    T Get<T>(ProviderType type, string? name = null) where T : class, IProvider;
}

public sealed class ProviderRegistry : IProviderRegistry
{
    private readonly Dictionary<(ProviderType Type, string Name), IProvider> _byKey;
    private readonly Dictionary<ProviderType, IProvider> _defaults;

    public ProviderRegistry(IEnumerable<IProvider> providers, IOptions<EduPlatformOptions> options)
        : this(providers, options.Value)
    {
    }

    private ProviderRegistry(IEnumerable<IProvider> providers, EduPlatformOptions options)
    {
        _byKey = new Dictionary<(ProviderType Type, string Name), IProvider>();
        _defaults = new Dictionary<ProviderType, IProvider>();

        foreach (var provider in providers)
        {
            if (string.IsNullOrWhiteSpace(provider.Name))
            {
                throw new InvalidOperationException($"Provider of type {provider.Type} has an empty name.");
            }

            var key = (provider.Type, provider.Name);
            if (!_byKey.TryAdd(key, provider))
            {
                throw new InvalidOperationException($"Duplicate provider '{provider.Name}' registered for type {provider.Type}.");
            }
        }

        _defaults[ProviderType.Payment] = Resolve(ProviderType.Payment, options.Payment.Name);
        _defaults[ProviderType.Notification] = Resolve(ProviderType.Notification, options.Notification.Name);
        _defaults[ProviderType.Accounting] = Resolve(ProviderType.Accounting, options.Accounting.Name);
        _defaults[ProviderType.Identity] = Resolve(ProviderType.Identity, options.Identity.Name);
    }

    private IProvider Resolve(ProviderType type, string configuredName)
    {
        if (string.IsNullOrWhiteSpace(configuredName))
        {
            throw new InvalidOperationException($"No provider configured for type {type}.");
        }

        if (!_byKey.TryGetValue((type, configuredName), out var provider))
        {
            throw new InvalidOperationException($"Provider '{configuredName}' is not registered for type {type}.");
        }

        return provider;
    }

    public IProvider Find(ProviderType type, string? name = null)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            if (_byKey.TryGetValue((type, name!), out var exact))
            {
                return exact;
            }

            throw new InvalidOperationException($"Provider '{name}' is not registered for type {type}.");
        }

        if (_defaults.TryGetValue(type, out var fallback))
        {
            return fallback;
        }

        throw new InvalidOperationException($"No provider registered for type {type}.");
    }

    public T Get<T>(ProviderType type, string? name = null) where T : class, IProvider
    {
        var provider = Find(type, name);
        return provider as T ?? throw new InvalidOperationException($"Registered provider for type {type} is not compatible with {typeof(T).Name}.");
    }
}