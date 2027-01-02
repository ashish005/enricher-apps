using System.Net.Http;
using Microsoft.Extensions.Options;

namespace Shared.Infra.Http;

public interface IAccessTokenProvider
{
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
}
public sealed class IdentityTokenProvider : ClientCredentialsTokenProvider, IAccessTokenProvider
{
    public IdentityTokenProvider(IHttpClientFactory httpClientFactory, IOptions<TokenAuthenticationOptions> options) : base(httpClientFactory, options) { }
    public new Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default) => base.GetAccessTokenAsync(cancellationToken);
}