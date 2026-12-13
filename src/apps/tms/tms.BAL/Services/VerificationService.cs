using Microsoft.EntityFrameworkCore;
using Shared.Infra;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using Tms.Infra.Persistence;

namespace Tms.BAL.Services;

/// <summary>
/// Rider identity verification (Phase 6.2/6e.1): staff verify/reject each document;
/// <c>AllDocumentsVerified</c> is recomputed from required DocumentType rows for the
/// rider's country (CountryCode null = applies everywhere). Activation reads the
/// recomputed state — clients never set it directly.
/// </summary>
public interface IVerificationService
{
    Task<RenterIdentityVerification?> GetForRiderAsync(Guid riderId, CancellationToken ct = default);
    Task<List<VerificationDocument>> ListDocumentsAsync(Guid riderId, CancellationToken ct = default);
    Task<VerificationDocument> VerifyDocumentAsync(int documentId, CancellationToken ct = default);
    Task<VerificationDocument> RejectDocumentAsync(int documentId, string reason, CancellationToken ct = default);
    Task<RenterIdentityVerification> SetBackgroundCheckAsync(Guid riderId, bool done, CancellationToken ct = default);
}

public sealed class VerificationService(AppDbContext db, ITenantContext tenant, INotificationService notifications)
    : IVerificationService
{
    public async Task<RenterIdentityVerification?> GetForRiderAsync(Guid riderId, CancellationToken ct = default)
        => await db.RenterIdentityVerifications.AsNoTracking()
            .Include(v => v.Documents)
            .FirstOrDefaultAsync(v => v.RenterId == riderId, ct);

    public async Task<List<VerificationDocument>> ListDocumentsAsync(Guid riderId, CancellationToken ct = default)
        => await db.VerificationDocuments.AsNoTracking()
            .Where(d => d.RenterId == riderId)
            .OrderByDescending(d => d.Id)
            .ToListAsync(ct);

    public async Task<VerificationDocument> VerifyDocumentAsync(int documentId, CancellationToken ct = default)
    {
        var document = await LoadDocumentAsync(documentId, ct);
        document.Status = DocumentStatus.Verified;
        document.VerifiedBy = tenant.ExternalSubject;
        document.VerifiedAt = DateTimeOffset.UtcNow;
        document.RejectionReason = null;
        await db.SaveChangesAsync(ct);
        await RecomputeAsync(document, ct);
        return document;
    }

    public async Task<VerificationDocument> RejectDocumentAsync(int documentId, string reason, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new InvalidOperationException("Rejection reason is required.");
        var document = await LoadDocumentAsync(documentId, ct);
        document.Status = DocumentStatus.Rejected;
        document.RejectionReason = reason;
        document.VerifiedBy = tenant.ExternalSubject;
        document.VerifiedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        await RecomputeAsync(document, ct);

        var rider = await db.Riders.AsNoTracking().FirstOrDefaultAsync(r => r.Id == document.RenterId, ct);
        if (rider is not null)
        {
            var branchId = await ResolveRiderBranchAsync(rider, ct);
            if (branchId is not null)
                await notifications.CreateAsync(rider.OrgUnitId, branchId.Value, RecipientKind.Rider,
                    rider.Id.ToString(), NotificationType.General,
                    "Document rejected", $"A verification document was rejected: {reason}", ct);
        }
        return document;
    }

    public async Task<RenterIdentityVerification> SetBackgroundCheckAsync(Guid riderId, bool done, CancellationToken ct = default)
    {
        var verification = await GetOrCreateAsync(riderId, ct);
        verification.BackgroundCheckDone = done;
        await db.SaveChangesAsync(ct);
        return verification;
    }

    private async Task RecomputeAsync(VerificationDocument document, CancellationToken ct)
    {
        var verification = await GetOrCreateAsync(document.RenterId, ct);
        var countryCode = verification.CountryCode ?? await ResolveRiderCountryCodeAsync(document.RenterId, ct);

        var requiredTypeIds = await db.DocumentTypes.AsNoTracking()
            .Where(t => t.IsActive && !t.IsDeleted && t.IsRequired
                && (t.CountryCode == null || countryCode == null || t.CountryCode == countryCode))
            .Select(t => t.Id)
            .ToListAsync(ct);
        var verifiedDocs = await db.VerificationDocuments.AsNoTracking()
            .Where(d => d.RenterId == document.RenterId && d.Status == DocumentStatus.Verified)
            .ToListAsync(ct);
        var verifiedTypeIds = verifiedDocs.Select(d => d.DocumentTypeId).ToHashSet();

        verification.AllDocumentsVerified = requiredTypeIds.Count > 0
            && requiredTypeIds.All(id => verifiedTypeIds.Contains(id));
        if (verification.AllDocumentsVerified)
        {
            verification.Status = IdentityVerificationStatus.Verified;
            verification.CompletedAt ??= DateTimeOffset.UtcNow;
            var expiries = verifiedDocs
                .Where(d => requiredTypeIds.Contains(d.DocumentTypeId) && d.ExpiresAt is not null)
                .Select(d => d.ExpiresAt!.Value)
                .ToList();
            verification.ExpiresAt = expiries.Count == requiredTypeIds.Count ? expiries.Min() : verification.ExpiresAt;
        }
        else if (verification.Status == IdentityVerificationStatus.Verified)
        {
            verification.Status = IdentityVerificationStatus.Pending;
            verification.CompletedAt = null;
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task<RenterIdentityVerification> GetOrCreateAsync(Guid riderId, CancellationToken ct)
    {
        var verification = await db.RenterIdentityVerifications
            .FirstOrDefaultAsync(v => v.RenterId == riderId, ct);
        if (verification is not null) return verification;

        var rider = await db.Riders.AsNoTracking().FirstOrDefaultAsync(r => r.Id == riderId, ct)
            ?? throw new InvalidOperationException($"Rider {riderId} not found.");
        verification = new RenterIdentityVerification
        {
            OrgUnitId = rider.OrgUnitId,
            RenterId = riderId,
            Status = IdentityVerificationStatus.Pending,
            CountryCode = await ResolveRiderCountryCodeAsync(riderId, ct),
        };
        db.RenterIdentityVerifications.Add(verification);
        await db.SaveChangesAsync(ct);
        return verification;
    }

    private async Task<VerificationDocument> LoadDocumentAsync(int documentId, CancellationToken ct)
        => await db.VerificationDocuments.FirstOrDefaultAsync(d => d.Id == documentId, ct)
           ?? throw new InvalidOperationException($"Verification document {documentId} not found.");

    private async Task<string?> ResolveRiderCountryCodeAsync(Guid riderId, CancellationToken ct)
    {
        if (tenant.CountryId is { } countryId)
        {
            var code = await db.Countries.AsNoTracking().Where(c => c.Id == countryId).Select(c => c.Code).FirstOrDefaultAsync(ct);
            if (code is not null) return code;
        }
        return null;
    }

    private async Task<Guid?> ResolveRiderBranchAsync(TMS.DomainEntities.Rider rider, CancellationToken ct)
    {
        if (tenant.OrgBranchId is { } b && b != Guid.Empty) return b;
        return await db.ServiceLocations.AsNoTracking()
            .Where(l => l.OrgUnitId == rider.OrgUnitId)
            .Select(l => (Guid?)l.OrgBranchId)
            .FirstOrDefaultAsync(ct);
    }
}
