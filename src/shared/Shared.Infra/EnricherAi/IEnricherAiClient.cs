namespace Shared.Infra.EnricherAi;

/// <summary>Tenant reference synced from enricher-ai-extension.</summary>
public sealed record TenantRef(Guid Id, string? Name);

/// <summary>Branch reference synced from enricher-ai-extension (Phase 3.2).</summary>
public sealed record BranchRef(Guid Id, Guid? OrgId, string? Name, string? CountryCode, string? TimeZoneId);

/// <summary>Identity context resolved by external subject (hybrid fallback, Phase 1).</summary>
public sealed record IdentityContextDto(
    Guid OrgId,
    Guid? OrgBranchId,
    string? CountryCode,
    string? Email,
    string? DisplayName,
    IReadOnlySet<Guid> RoleIds,
    IReadOnlySet<string> Permissions);

/// <summary>Payment execution request. IdempotencyKey = originating tms record id.</summary>
public sealed record PaymentRequestDto(
    string IdempotencyKey,
    decimal Amount,
    string? CurrencyCode,
    int PaymentMethod,
    string? PartyRef,
    string? Description);

/// <summary>Polled payment confirmation from enricher-ai-extension.</summary>
public sealed record PaymentStatusDto(string? ExternalPaymentRef, string? Status, decimal? ConfirmedAmount);

/// <summary>Accounting voucher request posted after every confirmed/recorded payment.</summary>
public sealed record VoucherRequestDto(
    string IdempotencyKey,
    decimal Amount,
    string? CurrencyCode,
    int PaymentMethod,
    string? ExternalPaymentRef,
    string? Description);

/// <summary>Finance document request (invoice/receivable) in enricher-ai-extension.</summary>
public sealed record FinanceDocumentRequestDto(
    string IdempotencyKey,
    string Kind,
    decimal Amount,
    string? CurrencyCode,
    string? PartyRef,
    string? Description);

/// <summary>Account provisioning request for staff-captured fleet accounts (Phase 6c).</summary>
public sealed record AccountProvisionRequestDto(
    string IdempotencyKey,
    string Email,
    string? MobileNo,
    string? DisplayName,
    string? Role);

/// <summary>Provisioning result carrying the enricher-ai-extension user id/subject.</summary>
public sealed record AccountProvisionResultDto(string? ExternalUserId, string? ExternalSubject);

/// <summary>
/// Single integration point to enricher-ai-extension (system of record for identity,
/// finance, accounting). All methods degrade gracefully: when
/// <c>EnricherAi__BaseUrl</c> is unset or a call fails they return null/empty so
/// polling workers retry later and the identity fallback fails closed.
/// Endpoint shapes follow ai-ext conventions and were route-verified in Phase 0.3
/// (Tenant/Branch GETs); payment/voucher/account endpoints are conventions to
/// re-verify against the deployed ai-extension build.
/// </summary>
public interface IEnricherAiClient
{
    Task<IdentityContextDto?> GetIdentityContextAsync(string externalSubject, CancellationToken ct = default);
    Task<IReadOnlyList<TenantRef>> GetTenantsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<BranchRef>> GetBranchesAsync(CancellationToken ct = default);

    /// <summary>Single branch by external id (tenant-mapping fetch on first encounter); list-fallback when the single endpoint is unavailable.</summary>
    Task<BranchRef?> GetBranchAsync(Guid branchId, CancellationToken ct = default);
    Task<PaymentStatusDto?> CreatePaymentRequestAsync(PaymentRequestDto request, CancellationToken ct = default);
    Task<PaymentStatusDto?> GetPaymentStatusAsync(string idempotencyKey, CancellationToken ct = default);
    Task<string?> CreateVoucherAsync(VoucherRequestDto request, CancellationToken ct = default);
    Task<string?> CreateFinanceDocumentAsync(FinanceDocumentRequestDto request, CancellationToken ct = default);
    Task<AccountProvisionResultDto?> ProvisionAccountAsync(AccountProvisionRequestDto request, CancellationToken ct = default);
}
