using System.Threading;
using System.Threading.Tasks;

namespace Shared.App.Identity;

public interface IIdentitySessionService
{
    /// <summary>
    /// Verifies the user session. Returns null when the user is not found or not logged in.
    /// </summary>
    Task<IdentityUserResult?> ValidateSessionAsync(string externalSubject, CancellationToken ct = default);
}

public sealed class IdentityUserResult
{
    public string ExternalSubject { get; init; } = null!;
    public string Email { get; init; } = null!;
    public string DisplayName { get; init; } = null!;
    public bool IsLoggedIn { get; init; }
}

public sealed class IdentitySessionService : IIdentitySessionService
{
    public Task<IdentityUserResult?> ValidateSessionAsync(string externalSubject, CancellationToken ct = default)
    {
        return Task.FromResult<IdentityUserResult?>(null);
    }
}
