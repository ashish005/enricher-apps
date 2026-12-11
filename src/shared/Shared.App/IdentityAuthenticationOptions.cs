namespace Shared.App;

public sealed class IdentityAuthenticationOptions
{
    public const string SectionName = "IdentityAuthentication";
    public required string Authority { get; init; }
    public required string Audience { get; init; }
}
