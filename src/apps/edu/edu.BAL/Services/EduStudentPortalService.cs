using Edu.CoreEntities;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Edu.BAL.Services;

public interface IEduStudentPortalService
{
    Task<object> GetMeAsync(CancellationToken ct = default);
    Task<object> GetChallansAsync(CancellationToken ct = default);
    Task<object> GetChallanAsync(int id, CancellationToken ct = default);
    Task<object> GetReceiptsAsync(CancellationToken ct = default);
    Task<object> GetFeeSchedulesAsync(CancellationToken ct = default);
    Task<object> GetFeeRemindersAsync(CancellationToken ct = default);
    Task<object> GetTransportAsync(CancellationToken ct = default);
    Task<object> GetAcademicsAsync(CancellationToken ct = default);
    Task<object> GetNoticesAsync(CancellationToken ct = default);
    Task<object> CreateReceiptAsync(int challanId, CreateReceiptRequest request, CancellationToken ct = default);
}

public sealed record CreateReceiptRequest(decimal Amount, string Mode, string Reference, DateTimeOffset? PaidAt = null);

public sealed class EduStudentPortalService(IAppDbContext db) : IEduStudentPortalService
{
    public async Task<object> GetMeAsync(CancellationToken ct = default)
    {
        var student = await db.Set<Student>()
            .AsNoTracking()
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.OrgClass)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.ClassSection)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.Course)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.CourseSection)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.OrgBatch)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.FeePlan)
            .FirstOrDefaultAsync(ct);

        if (student is null)
        {
            return new { error = "Student not found" };
        }

        return new
        {
            id = student.Id,
            name = student.Name,
            registrationNo = student.RegistrationNo,
            externalSubject = student.ExternalSubject,
            enrollment = student.StudentBatch.Select(sb => new
            {
                id = sb.Id,
                applicationFormNo = sb.ApplicationFormNo,
                rollNo = sb.RollNo,
                enrollmentDate = sb.EnrollmentDate,
                feePlanId = sb.FeePlanId,
                feeConcessionTypeId = sb.FeeConcessionTypeId,
                @class = new { id = sb.OrgClassId, name = sb.OrgClass?.Name },
                section = new { id = sb.ClassSectionId, name = sb.ClassSection?.Name },
                course = new { id = sb.CourseId, name = sb.Course?.Name },
                batch = new { id = sb.OrgBatchId, name = sb.OrgBatch?.Name }
            })
        };
    }

    public async Task<object> GetChallansAsync(CancellationToken ct = default)
    {
        var challans = await db.Set<FeeChallan>()
            .AsNoTracking()
            .Include(c => c.StudentBatch)
            .ThenInclude(sb => sb.Student)
            .Include(c => c.Details)
            .Include(c => c.ChallanReceipts)
            .ToListAsync(ct);

        return challans.Select(c => new
        {
            id = c.Id,
            challanNo = c.ChallanNo,
            studentBatchId = c.StudentBatchId,
            dueDate = c.DueDate,
            totalFee = c.TotalFee,
            paid = c.Paid(),
            balance = c.TotalFee - c.Paid(),
            status = GetChallanStatus(c),
            overdueDays = GetOverdueDays(c),
            externalVoucherRef = c.ExternalVoucherRef
        });
    }

    public async Task<object> GetChallanAsync(int id, CancellationToken ct = default)
    {
        var challan = await db.Set<FeeChallan>()
            .AsNoTracking()
            .Include(c => c.StudentBatch)
            .ThenInclude(sb => sb.Student)
            .Include(c => c.Details)
            .ThenInclude(d => d.FeeStructure)
            .ThenInclude(fs => fs.FeeType)
            .Include(c => c.ChallanReceipts)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (challan is null)
        {
            return new { error = "Challan not found" };
        }

        return new
        {
            id = challan.Id,
            challanNo = challan.ChallanNo,
            studentBatchId = challan.StudentBatchId,
            dueDate = challan.DueDate,
            totalFee = challan.TotalFee,
            paid = challan.Paid(),
            balance = challan.TotalFee - challan.Paid(),
            status = GetChallanStatus(challan),
            overdueDays = GetOverdueDays(challan),
            externalVoucherRef = challan.ExternalVoucherRef,
            details = challan.Details.Select(d => new
            {
                id = d.Id,
                feeStructureId = d.FeeStructureId,
                feeTypeName = d.FeeStructure?.FeeType?.Name,
                amount = d.Amount,
                taxAmount = d.TaxAmount,
                concession = d.Concession,
                paid = d.Paid,
                schDate = d.SchDate
            }),
            receipts = challan.ChallanReceipts.Select(r => new
            {
                id = r.Id,
                dueAmount = r.DueAmount,
                paid = r.Paid,
                paidAt = r.PaidAt,
                externalVoucherRef = r.ExternalVoucherRef
            })
        };
    }

    public async Task<object> GetReceiptsAsync(CancellationToken ct = default)
    {
        var receipts = await db.Set<FeeChallanReceipt>()
            .AsNoTracking()
            .Include(r => r.FeeChallan)
            .ThenInclude(c => c.StudentBatch)
            .ThenInclude(sb => sb.Student)
            .ToListAsync(ct);

        return receipts.Select(r => new
        {
            id = r.Id,
            challanNo = r.FeeChallan?.ChallanNo,
            dueAmount = r.DueAmount,
            paid = r.Paid,
            paidAt = r.PaidAt,
            externalVoucherRef = r.ExternalVoucherRef
        });
    }

    public async Task<object> GetFeeSchedulesAsync(CancellationToken ct = default)
    {
        var schedules = await db.Set<FeeStructureSchedule>()
            .AsNoTracking()
            .Include(s => s.FeePlan)
            .Include(s => s.FeeStructure)
            .ThenInclude(fs => fs.FeeType)
            .ToListAsync(ct);

        return schedules.Select(s => new
        {
            id = s.Id,
            feePlanId = s.FeePlanId,
            feeStructureId = s.FeeStructureId,
            feeTypeName = s.FeeStructure?.FeeType?.Name,
            amount = s.Amount,
            taxAmount = s.TaxAmount,
            schDate = s.SchDate
        });
    }

    public async Task<object> GetFeeRemindersAsync(CancellationToken ct = default)
    {
        var reminders = await db.Set<FeeReminder>()
            .AsNoTracking()
            .ToListAsync(ct);

        return reminders.Select(r => new
        {
            id = r.Id,
            dueDate = r.DueDate,
            afterDueDate = r.AfterDueDate,
            firstRemainder = r.FirstRemainder,
            secondRemainder = r.SecondRemainder
        });
    }

    public async Task<object> GetTransportAsync(CancellationToken ct = default)
    {
        var transportUsers = await db.Set<TransportUser>()
            .AsNoTracking()
            .Include(tu => tu.Vechile)
            .ToListAsync(ct);

        return transportUsers.Select(tu => new
        {
            id = tu.Id,
            externalSubject = tu.ExternalSubject,
            vehicle = new
            {
                id = tu.VechileId,
                name = tu.Vechile?.Name,
                no = tu.Vechile?.No,
                insuranceDueOn = tu.Vechile?.InsuranceDueOn,
                roadTaxDueOn = tu.Vechile?.RoadTaxDueOn
            }
        });
    }

    public async Task<object> GetAcademicsAsync(CancellationToken ct = default)
    {
        var students = await db.Set<Student>()
            .AsNoTracking()
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.Course)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.OrgClass)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.ClassSection)
            .Include(s => s.StudentBatch)
            .ThenInclude(sb => sb.OrgBatch)
            .ToListAsync(ct);

        var result = new List<object>();
        foreach (var student in students)
        {
            foreach (var sb in student.StudentBatch)
            {
                var subjects = await db.Set<Subject>()
                    .AsNoTracking()
                    .Where(s => s.CourseSectionId == sb.CourseSectionId)
                    .ToListAsync(ct);

                result.Add(new
                {
                    studentId = student.Id,
                    studentName = student.Name,
                    registrationNo = student.RegistrationNo,
                    batch = new
                    {
                        id = sb.Id,
                        rollNo = sb.RollNo,
                        applicationFormNo = sb.ApplicationFormNo,
                        enrollmentDate = sb.EnrollmentDate,
                        feePlanId = sb.FeePlanId
                    },
                    @class = new { id = sb.OrgClassId, name = sb.OrgClass?.Name },
                    section = new { id = sb.ClassSectionId, name = sb.ClassSection?.Name },
                    course = new { id = sb.CourseId, name = sb.Course?.Name },
                    orgBatch = new { id = sb.OrgBatchId, name = sb.OrgBatch?.Name },
                    subjects = subjects.Select(s => new { id = s.Id, name = s.Name, code = s.Code })
                });
            }
        }

        return result;
    }

    public async Task<object> GetNoticesAsync(CancellationToken ct = default)
    {
        // Return all notices (PortalNotice entity doesn't exist yet, return empty for now)
        return new List<object>();
    }

    public async Task<object> CreateReceiptAsync(int challanId, CreateReceiptRequest request, CancellationToken ct = default)
    {
        var challan = await db.Set<FeeChallan>()
            .Include(c => c.ChallanReceipts)
            .FirstOrDefaultAsync(c => c.Id == challanId, ct);

        if (challan is null)
        {
            return new { error = "Challan not found" };
        }

        var currentPaid = challan.Paid();
        var balance = challan.TotalFee - currentPaid;

        if (request.Amount > balance)
        {
            return new { error = $"Payment amount {request.Amount} exceeds balance {balance}" };
        }

        var receipt = new FeeChallanReceipt
        {
            FeeChallanId = challanId,
            DueAmount = balance,
            Paid = request.Amount,
            PaidAt = request.PaidAt ?? DateTimeOffset.UtcNow,
            ExternalVoucherRef = request.Reference
        };

        db.Set<FeeChallanReceipt>().Add(receipt);
        await db.SaveChangesAsync(ct);

        return new
        {
            id = receipt.Id,
            challanId = challanId,
            amount = receipt.Paid,
            paidAt = receipt.PaidAt,
            reference = receipt.ExternalVoucherRef,
            newBalance = challan.TotalFee - challan.Paid()
        };
    }

    private static string GetChallanStatus(FeeChallan challan)
    {
        var paid = challan.Paid();
        var total = challan.TotalFee;
        if (paid >= total) return "Paid";
        if (paid > 0) return "Partially Paid";
        if (challan.DueDate < DateTime.UtcNow) return "Overdue";
        return "Open";
    }

    private static int GetOverdueDays(FeeChallan challan)
    {
        var now = DateTime.UtcNow;
        if (challan.DueDate < now && challan.Paid() < challan.TotalFee)
        {
            return (int)(now - challan.DueDate).TotalDays;
        }
        return 0;
    }
}
