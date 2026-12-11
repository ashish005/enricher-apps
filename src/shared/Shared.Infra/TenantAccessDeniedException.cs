namespace Shared.Infra;

public class AppSecurityException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }
    public AppSecurityException(string errorCode, string message, int statusCode = 403): base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

public static class SecurityErrors
{
    public static AppSecurityException TenantContextReInitialized() => new("TENANT_CONTEXT_EXISTED", "Tenant context has already been initialized.");
    public static AppSecurityException TenantContextNotInitialized() => new("TENANT_CONTEXT_REQUIRED", "A valid tenant context is required.");

    public static AppSecurityException TenantAccessDenied() => new("TENANT_ACCESS_DENIED", "You do not have access to the requested tenant.");

    public static AppSecurityException InvalidTenant() => new("INVALID_TENANT", "The requested tenant is invalid or inactive.");
    public static AppSecurityException InvalidBranch() => new("INVALID_BRANCH", "The requested branch is invalid or inactive.");

    public static AppSecurityException UserNotFound() => new("USER_NOT_FOUND", "The application user could not be found.");

    public static AppSecurityException UserInactive() => new("USER_INACTIVE", "The application user is inactive.");

    public static AppSecurityException InvalidMembershipRoles() => new("INVALID_MEMBERSHIP", "User does not have an active role for the requested tenant.");

    public static AppSecurityException PermissionDenied(string permission) => new("PERMISSION_DENIED", $"Permission '{permission}' is required.");
    public static AppSecurityException InvalidSystemUser() => new("INVALID_SYSTEM_USER", "System messages must not contain a human UserId.");

    public static AppSecurityException InvalidMessage() => new( "INVALID_MESSAGE", "The message security context is invalid.");
}
