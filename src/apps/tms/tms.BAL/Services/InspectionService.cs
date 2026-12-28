using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.Enums;

namespace TMS.BAL.Services;

public sealed record InspectionDetailInput(
    int InspectionHeadId, bool IsInspected, InspectionStatusEnum Status,
    bool RepairRequired, string? Remark = null, int? ScheduleId = null);

public sealed record CompleteInspectionRequest(
    List<InspectionDetailInput> Details, DateOnly? CertificateValidityFrom, DateOnly? CertificateValidityTill);

/// <summary>
/// Vehicle inspections (Phase 6d.1): the sweep worker generates missing Pending
/// schedules per active vehicle × fuel-applicable recurring head (certificate-anchored
/// due dates when a valid certification exists); staff complete inspections via API,
/// which stamps LastInspectionDate, creates VehicleCertification for completed
/// certificate heads, queues the next recurrence, and notifies on repair-required.
/// </summary>
public interface IInspectionService
{
    Task<VehicleInspection> CreateFromScheduleAsync(int scheduleId, CancellationToken ct = default);
    Task<VehicleInspection> CompleteAsync(int inspectionId, CompleteInspectionRequest request, CancellationToken ct = default);
    Task SweepAsync(OrgBranch branch, CancellationToken ct = default);
}

public sealed class InspectionService(
    IAppDbContext db, ITenantContext tenant, INotificationService notifications) : IInspectionService
{
    public async Task<VehicleInspection> CreateFromScheduleAsync(int scheduleId, CancellationToken ct = default)
    {
        var schedule = await db.Set<VehicleInspectionSchedule>().AsNoTracking().FirstOrDefaultAsync(s => s.Id == scheduleId, ct)
            ?? throw new InvalidOperationException($"Inspection schedule {scheduleId} not found.");

        var existingDetail = await db.Set<VehicleInspectionDetail>().AsNoTracking()
            .FirstOrDefaultAsync(d => d.InspectionScheduleId == scheduleId, ct);
        if (existingDetail is not null)
        {
            return await db.Set<VehicleInspection>().AsNoTracking().Include(i => i.Details)
                .FirstOrDefaultAsync(i => i.Id == existingDetail.InspectionId, ct)
                ?? throw new InvalidOperationException("Linked inspection missing.");
        }

        var inspection = new VehicleInspection
        {
            OrgUnitId = schedule.OrgUnitId,
            VehicleId = schedule.VehicleId,
            DueDate = schedule.DueDate,
            InspectionStatus = InspectionStatusEnum.Pending,
        };
        db.Set<VehicleInspection>().Add(inspection);
        await db.SaveChangesAsync(ct);

        db.Set<VehicleInspectionDetail>().Add(new VehicleInspectionDetail
        {
            OrgUnitId = schedule.OrgUnitId,
            InspectionId = inspection.Id,
            InspectionHeadId = schedule.InspectionHeadId,
            InspectionScheduleId = schedule.Id,
            IsInspected = false,
            InspectionStatus = InspectionStatusEnum.Pending,
        });
        await db.SaveChangesAsync(ct);
        return inspection;
    }

    public async Task<VehicleInspection> CompleteAsync(int inspectionId, CompleteInspectionRequest request, CancellationToken ct = default)
    {
        var inspection = await db.Set<VehicleInspection>().Include(i => i.Details).FirstOrDefaultAsync(i => i.Id == inspectionId, ct)
            ?? throw new InvalidOperationException($"Inspection {inspectionId} not found.");
        if (inspection.InspectionStatus is InspectionStatusEnum.Completed or InspectionStatusEnum.Failed)
            throw new InvalidOperationException($"Inspection {inspectionId} is already {inspection.InspectionStatus}.");

        var vehicle = await db.Set<Vehicle>().FirstOrDefaultAsync(v => v.Id == inspection.VehicleId, ct)
            ?? throw new InvalidOperationException($"Vehicle {inspection.VehicleId} not found.");

        var repairRequired = false;
        foreach (var input in request.Details)
        {
            var head = await db.Set<VehicleInspectionHead>().AsNoTracking().FirstOrDefaultAsync(h => h.Id == input.InspectionHeadId, ct)
                ?? throw new InvalidOperationException($"Inspection head {input.InspectionHeadId} not found.");

            var detail = inspection.Details.FirstOrDefault(d => d.InspectionHeadId == input.InspectionHeadId);
            if (detail is null)
            {
                detail = new VehicleInspectionDetail
                {
                    OrgUnitId = inspection.OrgUnitId,
                    InspectionId = inspection.Id,
                    InspectionHeadId = input.InspectionHeadId,
                };
                inspection.Details.Add(detail);
            }

            detail.IsInspected = input.IsInspected;
            detail.InspectionStatus = input.Status;
            detail.IsRepairRequired = input.RepairRequired;
            detail.Remark = input.Remark;
            detail.InspectionScheduleId ??= input.ScheduleId;
            repairRequired |= input.RepairRequired && input.IsInspected;

            var headCompleted = input.IsInspected && input.Status != InspectionStatusEnum.Failed;
            if (headCompleted && head.CertificateRequired)
            {
                if (head.CertificateTypeId is null)
                    throw new InvalidOperationException($"Head '{head.Name}' requires a certificate but has no CertificateTypeId.");
                if (request.CertificateValidityFrom is null || request.CertificateValidityTill is null)
                    throw new InvalidOperationException($"Validity from/till is required to complete certificate head '{head.Name}'.");
                db.Set<VehicleCertification>().Add(new VehicleCertification
                {
                    OrgUnitId = inspection.OrgUnitId,
                    VehicleId = vehicle.Id,
                    CertificateTypeId = head.CertificateTypeId.Value,
                    ValidityFrom = request.CertificateValidityFrom.Value,
                    ValidityTill = request.CertificateValidityTill.Value,
                });
            }
        }

        await db.SaveChangesAsync(ct);

        var allDetails = await db.Set<VehicleInspectionDetail>().AsNoTracking()
            .Where(d => d.InspectionId == inspection.Id).ToListAsync(ct);
        var anyFailed = allDetails.Any(d => d.InspectionStatus == InspectionStatusEnum.Failed);
        var allInspected = allDetails.Count > 0 && allDetails.All(d => d.IsInspected);
        inspection.InspectionStatus = anyFailed
            ? InspectionStatusEnum.Failed
            : allInspected ? InspectionStatusEnum.Completed : InspectionStatusEnum.InProgress;
        inspection.InspectorExternalSubject = tenant.ExternalSubject;
        await db.SaveChangesAsync(ct);

        if (inspection.InspectionStatus == InspectionStatusEnum.Completed)
        {
            vehicle.LastInspectionDate = inspection.DueDate;
            await db.SaveChangesAsync(ct);
            await QueueRecurrencesAsync(inspection, allDetails, ct);
        }

        if (repairRequired)
        {
            inspection.Details = allDetails;
            var recipient = vehicle.ManagerExternalSubject ?? inspection.InspectorExternalSubject;
            if (recipient is not null && tenant.OrgBranchId is { } branchId && branchId != Guid.Empty)
                await notifications.CreateAsync(inspection.OrgUnitId, branchId, RecipientKind.EmployeeSubject, recipient,
                    NotificationType.InspectionRepairRequired,
                    $"Repair required for {vehicle.VehicleNo}",
                    $"Inspection {inspection.Id} flagged repair-required items.", ct);
        }

        return inspection;
    }

    private async Task QueueRecurrencesAsync(VehicleInspection inspection, List<VehicleInspectionDetail> details, CancellationToken ct)
    {
        foreach (var detail in details.Where(d => d.IsInspected && d.InspectionStatus != InspectionStatusEnum.Failed))
        {
            var head = await db.Set<VehicleInspectionHead>().AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == detail.InspectionHeadId, ct);
            if (head?.RecurringMonths is not { } months) continue;

            var previous = detail.InspectionScheduleId is { } scheduleId
                ? await db.Set<VehicleInspectionSchedule>().AsNoTracking().FirstOrDefaultAsync(s => s.Id == scheduleId, ct)
                : await db.Set<VehicleInspectionSchedule>().AsNoTracking()
                    .Where(s => s.VehicleId == inspection.VehicleId && s.InspectionHeadId == head.Id)
                    .OrderByDescending(s => s.DueDate).FirstOrDefaultAsync(ct);
            var nextDue = (previous?.DueDate ?? inspection.DueDate).AddMonths(months);
            var exists = await db.Set<VehicleInspectionSchedule>().AsNoTracking().AnyAsync(s =>
                s.VehicleId == inspection.VehicleId && s.InspectionHeadId == head.Id && s.DueDate == nextDue
                && s.ServiceStatus != ServiceStatusEnum.Cancelled, ct);
            if (exists) continue;

            db.Set<VehicleInspectionSchedule>().Add(new VehicleInspectionSchedule
            {
                OrgUnitId = inspection.OrgUnitId,
                VehicleId = inspection.VehicleId,
                InspectionHeadId = head.Id,
                Amount = previous?.Amount ?? 0m,
                DueDate = nextDue,
                ServiceProvider = previous?.ServiceProvider,
                ExternalPartyRef = previous?.ExternalPartyRef,
                Mode = previous?.Mode ?? PaymentMethod.EnricherAiPay,
                ServiceStatus = ServiceStatusEnum.Pending,
            });
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task SweepAsync(OrgBranch branch, CancellationToken ct = default)
    {
        var today = BranchCalendar.Today(branch.TimeZoneId);
        var vehicles = await db.Set<Vehicle>().AsNoTracking()
            .Where(v => v.OrgUnitId == branch.OrgUnitIdRef && v.IsActive && !v.IsDeleted)
            .ToListAsync(ct);
        var heads = await db.Set<VehicleInspectionHead>().AsNoTracking()
            .Where(h => h.OrgUnitId == branch.OrgUnitIdRef && h.IsActive && !h.IsDeleted && h.RecurringMonths != null)
            .ToListAsync(ct);
        if (vehicles.Count == 0 || heads.Count == 0) return;

        var fuelMappings = await db.Set<InspectionHeadFuelType>().AsNoTracking()
            .Where(m => m.OrgUnitId == branch.OrgUnitIdRef)
            .ToListAsync(ct);
        var schedules = await db.Set<VehicleInspectionSchedule>().AsNoTracking()
            .Where(s => s.OrgUnitId == branch.OrgUnitIdRef
                && s.ServiceStatus != ServiceStatusEnum.Cancelled)
            .ToListAsync(ct);

        foreach (var vehicle in vehicles)
            foreach (var head in heads)
            {
                var headFuelIds = fuelMappings.Where(m => m.VehicleInspectionHeadId == head.Id).Select(m => m.FuelTypeId).ToList();
                var applicable = headFuelIds.Count == 0 || headFuelIds.Contains(vehicle.FuelTypeId);
                if (!applicable) continue;

                var open = schedules.Where(s => s.VehicleId == vehicle.Id && s.InspectionHeadId == head.Id
                    && s.ServiceStatus is ServiceStatusEnum.Pending or ServiceStatusEnum.InProgress).ToList();
                if (open.Any(s => s.DueDate >= today)) continue;

                if (open.Any(s => s.DueDate < today))
                {
                    if (vehicle.ManagerExternalSubject is not null)
                        await notifications.CreateOncePerDayAsync(branch.OrgUnitIdRef, branch.OrgBranchIdRef, branch.TimeZoneId,
                            RecipientKind.EmployeeSubject, vehicle.ManagerExternalSubject,
                            NotificationType.InspectionOverdue,
                            $"Inspection overdue {vehicle.VehicleNo} {head.Name}",
                            $"Inspection '{head.Name}' for {vehicle.VehicleNo} is overdue.", ct);
                    continue;
                }

                var dueDate = await ResolveDueDateAsync(vehicle.Id, head, today, ct);
                var schedule = new VehicleInspectionSchedule
                {
                    VehicleId = vehicle.Id,
                    InspectionHeadId = head.Id,
                    Amount = 0m,
                    DueDate = dueDate,
                    Mode = PaymentMethod.EnricherAiPay,
                    ServiceStatus = ServiceStatusEnum.Pending,
                };
                db.Set<VehicleInspectionSchedule>().Add(schedule);
                schedules.Add(schedule);

                if (vehicle.ManagerExternalSubject is not null)
                    await notifications.CreateAsync(branch.OrgUnitIdRef, branch.OrgBranchIdRef, RecipientKind.EmployeeSubject,
                        vehicle.ManagerExternalSubject, NotificationType.InspectionDue,
                        $"Inspection due {vehicle.VehicleNo} {head.Name}",
                        $"Inspection '{head.Name}' for {vehicle.VehicleNo} is due {dueDate:yyyy-MM-dd}.", ct);
            }

        await db.SaveChangesAsync(ct);

        await ReconcileVehicleStatusAsync(branch, ct);
        await CreateDueInspectionsAsync(branch, today, ct);
    }

    private async Task ReconcileVehicleStatusAsync(OrgBranch branch, CancellationToken ct)
    {
        var vehicles = await db.Set<Vehicle>().Where(v => v.OrgUnitId == branch.OrgUnitIdRef && !v.IsDeleted).ToListAsync(ct);
        var changed = false;
        foreach (var vehicle in vehicles)
        {
            VehicleStatus status;
            if (!vehicle.LastInspectionDate.HasValue || vehicle.IsUnderInspection)
                status = VehicleStatus.PendingInspection;
            else if (!vehicle.LastServiceDate.HasValue)
                status = VehicleStatus.PendingService;
            else if (vehicle.IsUnderService)
                status = VehicleStatus.NeedsService;
            else
                status = VehicleStatus.Ready;

            if (vehicle.VehicleStatus != status)
            {
                vehicle.VehicleStatus = status;
                changed = true;
            }
        }

        if (changed) await db.SaveChangesAsync(ct);
    }

    private async Task CreateDueInspectionsAsync(OrgBranch branch, DateOnly today, CancellationToken ct)
    {
        var dueSchedules = await db.Set<VehicleInspectionSchedule>().AsNoTracking()
            .Where(s => s.OrgUnitId == branch.OrgUnitIdRef
                && s.ServiceStatus == ServiceStatusEnum.Pending
                && s.DueDate <= today)
            .ToListAsync(ct);
        if (dueSchedules.Count == 0) return;

        var existing = await db.Set<VehicleInspection>().AsNoTracking()
            .Where(i => i.OrgUnitId == branch.OrgUnitIdRef && i.DueDate <= today)
            .Select(i => new { i.VehicleId, i.DueDate })
            .ToListAsync(ct);
        var existingKeys = existing.Select(e => (e.VehicleId, e.DueDate)).ToHashSet();

        foreach (var group in dueSchedules.GroupBy(s => new { s.VehicleId, s.DueDate }))
        {
            if (existingKeys.Contains((group.Key.VehicleId, group.Key.DueDate))) continue;

            var vehicle = await db.Set<Vehicle>().AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == group.Key.VehicleId && v.OrgUnitId == branch.OrgUnitIdRef && v.IsActive && !v.IsDeleted, ct);
            if (vehicle is null) continue;

            var inspection = new VehicleInspection
            {
                OrgUnitId = branch.OrgUnitIdRef,
                VehicleId = group.Key.VehicleId,
                DueDate = group.Key.DueDate,
                InspectionStatus = InspectionStatusEnum.Pending,
            };
            db.Set<VehicleInspection>().Add(inspection);
            await db.SaveChangesAsync(ct);

            foreach (var schedule in group)
            {
                db.Set<VehicleInspectionDetail>().Add(new VehicleInspectionDetail
                {
                    OrgUnitId = branch.OrgUnitIdRef,
                    InspectionId = inspection.Id,
                    InspectionHeadId = schedule.InspectionHeadId,
                    InspectionScheduleId = schedule.Id,
                    IsInspected = false,
                    InspectionStatus = InspectionStatusEnum.Pending,
                });
            }
            await db.SaveChangesAsync(ct);
            existingKeys.Add((group.Key.VehicleId, group.Key.DueDate));
        }
    }

    private async Task<DateOnly> ResolveDueDateAsync(int vehicleId, VehicleInspectionHead head, DateOnly today, CancellationToken ct)
    {
        if (head.CertificateRequired && head.CertificateTypeId is { } certTypeId)
        {
            var cert = await db.Set<VehicleCertification>().AsNoTracking()
                .Where(c => c.VehicleId == vehicleId && c.CertificateTypeId == certTypeId && c.ValidityTill >= today)
                .OrderByDescending(c => c.ValidityTill)
                .FirstOrDefaultAsync(ct);
            if (cert is not null) return cert.ValidityTill;
        }
        return today;
    }
}
