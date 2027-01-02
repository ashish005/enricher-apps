namespace Shared.Infra.Http;

public sealed class TokenAuthenticationOptions
{
    public const string SectionName = "TokenAuthentication";
    public required string Authority { get; init; }
    public required string ClientId { get; init; }
    public required string ClientSecret { get; init; }
    public required string Scope { get; init; }
    public int RefreshBeforeExpirySeconds { get; init; } = 300;
}
