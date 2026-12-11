namespace Shared.Core.Domains;

/// <summary>
/// A request broke a business rule. Unlike other exceptions, its message is written for end users
/// and is returned to the client as-is, so never put internal details in it.
/// </summary>
/// <param name="statusCode">HTTP status for the API; 422 unless the rule is about payment (402) or access (403).</param>
public sealed class BusinessRuleException(string code, string message, int statusCode = 422) : InvalidOperationException(message)
{
    public string Code { get; } = code;
    public int StatusCode { get; } = statusCode;
}
