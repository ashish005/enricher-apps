namespace Shared.Infra.Providers;

public sealed class NullPaymentProvider : IPaymentProvider
{
    public ProviderType Type => ProviderType.Payment;
    public string Name => "null";
    public bool IsConfigured => false;

    public Task<PaymentResult> InitiateAsync(PaymentRequest request, CancellationToken ct) => Task.FromResult(new PaymentResult(false, Error: "Payment provider not configured."));
    public Task<PaymentResult> GetStatusAsync(string externalReference, CancellationToken ct) => Task.FromResult(new PaymentResult(false, Error: "Payment provider not configured."));
    public Task<PaymentResult> RefundAsync(string externalReference, decimal amount, CancellationToken ct) => Task.FromResult(new PaymentResult(false, Error: "Payment provider not configured."));
}

public sealed class NullNotificationProvider : INotificationProvider
{
    public ProviderType Type => ProviderType.Notification;
    public string Name => "null";
    public bool IsConfigured => false;

    public Task<NotificationResult> SendAsync(NotificationRequest request, CancellationToken ct) => Task.FromResult(new NotificationResult(false, Error: "Notification provider not configured."));
}

public sealed class NullAccountingProvider : IAccountingProvider
{
    public ProviderType Type => ProviderType.Accounting;
    public string Name => "null";
    public bool IsConfigured => false;

    public Task<AccountingResult> PostAsync(AccountingRequest request, CancellationToken ct) => Task.FromResult(new AccountingResult(false, Error: "Accounting provider not configured."));
    public Task<AccountingResult> GetAsync(string externalDocumentId, CancellationToken ct) => Task.FromResult(new AccountingResult(false, Error: "Accounting provider not configured."));
}

public sealed class NullIdentityProvider : IIdentityProvider
{
    public ProviderType Type => ProviderType.Identity;
    public string Name => "null";
    public bool IsConfigured => false;

    public Task<IdentityResult> ProvisionAsync(IdentityRequest request, CancellationToken ct) => Task.FromResult(new IdentityResult(false, Error: "Identity provider not configured."));
    public Task<IdentityResult> UpdateAsync(IdentityRequest request, CancellationToken ct) => Task.FromResult(new IdentityResult(false, Error: "Identity provider not configured."));
    public Task<IdentityResult> DeactivateAsync(string externalSubject, CancellationToken ct) => Task.FromResult(new IdentityResult(false, Error: "Identity provider not configured."));
}
