namespace Shared.Infra.Providers;

public enum ProviderType { Payment, Notification, Accounting, Identity }

public enum SourceOfTruth { Local, External, Hybrid }

public interface IProvider
{
    ProviderType Type { get; }
    string Name { get; }
    bool IsConfigured { get; }
}

public record PaymentRequest(string Operation, string Reference, decimal Amount, string Currency, string PaymentMode, string Description, string? ExternalReference = null);
public record PaymentResult(bool Success, string? ExternalReference = null, string? Status = null, string? Error = null);
public record NotificationRequest(string Channel, string Recipient, string Title, string Body, Dictionary<string, string>? TemplateData = null);
public record NotificationResult(bool Success, string? ExternalReference = null, string? Error = null);
public record AccountingLine(string AccountRef, decimal Debit, decimal Credit);
public record AccountingRequest(string Operation, string Description, decimal Amount, string Currency, string? ExternalAccountRef = null, IEnumerable<AccountingLine>? Lines = null, string? ExternalReference = null);
public record AccountingResult(bool Success, string? ExternalDocumentId = null, string? Status = null, string? Error = null);
public record IdentityRequest(string Operation, string ExternalSubject, string? Email = null, string? FullName = null, string? ExternalAccountRef = null);
public record IdentityResult(bool Success, string? ExternalSubject = null, string? Error = null);

public interface IPaymentProvider : IProvider
{
    Task<PaymentResult> InitiateAsync(PaymentRequest request, CancellationToken ct);
    Task<PaymentResult> GetStatusAsync(string externalReference, CancellationToken ct);
    Task<PaymentResult> RefundAsync(string externalReference, decimal amount, CancellationToken ct);
}

public interface INotificationProvider : IProvider
{
    Task<NotificationResult> SendAsync(NotificationRequest request, CancellationToken ct);
}

public interface IAccountingProvider : IProvider
{
    Task<AccountingResult> PostAsync(AccountingRequest request, CancellationToken ct);
    Task<AccountingResult> GetAsync(string externalDocumentId, CancellationToken ct);
}

public interface IIdentityProvider : IProvider
{
    Task<IdentityResult> ProvisionAsync(IdentityRequest request, CancellationToken ct);
    Task<IdentityResult> UpdateAsync(IdentityRequest request, CancellationToken ct);
    Task<IdentityResult> DeactivateAsync(string externalSubject, CancellationToken ct);
}
