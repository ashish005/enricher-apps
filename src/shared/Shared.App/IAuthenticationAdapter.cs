using System.Security;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
namespace Shared.App;
public sealed record ExternalIdentity(string Issuer, string Subject, string? Email, string? UserName);

public interface IAuthenticationAdapter
{
    ExternalIdentity GetRequiredIdentity();
}

public sealed class AuthenticationAdapter(IHttpContextAccessor httpContextAccessor) : IAuthenticationAdapter
{
    public ExternalIdentity GetRequiredIdentity()
    {
        var httpContext = httpContextAccessor.HttpContext ?? throw new SecurityException("HTTP context is unavailable.");

        var principal = httpContext.User ?? throw new SecurityException("HTTP user context is unavailable.");

        if (principal.Identity?.IsAuthenticated != true)
        {
            throw new SecurityException("User is not authenticated.");
        }

        var issuer = principal.FindFirst("iss")?.Value ?? throw new SecurityException("Identity issuer claim is missing.");

        var subject = GetRequiredClaim(principal, "sub");

        var email = GetOptionalClaim(principal, "email");

        var userName = GetOptionalClaim(principal, "userName") ?? GetOptionalClaim(principal, ClaimTypes.Name);

        return new ExternalIdentity(issuer, subject, email, userName);
    }

    private static string GetRequiredClaim(ClaimsPrincipal principal, string claimType)
    {
        var values = principal
            .FindAll(claimType)
            .Select(x => x.Value)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (values.Length == 0)
        {
            throw new SecurityException($"Authenticated token is missing required claim '{claimType}'.");
        }

        if (values.Length > 1)
        {
            throw new SecurityException($"Authenticated token contains multiple '{claimType}' claims.");
        }

        return values[0];
    }

    private static string? GetOptionalClaim(ClaimsPrincipal principal, string claimType)
    {
        var values = principal
            .FindAll(claimType)
            .Select(x => x.Value)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (values.Length > 1)
        {
            throw new SecurityException($"Authenticated token contains multiple '{claimType}' claims.");
        }

        return values.SingleOrDefault();
    }
}
