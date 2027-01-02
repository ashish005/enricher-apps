using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;

namespace Shared.Infra.Http.Handlers;

/// <summary>
/// Delegating handler that injects a cached OAuth 2.0 client-credentials bearer token
/// into outgoing requests, unless the caller already supplied an Authorization header.
/// The token provider is resolved by key from <see cref="IAccessTokenProvider"/> keyed
/// services, so different downstream APIs can use different OAuth providers.
/// </summary>
public sealed class BearerTokenHandler(IServiceProvider serviceProvider, string tokenAuthSection) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            var provider = serviceProvider.GetRequiredKeyedService<IAccessTokenProvider>(tokenAuthSection);
            var accessToken = await provider.GetAccessTokenAsync(cancellationToken).ConfigureAwait(false);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
