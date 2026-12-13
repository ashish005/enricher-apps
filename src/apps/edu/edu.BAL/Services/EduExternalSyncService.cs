using Edu.Infra.Persistence;
using IMS.CoreEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core.Enums;
using Shared.Infra.EnricherAi;

namespace Edu.BAL.Services;

/// <summary>
/// Push-only consistency sync to enricher-ai-extension (system of record for user
/// management, accounts and accounting — never replicated in edu):
/// students/employees captured in edu are provisioned as ai-ext accounts with stable
/// per-entity idempotency keys and the returned subject/reference is stamped back;
/// fee challans are pushed as finance documents (invoices) and challan receipts as
/// accounting vouchers. Failures leave the external refs null and retry next cycle —
/// no partial state. Worker runs under system-for-tenant context, so every query
/// scopes explicitly by OrgUnitId.
/// </summary>
public interface IEduExternalSyncService
{
    Task SyncOrgAsync(Guid orgUnitId, CancellationToken ct = default);
}

public sealed class EduExternalSyncService(
    AppDbContext db, IEnricherAiClient aiClient, ILogger<EduExternalSyncService> logger) : IEduExternalSyncService
{
    public async Task SyncOrgAsync(Guid orgUnitId, CancellationToken ct = default)
    {
        await SyncStudentsAsync(orgUnitId, ct);
        await SyncEmployeesAsync(orgUnitId, ct);
        await SyncChallanDocumentsAsync(orgUnitId, ct);
        await SyncReceiptVouchersAsync(orgUnitId, ct);
    }

    private async Task SyncStudentsAsync(Guid orgUnitId, CancellationToken ct)
    {
        var students = await db.Students
            .Where(s => s.OrgUnitId == orgUnitId && s.ExternalSubject == null && s.IsActive && !s.IsDeleted)
            .ToListAsync(ct);
        foreach (var student in students)
        {
            try
            {
                var result = await aiClient.ProvisionAccountAsync(new AccountProvisionRequestDto(
                    $"edu-student-{student.Id:N}", student.Email, student.Phone, student.Name, "Student"), ct);
                var subject = result?.ExternalSubject ?? result?.ExternalUserId;
                if (subject is null) continue;
                student.ExternalSubject = subject;
                student.ExternalAccountRef ??= result!.ExternalUserId;
                await db.SaveChangesAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Student account sync failed for {StudentId}; will retry", student.Id);
            }
        }
    }

    private async Task SyncEmployeesAsync(Guid orgUnitId, CancellationToken ct)
    {
        var employees = await db.Employees
            .Where(e => e.OrgUnitId == orgUnitId && e.ExternalSubject == null && e.EmailId != null && e.IsActive && !e.IsDeleted)
            .ToListAsync(ct);
        foreach (var employee in employees)
        {
            try
            {
                var result = await aiClient.ProvisionAccountAsync(new AccountProvisionRequestDto(
                    $"edu-employee-{employee.Id:N}", employee.EmailId!, employee.MobileNo, employee.Name, "Employee"), ct);
                var subject = result?.ExternalSubject ?? result?.ExternalUserId;
                if (subject is null) continue;
                employee.ExternalSubject = subject;
                employee.ExternalAccountRef ??= result!.ExternalUserId;
                await db.SaveChangesAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Employee account sync failed for {EmployeeId}; will retry", employee.Id);
            }
        }
    }

    private async Task SyncChallanDocumentsAsync(Guid orgUnitId, CancellationToken ct)
    {
        var challans = await db.FeeChallans
            .Include(c => c.StudentBatch).ThenInclude(b => b.Student)
            .Where(c => c.OrgUnitId == orgUnitId && c.ExternalVoucherRef == null && c.TotalFee > 0 && !c.IsDeleted)
            .ToListAsync(ct);
        foreach (var challan in challans)
        {
            try
            {
                var voucherRef = await aiClient.CreateFinanceDocumentAsync(new FinanceDocumentRequestDto(
                    $"edu-challan-{challan.Id}", "Invoice", challan.TotalFee, null,
                    challan.StudentBatch?.Student?.ExternalSubject, $"Fee challan {challan.ChallanNo}"), ct);
                if (voucherRef is null) continue;
                challan.ExternalVoucherRef = voucherRef;
                await db.SaveChangesAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Challan finance-document sync failed for challan {ChallanId}; will retry", challan.Id);
            }
        }
    }

    private async Task SyncReceiptVouchersAsync(Guid orgUnitId, CancellationToken ct)
    {
        var receipts = await db.FeeChallanReceipts
            .Where(r => r.OrgUnitId == orgUnitId && r.ExternalVoucherRef == null && r.Paid > 0 && !r.IsDeleted)
            .ToListAsync(ct);
        foreach (var receipt in receipts)
        {
            try
            {
                var voucherRef = await aiClient.CreateVoucherAsync(new VoucherRequestDto(
                    $"edu-receipt-{receipt.Id}", receipt.Paid!.Value, null,
                    (int)PaymentMethod.Online, null, $"Fee challan receipt {receipt.Id}"), ct);
                if (voucherRef is null) continue;
                receipt.ExternalVoucherRef = voucherRef;
                await db.SaveChangesAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Receipt voucher sync failed for receipt {ReceiptId}; will retry", receipt.Id);
            }
        }
    }
}
