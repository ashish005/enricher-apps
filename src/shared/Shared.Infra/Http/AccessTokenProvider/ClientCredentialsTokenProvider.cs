using System.Net.Http;
using System.Net.Http.Headers;
using IdentityModel.Client;
using Microsoft.Extensions.Options;

namespace Shared.Infra.Http;
/// <summary>
/// Obtains and caches OAuth 2.0 client credentials access tokens.
/// Tokens are cached in-memory with a refresh-before-expiry buffer to avoid
/// recreating tokens on every request. Thread-safe via SemaphoreSlim.
/// </summary>
public abstract class ClientCredentialsTokenProvider : IDisposable
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly TokenAuthenticationOptions _options;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);
    private string? _accessToken;
    private string? _tokenEndpoint;
    private DateTimeOffset _refreshAt;
    private DateTimeOffset _expiresAt;
    private bool _disposed;

    public ClientCredentialsTokenProvider(IHttpClientFactory httpClientFactory, IOptions<TokenAuthenticationOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (HasValidToken())
        {
            return _accessToken!;
        }

        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            if (HasValidToken())
            {
                return _accessToken!;
            }

            var client = _httpClientFactory.CreateClient();
            if (string.IsNullOrWhiteSpace(_tokenEndpoint))
            {
                var discovery = await client.GetDiscoveryDocumentAsync(
                    new DiscoveryDocumentRequest
                    {
                        Address = _options.Authority,
                        Policy = { RequireHttps = true }
                    },
                    cancellationToken).ConfigureAwait(false);

                if (discovery.IsError || string.IsNullOrWhiteSpace(discovery.TokenEndpoint))
                {
                    throw new InvalidOperationException("Unable to discover the OAuth token endpoint.");
                }

                _tokenEndpoint = discovery.TokenEndpoint;
            }

            var response = await client.RequestClientCredentialsTokenAsync(
                new ClientCredentialsTokenRequest
                {
                    Address = _tokenEndpoint,
                    ClientId = _options.ClientId,
                    ClientSecret = _options.ClientSecret,
                    Scope = _options.Scope
                },
                cancellationToken).ConfigureAwait(false);

            if (response.IsError || string.IsNullOrWhiteSpace(response.AccessToken))
            {
                throw new InvalidOperationException($"Access-token acquisition failed: {response.Error}");
            }

            if (response.ExpiresIn <= 0)
            {
                throw new InvalidOperationException("Identity provider returned an invalid token lifetime.");
            }

            var now = DateTimeOffset.UtcNow;
            var expiresIn = response.ExpiresIn;
            var buffer = Math.Clamp(_options.RefreshBeforeExpirySeconds, 0, 300);

            // Avoid refreshing continuously for short-lived tokens.
            buffer = Math.Min(buffer, Math.Max(0, expiresIn / 10));

            _accessToken = response.AccessToken;
            _expiresAt = now.AddSeconds(expiresIn);
            _refreshAt = _expiresAt.AddSeconds(-buffer);

            return _accessToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    private bool HasValidToken()
    {
        if (_disposed)
        {
            return false;
        }

        var now = DateTimeOffset.UtcNow;
        return !string.IsNullOrWhiteSpace(_accessToken) && now < _refreshAt && now < _expiresAt;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _refreshLock.Dispose();
            _disposed = true;
        }
    }
}
