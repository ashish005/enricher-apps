using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Persistence.DbContext;
using System.Text.Json;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;

namespace TMS.BAL.Services.Frontend;

/// <summary>
/// Write side of the cavu transportation portal contract: vehicle/driver saves,
/// payout-plan upserts, schedule-inspection management, payout payslip/payment
/// actions (enricher-ai-extension), and vehicle-inspection create/complete.
/// </summary>
public interface ITmsFrontendCommandService
{
    Task<RequestResponse> SaveVehicleAsync(int? id, VehicleSaveReq req, CancellationToken ct = default);
    Task<RequestResponse> SaveDriverAsync(Guid? id, DriverSaveReq req, CancellationToken ct = default);
    Task<RequestResponse> SaveDriverPayoutPlanAsync(int? id, DriverPayoutPlanSaveReq req, CancellationToken ct = default);
    Task<RequestResponse> SaveVehiclePayoutPlanAsync(int? id, VehiclePayoutPlanSaveReq req, CancellationToken ct = default);
    Task<RequestResponse> SaveScheduleInspectionAsync(int vehicleId, ScheduleInspectionSaveReq req, CancellationToken ct = default);
    Task<RequestResponse> SaveVehicleInspectionAsync(InspectionSaveReq req, CancellationToken ct = default);
    Task<RequestResponse> GeneratePayslipAsync(bool isVehicle, int payoutId, CancellationToken ct = default);
    Task<RequestResponse> MakePayoutPaymentAsync(bool isVehicle, int payoutId, CancellationToken ct = default);
    Task<bool> DeleteVehicleAsync(int id, CancellationToken ct = default);
    Task<bool> DeleteDriverAsync(Guid id, CancellationToken ct = default);
}

public sealed class TmsFrontendCommandService(
    IAppDbContext db,
    ITenantContext tenant,
    IInspectionService inspections,
    IEnricherAiClient aiClient) : ITmsFrontendCommandService
{
    // ==================== Vehicle / Driver ====================

    public async Task<RequestResponse> SaveVehicleAsync(int? id, VehicleSaveReq req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.VehicleNo)) return RequestResponse.Fail("Vehicle number is required.");
        if (req.ModelId <= 0 || req.FuelTypeId <= 0) return RequestResponse.Fail("Model and fuel type are required.");

        var vehicle = id.HasValue
            ? await db.Set<Vehicle>().FirstOrDefaultAsync(v => v.Id == id.Value && !v.IsDeleted, ct)
            : new Vehicle { OrgUnitId = tenant.OrgId ?? Guid.Empty };
        if (vehicle is null) return RequestResponse.Fail("Vehicle not found.");
        var isNew = !id.HasValue;

        vehicle.VehicleNo = req.VehicleNo.Trim();
        vehicle.Mileage = req.Mileage ?? vehicle.Mileage;
        vehicle.MileageType = req.MileageType.HasValue ? (MileageTypeEnum?)req.MileageType.Value : vehicle.MileageType;
        vehicle.RegistrationValidity = ParseDate(req.RegistrationValidity) ?? vehicle.RegistrationValidity;
        if (vehicle.RegistrationValidity == default) vehicle.RegistrationValidity = Today();
        vehicle.InsuranceNo = req.InsuranceNo ?? vehicle.InsuranceNo ?? string.Empty;
        vehicle.InsuranceValidity = ParseDate(req.InsuranceValidity) ?? vehicle.InsuranceValidity;
        if (vehicle.InsuranceValidity == default) vehicle.InsuranceValidity = Today();
        vehicle.IsDriveByOwner = req.IsDriveByOwner;
        vehicle.ModelId = req.ModelId;
        vehicle.FuelTypeId = req.FuelTypeId;
        if (req.PlanId.HasValue) vehicle.PlanId = req.PlanId;
        if (req.ReportTypeId.HasValue) vehicle.TripSheetLineTypeId = req.ReportTypeId;
        vehicle.InsuranceCompanyId = req.InsuranceCompanyId;
        vehicle.InsuranceTypeId = req.InsuranceTypeId;
        vehicle.ContractorId = req.ContractorId;
        vehicle.ContractTypeId = req.ContractTypeId;
        vehicle.ContractAmount = req.ContractAmount;
        vehicle.InspectionFrequency = req.InspectionFrequency.HasValue
            ? (InspectionFrequencyEnum?)req.InspectionFrequency.Value : vehicle.InspectionFrequency;
        vehicle.LastInspectionDate = ParseDate(req.LastInspectionDate) ?? vehicle.LastInspectionDate;
        vehicle.LastServiceDate = ParseDate(req.LastServiceDate) ?? vehicle.LastServiceDate;
        vehicle.VehicleStatus = req.VehicleStatus.HasValue ? (VehicleStatus?)req.VehicleStatus.Value : vehicle.VehicleStatus;
        vehicle.RegistrationDocumentId = req.RegistrationDocumentId;
        vehicle.InsuranceDocumentId = req.InsuranceDocumentId;

        if (isNew) db.Set<Vehicle>().Add(vehicle);
        await db.SaveChangesAsync(ct);
        return RequestResponse.Ok(isNew ? "Vehicle created." : "Vehicle updated.", new { id = vehicle.Id });
    }

    public async Task<RequestResponse> SaveDriverAsync(Guid? id, DriverSaveReq req, CancellationToken ct = default)
    {
        var licenseType = await db.Set<LicenseType>().AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == req.LicenseTypeId && !l.IsDeleted, ct);
        if (licenseType is null) return RequestResponse.Fail("License type is required.");

        var driver = id.HasValue
            ? await db.Set<Driver>().FirstOrDefaultAsync(d => d.Id == id.Value && !d.IsDeleted, ct)
            : new Driver { OrgUnitId = tenant.OrgId ?? Guid.Empty, Id = Guid.NewGuid() };
        if (driver is null) return RequestResponse.Fail("Driver not found.");
        var isNew = !id.HasValue;

        var fullName = req.Name ?? $"{req.FName} {req.LName}".Trim();
        if (string.IsNullOrWhiteSpace(fullName)) return RequestResponse.Fail("Driver name is required.");

        driver.ExternalSubject = req.UserId ?? driver.ExternalSubject;
        driver.FullName = fullName.Trim();
        driver.EmailId = req.Email ?? driver.EmailId;
        driver.MobileNo = req.Phone ?? driver.MobileNo;
        driver.LicenseNumber = req.DlNumber ?? driver.LicenseNumber ?? string.Empty;
        driver.LicenseValidity = ParseDate(req.DlValidity) ?? driver.LicenseValidity;
        if (driver.LicenseValidity == default) driver.LicenseValidity = Today().AddYears(1);
        driver.LicenseDocumentId = req.DlDocumentId;
        driver.ShiftId = req.ShiftId;
        driver.Experience = int.TryParse(req.Experience, out var exp) ? exp : driver.Experience;
        driver.InsuranceValidity = ParseDate(req.InsuranceValidity) ?? driver.InsuranceValidity;
        if (driver.InsuranceValidity == default) driver.InsuranceValidity = Today().AddYears(1);
        driver.JoiningDate = ParseDate(req.JoiningDate) ?? driver.JoiningDate;
        if (driver.JoiningDate == default) driver.JoiningDate = Today();
        driver.LicenseTypeId = req.LicenseTypeId;

        if (isNew)
        {
            // Same rule as DriverEntityService: explicit plan wins, else org default.
            driver.PlanId = req.PlanId > 0 ? req.PlanId : 0;
            if (driver.PlanId == 0)
            {
                var orgId = tenant.OrgId ?? driver.OrgUnitId;
                var defaultPlan = await db.Set<DriverPayoutPlan>().AsNoTracking()
                    .FirstOrDefaultAsync(p => p.OrgUnitId == orgId && p.IsDefault && p.IsActive && !p.IsDeleted, ct);
                driver.PlanId = defaultPlan?.Id
                    ?? throw new InvalidOperationException(
                        "No default driver payout plan exists for this org; create/seed a default plan before adding drivers.");
            }
            db.Set<Driver>().Add(driver);
        }
        else if (req.PlanId > 0)
        {
            driver.PlanId = req.PlanId;
        }
        await db.SaveChangesAsync(ct);
        return RequestResponse.Ok(isNew ? "Driver created." : "Driver updated.", new { id = driver.Id });
    }

    // ==================== Payout plans ====================

    public async Task<RequestResponse> SaveDriverPayoutPlanAsync(int? id, DriverPayoutPlanSaveReq req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Name)) return RequestResponse.Fail("Plan name is required.");

        var plan = id.HasValue
            ? await db.Set<DriverPayoutPlan>().Include(p => p.PlanHeads)
                .FirstOrDefaultAsync(p => p.Id == id.Value && !p.IsDeleted, ct)
            : new DriverPayoutPlan { OrgUnitId = tenant.OrgId ?? Guid.Empty };
        if (plan is null) return RequestResponse.Fail("Plan not found.");
        var isNew = plan.Id == 0;

        plan.Name = req.Name.Trim();
        plan.IsDefault = req.IsDefault;
        plan.PayoutFrequency = req.PayoutFrequency is > 0
            ? (PayoutFrequencyEnum)req.PayoutFrequency.Value
            : isNew ? PayoutFrequencyEnum.Monthly : plan.PayoutFrequency;
        plan.PayoutDay = req.PayoutDay;
        plan.WeekDay = req.WeekDay;

        if (isNew) db.Set<DriverPayoutPlan>().Add(plan);
        await db.SaveChangesAsync(ct); // plan.Id needed for head rows

        await MergeDriverHeadsAsync(plan, req.PlanHeads, ct);
        await db.SaveChangesAsync(ct);
        return RequestResponse.Ok(isNew ? "Plan created." : "Plan updated.", new { id = plan.Id });
    }

    public async Task<RequestResponse> SaveVehiclePayoutPlanAsync(int? id, VehiclePayoutPlanSaveReq req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Name)) return RequestResponse.Fail("Plan name is required.");

        var plan = id.HasValue
            ? await db.Set<VehiclePayoutPlan>().Include(p => p.PlanHeads)
                .FirstOrDefaultAsync(p => p.Id == id.Value && !p.IsDeleted, ct)
            : new VehiclePayoutPlan { OrgUnitId = tenant.OrgId ?? Guid.Empty };
        if (plan is null) return RequestResponse.Fail("Plan not found.");
        var isNew = plan.Id == 0;

        plan.Name = req.Name.Trim();
        plan.IsDefault = req.IsDefault;

        if (isNew) db.Set<VehiclePayoutPlan>().Add(plan);
        await db.SaveChangesAsync(ct);

        await MergeVehicleHeadsAsync(plan, req.PlanHeads, ct);
        await db.SaveChangesAsync(ct);
        return RequestResponse.Ok(isNew ? "Plan created." : "Plan updated.", new { id = plan.Id });
    }

    private async Task MergeDriverHeadsAsync(DriverPayoutPlan plan, List<PlanHeadReq> heads, CancellationToken ct)
    {
        var existing = await db.Set<DriverPayoutPlanHead>()
            .Where(h => h.PlanId == plan.Id && !h.IsDeleted).ToListAsync(ct);
        var payloadIds = heads.Where(h => h.Id.HasValue).Select(h => h.Id!.Value).ToHashSet();
        var payloadHeadIds = heads.Select(h => h.HeadId).ToHashSet();

        foreach (var head in existing)
        {
            if (!payloadHeadIds.Contains(head.HeadId))
            {
                head.IsActive = false; // removed from the plan payload
            }
        }

        foreach (var req in heads)
        {
            var row = existing.FirstOrDefault(h => h.Id == req.Id || h.HeadId == req.HeadId);
            if (row is null)
            {
                row = new DriverPayoutPlanHead
                {
                    OrgUnitId = plan.OrgUnitId,
                    PlanId = plan.Id,
                    HeadId = req.HeadId,
                };
                db.Set<DriverPayoutPlanHead>().Add(row);
                existing.Add(row);
            }
            row.Amount = req.Amount;
            row.BasedOn = req.BasedOn > 0 ? (PayoutBasisEnum)req.BasedOn : PayoutBasisEnum.Fixed;
            row.Frequency = req.Frequency > 0 ? (PayoutFrequencyEnum)req.Frequency : PayoutFrequencyEnum.Monthly;
            row.IsActive = req.IsActive;
        }
    }

    private async Task MergeVehicleHeadsAsync(VehiclePayoutPlan plan, List<PlanHeadReq> heads, CancellationToken ct)
    {
        var existing = await db.Set<VehiclePayoutPlanHead>()
            .Where(h => h.PlanId == plan.Id && !h.IsDeleted).ToListAsync(ct);
        var payloadHeadIds = heads.Select(h => h.HeadId).ToHashSet();

        foreach (var head in existing)
            if (!payloadHeadIds.Contains(head.HeadId))
                head.IsActive = false;

        foreach (var req in heads)
        {
            var row = existing.FirstOrDefault(h => h.Id == req.Id || h.HeadId == req.HeadId);
            if (row is null)
            {
                row = new VehiclePayoutPlanHead
                {
                    OrgUnitId = plan.OrgUnitId,
                    PlanId = plan.Id,
                    HeadId = req.HeadId,
                };
                db.Set<VehiclePayoutPlanHead>().Add(row);
                existing.Add(row);
            }
            row.Amount = req.Amount;
            row.BasedOn = req.BasedOn > 0 ? (PayoutBasisEnum)req.BasedOn : PayoutBasisEnum.Fixed;
            row.Frequency = req.Frequency > 0 ? (PayoutFrequencyEnum)req.Frequency : PayoutFrequencyEnum.Monthly;
            row.IsActive = req.IsActive;
        }
    }

    // ==================== Schedule inspection ====================

    public async Task<RequestResponse> SaveScheduleInspectionAsync(int vehicleId, ScheduleInspectionSaveReq req, CancellationToken ct = default)
    {
        var vehicle = await db.Set<Vehicle>().FirstOrDefaultAsync(v => v.Id == vehicleId && !v.IsDeleted, ct);
        if (vehicle is null) return RequestResponse.Fail("Vehicle not found.");

        var dueDate = ParseDate(req.DueDate) ?? Today();
        var schedules = await db.Set<VehicleInspectionSchedule>()
            .Where(s => s.VehicleId == vehicleId && !s.IsDeleted
                && s.ServiceStatus != ServiceStatusEnum.Cancelled
                && s.ServiceStatus != ServiceStatusEnum.Completed)
            .ToListAsync(ct);

        foreach (var headReq in req.Heads)
        {
            var schedule = schedules
                .Where(s => s.InspectionHeadId == headReq.InspectionHeadId)
                .OrderBy(s => s.DueDate).FirstOrDefault();

            if (!headReq.IsActive)
            {
                if (schedule is not null && schedule.ServiceStatus == ServiceStatusEnum.Pending)
                {
                    schedule.ServiceStatus = ServiceStatusEnum.Cancelled;
                    schedule.IsActive = false;
                }
                continue;
            }

            if (schedule is null)
            {
                schedule = new VehicleInspectionSchedule
                {
                    OrgUnitId = vehicle.OrgUnitId,
                    VehicleId = vehicleId,
                    InspectionHeadId = headReq.InspectionHeadId,
                    DueDate = ParseDate(headReq.DueDate) ?? dueDate,
                    Amount = headReq.Amount ?? 0m,
                    ServiceProvider = headReq.ServiceProvider,
                    Mode = PaymentMethod.EnricherAiPay,
                    ServiceStatus = ServiceStatusEnum.Pending,
                };
                db.Set<VehicleInspectionSchedule>().Add(schedule);
            }
            else
            {
                schedule.DueDate = ParseDate(headReq.DueDate) ?? dueDate;
                if (headReq.Amount.HasValue) schedule.Amount = headReq.Amount.Value;
                if (headReq.ServiceProvider is not null) schedule.ServiceProvider = headReq.ServiceProvider;
            }
        }

        await db.SaveChangesAsync(ct);
        return RequestResponse.Ok("Schedule saved.");
    }

    // ==================== Vehicle inspection ====================

    public async Task<RequestResponse> SaveVehicleInspectionAsync(InspectionSaveReq req, CancellationToken ct = default)
    {
        var details = req.Details
            .Select(d => new InspectionDetailInput(
                d.InspectionHeadId,
                d.IsInspected,
                ParseInspectionStatus(d.InspectionStatus) ?? (d.IsInspected ? InspectionStatusEnum.Completed : InspectionStatusEnum.NotStarted),
                d.IsRepairRequired,
                d.Remark,
                d.InspectionScheduleId))
            .ToList();

        try
        {
            if (req.Id is > 0)
            {
                var done = await inspections.CompleteAsync(req.Id.Value,
                    new CompleteInspectionRequest(details, null, null), ct);
                return RequestResponse.Ok("Inspection saved.", new { id = done.Id });
            }

            if (req.VehicleId is not > 0) return RequestResponse.Fail("Vehicle is required.");
            var vehicle = await db.Set<Vehicle>().AsNoTracking()
                .FirstOrDefaultAsync(v => v.Id == req.VehicleId.Value && !v.IsDeleted, ct);
            if (vehicle is null) return RequestResponse.Fail("Vehicle not found.");

            var inspection = new VehicleInspection
            {
                OrgUnitId = vehicle.OrgUnitId,
                VehicleId = vehicle.Id,
                DueDate = ParseDate(req.DueDate) ?? Today(),
                InspectionStatus = InspectionStatusEnum.Pending,
            };
            db.Set<VehicleInspection>().Add(inspection);
            await db.SaveChangesAsync(ct);

            if (details.Count > 0)
            {
                var done = await inspections.CompleteAsync(inspection.Id,
                    new CompleteInspectionRequest(details, null, null), ct);
                return RequestResponse.Ok("Inspection saved.", new { id = done.Id });
            }
            return RequestResponse.Ok("Inspection created.", new { id = inspection.Id });
        }
        catch (InvalidOperationException ex)
        {
            return RequestResponse.Fail(ex.Message);
        }
    }

    // ==================== Payout actions ====================

    public async Task<RequestResponse> GeneratePayslipAsync(bool isVehicle, int payoutId, CancellationToken ct = default)
    {
        try
        {
            if (isVehicle)
            {
                var payout = await db.Set<VehiclePayout>().Include(p => p.PayoutDetails)
                    .FirstOrDefaultAsync(p => p.Id == payoutId && !p.IsDeleted, ct);
                if (payout is null) return RequestResponse.Fail("Payout not found.");
                if (!string.IsNullOrEmpty(payout.ExternalPayslipRef))
                    return RequestResponse.Ok("Payslip already generated.", new { payslipId = payout.ExternalPayslipRef });

                var amount = payout.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount);
                var docRef = await aiClient.CreateFinanceDocumentAsync(new FinanceDocumentRequestDto(
                    $"payslip-vehicle-{payout.Id}", "Payslip", amount, null,
                    payout.VehicleId.ToString(), $"Vehicle payout {payout.Month}/{payout.Year}"), ct);
                if (string.IsNullOrWhiteSpace(docRef)) return RequestResponse.Fail("Payslip generation failed.");

                payout.ExternalPayslipRef = docRef;
                await db.SaveChangesAsync(ct);
                return RequestResponse.Ok("Payslip generated.", new { payslipId = docRef });
            }
            else
            {
                var payout = await db.Set<DriverPayout>().Include(p => p.PayoutDetails)
                    .FirstOrDefaultAsync(p => p.Id == payoutId && !p.IsDeleted, ct);
                if (payout is null) return RequestResponse.Fail("Payout not found.");
                if (!string.IsNullOrEmpty(payout.ExternalPayslipRef))
                    return RequestResponse.Ok("Payslip already generated.", new { payslipId = payout.ExternalPayslipRef });

                var amount = payout.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount);
                var docRef = await aiClient.CreateFinanceDocumentAsync(new FinanceDocumentRequestDto(
                    $"payslip-driver-{payout.Id}", "Payslip", amount, null,
                    payout.DriverId.ToString(), $"Driver payout {payout.Month}/{payout.Year}"), ct);
                if (string.IsNullOrWhiteSpace(docRef)) return RequestResponse.Fail("Payslip generation failed.");

                payout.ExternalPayslipRef = docRef;
                await db.SaveChangesAsync(ct);
                return RequestResponse.Ok("Payslip generated.", new { payslipId = docRef });
            }
        }
        catch (Exception ex)
        {
            return RequestResponse.Fail($"Payslip generation failed: {ex.Message}");
        }
    }

    public async Task<RequestResponse> MakePayoutPaymentAsync(bool isVehicle, int payoutId, CancellationToken ct = default)
    {
        try
        {
            if (isVehicle)
            {
                var payout = await db.Set<VehiclePayout>().Include(p => p.PayoutDetails)
                    .FirstOrDefaultAsync(p => p.Id == payoutId && !p.IsDeleted, ct);
                if (payout is null) return RequestResponse.Fail("Payout not found.");
                if (payout.PaidDate is not null) return RequestResponse.Ok("Payout already paid.");

                var netDue = payout.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount);
                var key = $"vehicle-payout-{payout.Id}";
                if (payout.ExternalPaymentRef is null && netDue > 0)
                {
                    var created = await aiClient.CreatePaymentRequestAsync(new PaymentRequestDto(
                        key, netDue, null, (int)PaymentMethod.EnricherAiPay,
                        payout.VehicleId.ToString(), $"Vehicle payout {payout.Month}/{payout.Year}"), ct);
                    payout.ExternalPaymentRef = created?.ExternalPaymentRef ?? payout.ExternalPaymentRef;
                    await db.SaveChangesAsync(ct);
                }

                var status = payout.ExternalPaymentRef is not null
                    ? await aiClient.GetPaymentStatusAsync(key, ct) : null;
                var confirmed = status?.ConfirmedAmount is > 0
                    || new[] { "Success", "Succeeded", "Completed", "Confirmed", "Paid" }
                        .Any(s => string.Equals(status?.Status, s, StringComparison.OrdinalIgnoreCase));
                if (confirmed)
                {
                    payout.PaidDate = DateTimeOffset.UtcNow;
                    payout.ConfirmedPaidAmount = status?.ConfirmedAmount ?? netDue;
                    await db.SaveChangesAsync(ct);
                    return RequestResponse.Ok("Payment confirmed.", new { paymentRef = payout.ExternalPaymentRef });
                }
                return RequestResponse.Ok("Payment dispatched; awaiting confirmation.",
                    new { paymentRef = payout.ExternalPaymentRef, status = status?.Status });
            }
            else
            {
                var payout = await db.Set<DriverPayout>().Include(p => p.PayoutDetails)
                    .FirstOrDefaultAsync(p => p.Id == payoutId && !p.IsDeleted, ct);
                if (payout is null) return RequestResponse.Fail("Payout not found.");
                if (payout.PaidDate is not null) return RequestResponse.Ok("Payout already paid.");

                var netDue = payout.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount);
                var key = $"driver-payout-{payout.Id}";
                if (payout.ExternalPaymentRef is null && netDue > 0)
                {
                    var created = await aiClient.CreatePaymentRequestAsync(new PaymentRequestDto(
                        key, netDue, null, (int)PaymentMethod.EnricherAiPay,
                        payout.DriverId.ToString(), $"Driver payout {payout.Month}/{payout.Year}"), ct);
                    payout.ExternalPaymentRef = created?.ExternalPaymentRef ?? payout.ExternalPaymentRef;
                    await db.SaveChangesAsync(ct);
                }

                var status = payout.ExternalPaymentRef is not null
                    ? await aiClient.GetPaymentStatusAsync(key, ct) : null;
                var confirmed = status?.ConfirmedAmount is > 0
                    || new[] { "Success", "Succeeded", "Completed", "Confirmed", "Paid" }
                        .Any(s => string.Equals(status?.Status, s, StringComparison.OrdinalIgnoreCase));
                if (confirmed)
                {
                    payout.PaidDate = DateTimeOffset.UtcNow;
                    payout.ConfirmedPaidAmount = status?.ConfirmedAmount ?? netDue;
                    await db.SaveChangesAsync(ct);
                    return RequestResponse.Ok("Payment confirmed.", new { paymentRef = payout.ExternalPaymentRef });
                }
                return RequestResponse.Ok("Payment dispatched; awaiting confirmation.",
                    new { paymentRef = payout.ExternalPaymentRef, status = status?.Status });
            }
        }
        catch (Exception ex)
        {
            return RequestResponse.Fail($"Payment failed: {ex.Message}");
        }
    }

    // ==================== Deletes ====================

    public async Task<bool> DeleteVehicleAsync(int id, CancellationToken ct = default)
    {
        var vehicle = await db.Set<Vehicle>().FirstOrDefaultAsync(v => v.Id == id && !v.IsDeleted, ct);
        if (vehicle is null) return false;
        vehicle.IsDeleted = true;
        vehicle.IsActive = false;
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> DeleteDriverAsync(Guid id, CancellationToken ct = default)
    {
        var driver = await db.Set<Driver>().FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted, ct);
        if (driver is null) return false;
        driver.IsDeleted = true;
        driver.IsActive = false;
        await db.SaveChangesAsync(ct);
        return true;
    }

    // ==================== Helpers ====================

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);

    private static DateOnly? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (DateOnly.TryParse(value, out var d)) return d;
        if (DateTime.TryParse(value, out var dt)) return DateOnly.FromDateTime(dt);
        return null;
    }

    private static InspectionStatusEnum? ParseInspectionStatus(object? value)
    {
        if (value is null) return null;
        if (value is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Number && je.TryGetInt32(out var n)
                && Enum.IsDefined(typeof(InspectionStatusEnum), n))
                return (InspectionStatusEnum)n;
            if (je.ValueKind == JsonValueKind.String
                && Enum.TryParse<InspectionStatusEnum>(je.GetString(), true, out var parsed))
                return parsed;
            return null;
        }
        if (value is int i && Enum.IsDefined(typeof(InspectionStatusEnum), i)) return (InspectionStatusEnum)i;
        if (value is string s && Enum.TryParse<InspectionStatusEnum>(s, true, out var p)) return p;
        return null;
    }
}
