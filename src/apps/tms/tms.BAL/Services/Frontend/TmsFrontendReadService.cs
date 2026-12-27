using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.Enums;

namespace TMS.BAL.Services.Frontend;

/// <summary>
/// Read side of the cavu transportation portal contract: composite lookups
/// (VehicleLookup/driverLookup/trackerLookup/payoutPlanLookup) and paged grids
/// shaped exactly like the legacy BAS projections the frontend serializers expect.
/// Tenant/country scoping comes from EF query filters on OrgEntityAudit entities.
/// </summary>
public interface ITmsFrontendReadService
{
    Task<RequestResponse> GetVehicleLookupAsync(CancellationToken ct = default);
    Task<RequestResponse> GetDriverLookupAsync(CancellationToken ct = default);
    Task<RequestResponse> GetTrackerLookupAsync(CancellationToken ct = default);
    Task<RequestResponse> GetPayoutPlanLookupAsync(CancellationToken ct = default);

    Task<PagedGridResult<object>> GetVehiclesAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetDriversAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetContractorsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetContractorPaymentsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetDriverPaymentsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetDriverPayoutsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetVehiclePayoutsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetDriverPayoutPlansAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetVehiclePayoutPlansAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetTrackersAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetBookingReceiptsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetVehicleInspectionsAsync(SearchParams q, CancellationToken ct = default);
    Task<PagedGridResult<object>> GetVehicleInspectionSchedulesAsync(SearchParams q, CancellationToken ct = default);
    Task<RequestResponse?> GetDriverPayoutAsync(int id, CancellationToken ct = default);
    Task<RequestResponse?> GetVehiclePayoutAsync(int id, CancellationToken ct = default);
    Task<RequestResponse?> GetScheduleInspectionFormAsync(int vehicleId, CancellationToken ct = default);
}

public sealed class TmsFrontendReadService(IAppDbContext db) : ITmsFrontendReadService
{
    // ==================== Lookups ====================

    public async Task<RequestResponse> GetVehicleLookupAsync(CancellationToken ct = default)
    {
        var contractors = await db.Set<VehicleContractor>().AsNoTracking()
            .Where(c => c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new { id = c.Id.ToString(), name = c.Name })
            .ToListAsync(ct);
        var contractTypes = await db.Set<ContractType>().AsNoTracking()
            .Where(c => c.IsActive && !c.IsDeleted)
            .OrderBy(c => c.Name)
            .Select(c => new { id = c.Id.ToString(), name = c.Name })
            .ToListAsync(ct);
        var models = await db.Set<VehicleModel>().AsNoTracking()
            .Where(m => m.IsActive && !m.IsDeleted)
            .Include(m => m.Manufacture).Include(m => m.VehicleType).Include(m => m.FuelType)
            .OrderBy(m => m.Name)
            .Select(m => new
            {
                id = m.Id.ToString(),
                name = m.Name,
                fuelTypeId = m.FuelTypeId,
                manufactureId = m.ManufactureId,
                vehicleTypeId = m.VehicleTypeId,
                mileage = m.Mileage,
                fuelTypeName = m.FuelType.Name,
                manufactureName = m.Manufacture.Name,
                vehicleTypeName = m.VehicleType.Name,
            })
            .ToListAsync(ct);
        var fuelTypes = await NamesAsync(db.Set<FuelType>(), ct);
        var plans = await NamesAsync(db.Set<VehiclePayoutPlan>(), ct);
        var reportTypes = await NamesAsync(db.Set<TripSheetLineType>(), ct);
        var insuranceCompanies = await NamesAsync(db.Set<InsuranceCompany>(), ct);
        var insuranceTypes = await NamesAsync(db.Set<InsuranceType>(), ct);
        var mileageTypes = Enum.GetValues<MileageTypeEnum>().Select(e => new { id = (int)e, name = e.ToString() });
        var inspectionFrequencies = Enum.GetValues<InspectionFrequencyEnum>().Select(e => new { id = (int)e, name = e.ToString() });
        var inspectionStatuses = Enum.GetValues<InspectionStatusEnum>().Select(e => new { id = e.ToString(), name = e.ToString() });
        var serviceStatuses = Enum.GetValues<ServiceStatusEnum>().Select(e => new { id = (int)e, name = e.ToString() });

        return RequestResponse.Ok(data: new
        {
            contractors,
            contractTypes,
            models,
            fuelTypes,
            plans,
            reportTypes,
            insuranceCompanies,
            insuranceTypes,
            mileageTypes,
            inspectionFrequencies,
            inspectionStatuses,
            serviceStatuses,
        });
    }

    public async Task<RequestResponse> GetDriverLookupAsync(CancellationToken ct = default)
    {
        var licenseTypes = await NamesAsync(db.Set<LicenseType>(), ct);
        var plans = await NamesAsync(db.Set<DriverPayoutPlan>(), ct);
        var shifts = await db.Set<TransportShift>().AsNoTracking()
            .Where(s => s.IsActive && !s.IsDeleted)
            .OrderBy(s => s.Name)
            .Select(s => new { id = s.Id.ToString(), name = s.Name })
            .ToListAsync(ct);
        return RequestResponse.Ok(data: new { licenseTypes, plans, shifts });
    }

    public Task<RequestResponse> GetTrackerLookupAsync(CancellationToken ct = default)
        => Task.FromResult(RequestResponse.Ok(data: new { }));

    public async Task<RequestResponse> GetPayoutPlanLookupAsync(CancellationToken ct = default)
    {
        var payoutBasis = Enum.GetValues<PayoutBasisEnum>().Select(e => new { id = (int)e, name = e.ToString() });
        var payoutFrequencies = Enum.GetValues<PayoutFrequencyEnum>().Select(e => new { id = (int)e, name = e.ToString() });
        var vehiclePayoutHeads = await NamesAsync(db.Set<VehiclePayoutHead>(), ct);
        var driverPayoutHeads = await NamesAsync(db.Set<DriverPayoutHead>(), ct);
        return RequestResponse.Ok(data: new { payoutBasis, payoutFrequencies, vehiclePayoutHeads, driverPayoutHeads });
    }

    private static async Task<List<object>> NamesAsync<T>(IQueryable<T> set, CancellationToken ct)
        where T : Shared.Core.OrgEntityAudit
    {
        var rows = await set.AsNoTracking()
            .Where(e => e.IsActive && !e.IsDeleted)
            .OrderBy(e => EF.Property<string>(e, "Name"))
            .Select(e => new
            {
                id = EF.Property<int>(e, "Id"),
                name = EF.Property<string>(e, "Name"),
            })
            .ToListAsync(ct);
        return rows.Cast<object>().ToList();
    }

    // ==================== Grids ====================

    public async Task<PagedGridResult<object>> GetVehiclesAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<Vehicle>().AsNoTracking()
            .Include(v => v.Contractor).Include(v => v.ContractType)
            .Include(v => v.Model).ThenInclude(m => m.Manufacture)
            .Include(v => v.Model).ThenInclude(m => m.VehicleType)
            .Include(v => v.Model).ThenInclude(m => m.FuelType)
            .Include(v => v.FuelType)
            .Include(v => v.Plan)
            .Include(v => v.TripSheetLineType)
            .Include(v => v.InsuranceCompany)
            .Include(v => v.InsuranceType)
            .Where(v => !v.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(v => v.VehicleNo.Contains(s));

        var rows = await PageAsync(query
            .OrderByDescending(v => v.CreatedDate)
            .Select(v => new
            {
                id = v.Id,
                ownerUserId = v.Contractor != null ? v.Contractor.ExternalSubject : null,
                ownerName = v.Contractor != null ? v.Contractor.Name : null,
                ownerEmail = v.Contractor != null ? v.Contractor.EmailId : null,
                ownerPhone = v.Contractor != null ? v.Contractor.MobileNo : null,
                vehicleNo = v.VehicleNo,
                mileage = v.Mileage,
                mileageType = v.MileageType.HasValue ? (int?)v.MileageType.Value : null,
                registrationValidity = v.RegistrationValidity,
                insuranceNo = v.InsuranceNo,
                insuranceValidity = v.InsuranceValidity,
                isDriveByOwner = v.IsDriveByOwner,
                modelId = v.ModelId,
                fuelTypeId = v.FuelTypeId,
                planId = v.PlanId,
                reportTypeId = v.TripSheetLineTypeId,
                insuranceCompanyId = v.InsuranceCompanyId,
                insuranceTypeId = v.InsuranceTypeId,
                contractorId = v.ContractorId.HasValue ? v.ContractorId.Value.ToString() : null,
                contractorName = v.Contractor != null ? v.Contractor.Name : null,
                contractTypeId = v.ContractTypeId,
                contractTypeName = v.ContractType != null ? v.ContractType.Name : null,
                contractAmount = v.ContractAmount,
                inspectionFrequency = v.InspectionFrequency.HasValue ? (int?)v.InspectionFrequency.Value : null,
                inspectionFrequencyName = v.InspectionFrequency.HasValue ? v.InspectionFrequency.Value.ToString() : null,
                lastInspectionDate = v.LastInspectionDate,
                lastServiceDate = v.LastServiceDate,
                vehicleStatus = v.VehicleStatus.HasValue ? v.VehicleStatus.Value.ToString() : null,
                isUnderInspection = v.IsUnderInspection,
                isUnderService = v.IsUnderService,
                modelName = v.Model.Name,
                vehicleTypeName = v.Model.VehicleType.Name,
                manufactureName = v.Model.Manufacture.Name,
                fuelTypeName = v.FuelType.Name,
                planName = v.Plan != null ? v.Plan.Name : null,
                reportTypeName = v.TripSheetLineType != null ? v.TripSheetLineType.Name : null,
                insuranceCompanyName = v.InsuranceCompany != null ? v.InsuranceCompany.Name : null,
                insuranceTypeName = v.InsuranceType != null ? v.InsuranceType.Name : null,
                registrationDocumentId = v.RegistrationDocumentId,
                insuranceDocumentId = v.InsuranceDocumentId,
                mileageName = v.MileageType.HasValue ? v.MileageType.Value.ToString() : null,
            }), q, ct);
        return rows;
    }

    public async Task<PagedGridResult<object>> GetDriversAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<Driver>().AsNoTracking()
            .Include(d => d.Plan).Include(d => d.LicenseType).Include(d => d.Shift)
            .Where(d => !d.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(d => (d.FullName != null && d.FullName.Contains(s))
                || d.LicenseNumber.Contains(s) || (d.MobileNo != null && d.MobileNo.Contains(s)));

        return await PageAsync(query
            .OrderByDescending(d => d.CreatedDate)
            .Select(d => new
            {
                id = d.Id,
                userId = d.ExternalSubject,
                name = d.FullName,
                fName = d.FullName,
                lName = (string?)null,
                email = d.EmailId,
                phone = d.MobileNo,
                dob = (string?)null,
                dlNumber = d.LicenseNumber,
                dlValidity = d.LicenseValidity,
                dlDocumentId = d.LicenseDocumentId,
                experience = d.Experience,
                insuranceValidity = d.InsuranceValidity,
                joiningDate = d.JoiningDate,
                planId = d.PlanId,
                planName = d.Plan.Name,
                licenseTypeId = d.LicenseTypeId,
                licenseTypeName = d.LicenseType.Name,
                shiftId = d.ShiftId,
                shiftName = d.Shift != null ? d.Shift.Name : null,
                dLDocumentId = d.LicenseDocumentId,
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetContractorsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<VehicleContractor>().AsNoTracking().Where(c => c.IsActive && !c.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(c => (c.Name != null && c.Name.Contains(s))
                || (c.EmailId != null && c.EmailId.Contains(s)) || (c.MobileNo != null && c.MobileNo.Contains(s)));

        var rows = await PageAsync(query
            .OrderByDescending(c => c.CreatedDate)
            .Select(c => new
            {
                id = c.Id,
                userId = c.ExternalSubject,
                name = c.Name,
                email = c.EmailId,
                phone = c.MobileNo,
                ownedVehicles = db.Set<Vehicle>().Count(v => v.ContractorId == c.Id && !v.IsDeleted),
            }), q, ct);
        return rows;
    }

    public async Task<PagedGridResult<object>> GetContractorPaymentsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<VehiclePayout>().AsNoTracking()
            .Include(p => p.Vehicle).ThenInclude(v => v.Contractor)
            .Where(p => !p.IsDeleted && p.PaidDate != null);
        if (q.Search is { } s)
            query = query.Where(p => p.Vehicle.VehicleNo.Contains(s)
                || (p.Vehicle.Contractor != null && p.Vehicle.Contractor.Name != null && p.Vehicle.Contractor.Name.Contains(s))
                || (p.ExternalVoucherRef != null && p.ExternalVoucherRef.Contains(s)));

        return await PageAsync(query
            .OrderByDescending(p => p.PaidDate)
            .Select(p => new
            {
                id = p.Id,
                payoutId = p.Id,
                trxnModeId = (int)p.Mode,
                transactionId = (int?)null,
                voucherTypeId = (int?)null,
                partyId = p.Vehicle.ContractorId.HasValue ? p.Vehicle.ContractorId.Value.ToString() : null,
                userId = (string?)null,
                voucherNo = p.ExternalVoucherRef,
                voucherDate = p.PaidDate,
                netAmount = p.ConfirmedPaidAmount,
                remark = p.Remark,
                trxnModeName = p.Mode.ToString(),
                head = "Vehicle Payout",
                roles = new List<string>(),
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetDriverPaymentsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<DriverPayout>().AsNoTracking()
            .Include(p => p.Driver)
            .Where(p => !p.IsDeleted && p.PaidDate != null);
        if (q.Search is { } s)
            query = query.Where(p => (p.Driver.FullName != null && p.Driver.FullName.Contains(s))
                || (p.ExternalVoucherRef != null && p.ExternalVoucherRef.Contains(s)));

        return await PageAsync(query
            .OrderByDescending(p => p.PaidDate)
            .Select(p => new
            {
                id = p.Id,
                payoutId = p.Id,
                trxnModeId = (int)p.Mode,
                transactionId = (int?)null,
                voucherTypeId = (int?)null,
                partyId = p.DriverId.ToString(),
                userId = (string?)null,
                voucherNo = p.ExternalVoucherRef,
                voucherDate = p.PaidDate,
                netAmount = p.ConfirmedPaidAmount,
                remark = p.Remark,
                trxnModeName = p.Mode.ToString(),
                head = "Driver Payout",
                roles = new List<string>(),
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetDriverPayoutsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<DriverPayout>().AsNoTracking()
            .Include(p => p.Driver)
            .Include(p => p.PayoutDetails).ThenInclude(d => d.PayoutHead)
            .Where(p => !p.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(p => p.Driver.FullName != null && p.Driver.FullName.Contains(s));

        return await PageAsync(query
            .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month).ThenByDescending(p => p.Id)
            .Select(p => new
            {
                id = p.Id,
                driverId = p.DriverId.ToString(),
                driverName = p.Driver.FullName,
                monthYear = p.Month + "/" + p.Year,
                dueAmount = p.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount),
                paidAmount = p.ConfirmedPaidAmount,
                balance = p.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount) - p.ConfirmedPaidAmount,
                dueDate = p.DueDate,
                paidDate = p.PaidDate,
                remark = p.Remark,
                hasPayslip = p.ExternalPayslipRef != null && p.ExternalPayslipRef != "",
                otherDeduction = p.OtherDeduction,
                otherPayble = p.OtherPayble,
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetVehiclePayoutsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<VehiclePayout>().AsNoTracking()
            .Include(p => p.Vehicle)
            .Include(p => p.PayoutDetails).ThenInclude(d => d.PayoutHead)
            .Where(p => !p.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(p => p.Vehicle.VehicleNo.Contains(s));

        return await PageAsync(query
            .OrderByDescending(p => p.Year).ThenByDescending(p => p.Month).ThenByDescending(p => p.Id)
            .Select(p => new
            {
                id = p.Id,
                payslipId = p.Id,
                vehicleId = p.VehicleId,
                vehicleNo = p.Vehicle.VehicleNo,
                dueAmount = p.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount),
                paidAmount = p.ConfirmedPaidAmount,
                month = p.Month,
                year = p.Year,
                otherDeduction = p.OtherDeduction,
                otherPayble = p.OtherPayble,
                dueDate = p.DueDate,
                paidDate = p.PaidDate,
                paymentStatus = p.PaidDate != null ? "Paid" : p.ExternalPaymentRef != null ? "Processing" : "Pending",
                remark = p.Remark,
                payoutDetails = p.PayoutDetails.Where(d => d.IsActive).Select(d => new
                {
                    id = d.Id,
                    payoutHeadId = d.PayoutHeadId,
                    dueAmount = d.DueAmount,
                    taxDeduction = d.TaxDeduction,
                    netAmount = d.NetAmount,
                    remark = d.Remark,
                }).ToList(),
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetDriverPayoutPlansAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<DriverPayoutPlan>().AsNoTracking()
            .Include(p => p.PlanHeads).ThenInclude(h => h.Head)
            .Where(p => !p.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(p => p.Name.Contains(s));

        return await PageAsync(query
            .OrderByDescending(p => p.CreatedDate)
            .Select(p => new
            {
                id = p.Id,
                name = p.Name,
                isDefault = p.IsDefault,
                payoutFrequency = (int)p.PayoutFrequency,
                frequencyName = p.PayoutFrequency.ToString(),
                payoutDay = p.PayoutDay,
                weekDay = p.WeekDay,
                isLocked = p.IsLocked,
                status = p.IsActive ? "Active" : "Inactive",
                planHeads = p.PlanHeads.Where(h => !h.IsDeleted && h.IsActive).Select(h => new
                {
                    id = h.Id,
                    headId = h.HeadId,
                    headName = h.Head.Name,
                    amount = h.Amount,
                    basedOn = (int)h.BasedOn,
                    frequency = (int)h.Frequency,
                    isActive = h.IsActive,
                }).ToList(),
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetVehiclePayoutPlansAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<VehiclePayoutPlan>().AsNoTracking()
            .Include(p => p.PlanHeads).ThenInclude(h => h.Head)
            .Where(p => !p.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(p => p.Name.Contains(s));

        return await PageAsync(query
            .OrderByDescending(p => p.CreatedDate)
            .Select(p => new
            {
                id = p.Id,
                name = p.Name,
                isDefault = p.IsDefault,
                isLocked = p.IsLocked,
                status = p.IsActive ? "Active" : "Inactive",
                planHeads = p.PlanHeads.Where(h => !h.IsDeleted && h.IsActive).Select(h => new
                {
                    id = h.Id,
                    headId = h.HeadId,
                    headName = h.Head.Name,
                    amount = h.Amount,
                    basedOn = (int)h.BasedOn,
                    frequency = (int)h.Frequency,
                    isActive = h.IsActive,
                }).ToList(),
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetTrackersAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<TripSheet>().AsNoTracking()
            .Include(s => s.Driver)
            .Include(s => s.Vehicle).ThenInclude(v => v.Model).ThenInclude(m => m.VehicleType)
            .Include(s => s.Vehicle).ThenInclude(v => v.Model).ThenInclude(m => m.Manufacture)
            .Include(s => s.Operator)
            .Where(s => s.IsActive && !s.IsDeleted);
        if (q.Search is { } s)
            query = query.Where(t => t.TrackerNo.Contains(s));

        return await PageAsync(query
            .OrderByDescending(t => t.Id)
            .Select(t => new
            {
                id = t.Id,
                driverId = t.DriverId.ToString(),
                vehicleId = t.VehicleId,
                operatorId = t.OperatorId,
                measurementId = (int?)null,
                fromDate = t.FromDate,
                tillDate = t.TillDate,
                fromMeterReading = t.FromMeterReading,
                tillMeterReading = t.TillMeterReading,
                travelDistance = t.TravelDistance,
                measurementValue = (double?)null,
                driverDLNumber = t.Driver.LicenseNumber,
                driverName = t.Driver.FullName,
                vehicleNo = t.Vehicle.VehicleNo,
                vehicleModel = t.Vehicle.Model.Name,
                vehicleTypeName = t.Vehicle.Model.VehicleType.Name,
                vehicleManufactureName = t.Vehicle.Model.Manufacture.Name,
                operatorName = t.Operator.Name,
                receipt = t.Lines.Where(l => l.TripSheetLineHead.IsBookingReceipt).Sum(l => (decimal?)l.Amount) ?? 0m,
                balance = (decimal?)null,
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetBookingReceiptsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<TripSheetLine>().AsNoTracking()
            .Include(l => l.TripSheet).ThenInclude(s => s.Driver)
            .Include(l => l.TripSheet).ThenInclude(s => s.Vehicle).ThenInclude(v => v.Model).ThenInclude(m => m.VehicleType)
            .Include(l => l.TripSheet).ThenInclude(s => s.Vehicle).ThenInclude(v => v.Model).ThenInclude(m => m.Manufacture)
            .Include(l => l.TripSheetLineHead)
            .Where(l => !l.IsDeleted && l.TripSheetLineHead.IsBookingReceipt
                && l.ApprovalStatus == ITripSheetService.Approved);
        if (q.Search is { } s)
            query = query.Where(l => l.TripSheet.TrackerNo.Contains(s) || l.TripSheetLineHead.Name.Contains(s));

        return await PageAsync(query
            .OrderByDescending(l => l.Id)
            .Select(l => new
            {
                id = l.Id,
                trackerNo = l.TripSheet.TrackerNo,
                receiptId = (int?)null,
                reportHeadId = l.TripSheetLineHeadId,
                reportHeadName = l.TripSheetLineHead.Name,
                netAmount = l.Amount,
                trxnMode = (string?)null,
                partyName = l.TripSheet.Driver.FullName,
                voucherNo = (string?)null,
                voucherDate = l.ApprovalDate,
                voucherTypeId = (int?)null,
                vehicleNo = l.TripSheet.Vehicle.VehicleNo,
                vehicleModel = l.TripSheet.Vehicle.Model.Name,
                vehicleTypeName = l.TripSheet.Vehicle.Model.VehicleType.Name,
                vehicleManufactureName = l.TripSheet.Vehicle.Model.Manufacture.Name,
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetVehicleInspectionsAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<VehicleInspection>().AsNoTracking()
            .Include(i => i.Vehicle)
            .Include(i => i.Details).ThenInclude(d => d.InspectionHead)
            .Where(i => !i.IsDeleted);
        if (q.VehicleId is { } vehicleId)
            query = query.Where(i => i.VehicleId == vehicleId);
        if (!string.IsNullOrWhiteSpace(q.TillDate) && DateOnly.TryParse(q.TillDate, out var till))
            query = query.Where(i => i.DueDate <= till);
        if (q.Search is { } s)
            query = query.Where(i => i.Vehicle.VehicleNo.Contains(s));

        return await PageAsync(query
            .OrderByDescending(i => i.DueDate).ThenByDescending(i => i.Id)
            .Select(i => new
            {
                id = i.Id,
                vehicleId = i.VehicleId,
                vehicleNo = i.Vehicle.VehicleNo,
                dueDate = i.DueDate,
                inspectionStatus = i.InspectionStatus.ToString(),
                inspectedById = i.InspectorExternalSubject,
                inspectedByName = (string?)null,
                inspectedBy = i.InspectorExternalSubject,
                detailCount = i.Details.Count,
                details = i.Details.Select(d => new
                {
                    id = d.Id,
                    inspectionHeadId = d.InspectionHeadId,
                    inspectionHeadName = d.InspectionHead.Name,
                    inspectionScheduleId = d.InspectionScheduleId,
                    rateInspection = d.RateInspection,
                    isInspected = d.IsInspected,
                    inspectionStatus = d.InspectionStatus.ToString(),
                    inspectionStatusName = d.InspectionStatus.ToString(),
                    isRepairRequired = d.IsRepairRequired,
                    remark = d.Remark,
                }).ToList(),
                isLocked = i.IsLocked,
                status = i.IsActive ? "Active" : "Inactive",
            }), q, ct);
    }

    public async Task<PagedGridResult<object>> GetVehicleInspectionSchedulesAsync(SearchParams q, CancellationToken ct = default)
    {
        var query = db.Set<VehicleInspectionSchedule>().AsNoTracking()
            .Include(s => s.Vehicle)
            .Include(s => s.InspectionHead)
            .Where(s => !s.IsDeleted && s.ServiceStatus != ServiceStatusEnum.Cancelled);
        if (q.VehicleId is { } vehicleId)
            query = query.Where(s => s.VehicleId == vehicleId);

        var schedules = await query.OrderByDescending(s => s.DueDate).ToListAsync(ct);
        var groups = schedules
            .GroupBy(s => new { s.VehicleId, s.DueDate })
            .OrderByDescending(g => g.Key.DueDate)
            .ToList();

        var total = groups.Count;
        var page = groups.Skip(q.Skip).Take(q.PageSize).ToList();
        var entities = page.Select(g =>
        {
            var first = g.First();
            return (object)new
            {
                id = first.Id,
                vehicleNo = first.Vehicle.VehicleNo,
                dueDate = g.Key.DueDate,
                headCount = g.Count(),
                heads = g.OrderBy(s => s.InspectionHead.Name).Select(s => new
                {
                    id = s.Id,
                    dueDate = s.DueDate,
                    headName = s.InspectionHead.Name,
                    serviceStatus = s.ServiceStatus.ToString(),
                    certificateRequired = s.InspectionHead.CertificateRequired,
                    isLocked = s.IsLocked,
                    status = s.IsActive ? "Active" : "Inactive",
                }).ToList(),
            };
        }).ToList();

        return new PagedGridResult<object>
        {
            Count = total,
            HasNext = q.Skip + q.PageSize < total,
            HasPrevious = q.Skip > 0,
            Entities = entities,
        };
    }

    // ==================== Detail reads ====================

    public async Task<RequestResponse?> GetDriverPayoutAsync(int id, CancellationToken ct = default)
    {
        var payout = await db.Set<DriverPayout>().AsNoTracking()
            .Include(p => p.Driver)
            .Include(p => p.PayoutDetails).ThenInclude(d => d.PayoutHead)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);
        if (payout is null) return null;

        var due = payout.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount);
        return RequestResponse.Ok(data: new
        {
            id = payout.Id,
            driverId = payout.DriverId.ToString(),
            driverName = payout.Driver.FullName,
            monthYear = $"{payout.Month}/{payout.Year}",
            dueAmount = due,
            paidAmount = payout.ConfirmedPaidAmount,
            balance = due - payout.ConfirmedPaidAmount,
            dueDate = payout.DueDate,
            paidDate = payout.PaidDate,
            remark = payout.Remark,
            hasPayslip = !string.IsNullOrEmpty(payout.ExternalPayslipRef),
            otherDeduction = payout.OtherDeduction,
            otherPayble = payout.OtherPayble,
            paymentStatus = payout.PaidDate != null ? "Paid" : payout.ExternalPaymentRef != null ? "Processing" : "Pending",
            details = payout.PayoutDetails.Where(d => d.IsActive).Select(d => new
            {
                id = d.Id,
                payoutHeadId = d.PayoutHeadId,
                headName = d.PayoutHead.Name,
                dueAmount = d.DueAmount,
                taxDeduction = d.TaxDeduction,
                netAmount = d.NetAmount,
                remark = d.Remark,
            }).ToList(),
        });
    }

    public async Task<RequestResponse?> GetVehiclePayoutAsync(int id, CancellationToken ct = default)
    {
        var payout = await db.Set<VehiclePayout>().AsNoTracking()
            .Include(p => p.Vehicle)
            .Include(p => p.PayoutDetails).ThenInclude(d => d.PayoutHead)
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);
        if (payout is null) return null;

        var due = payout.PayoutDetails.Where(d => d.IsActive).Sum(d => d.NetAmount);
        return RequestResponse.Ok(data: new
        {
            id = payout.Id,
            payslipId = payout.Id,
            vehicleId = payout.VehicleId,
            vehicleNo = payout.Vehicle.VehicleNo,
            dueAmount = due,
            paidAmount = payout.ConfirmedPaidAmount,
            balance = due - payout.ConfirmedPaidAmount,
            month = payout.Month,
            year = payout.Year,
            otherDeduction = payout.OtherDeduction,
            otherPayble = payout.OtherPayble,
            dueDate = payout.DueDate,
            paidDate = payout.PaidDate,
            paymentStatus = payout.PaidDate != null ? "Paid" : payout.ExternalPaymentRef != null ? "Processing" : "Pending",
            remark = payout.Remark,
            hasPayslip = !string.IsNullOrEmpty(payout.ExternalPayslipRef),
            payoutDetails = payout.PayoutDetails.Where(d => d.IsActive).Select(d => new
            {
                id = d.Id,
                payoutHeadId = d.PayoutHeadId,
                headName = d.PayoutHead.Name,
                dueAmount = d.DueAmount,
                taxDeduction = d.TaxDeduction,
                netAmount = d.NetAmount,
                remark = d.Remark,
            }).ToList(),
        });
    }

    /// <summary>
    /// Schedule-inspection form data: every active inspection head applicable to the
    /// vehicle's fuel type, merged with the vehicle's open schedules.
    /// </summary>
    public async Task<RequestResponse?> GetScheduleInspectionFormAsync(int vehicleId, CancellationToken ct = default)
    {
        var vehicle = await db.Set<Vehicle>().AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == vehicleId && !v.IsDeleted, ct);
        if (vehicle is null) return null;

        var heads = await db.Set<VehicleInspectionHead>().AsNoTracking()
            .Where(h => !h.IsDeleted && h.IsActive)
            .OrderBy(h => h.Name)
            .ToListAsync(ct);
        var fuelMappings = await db.Set<InspectionHeadFuelType>().AsNoTracking()
            .Select(m => new { m.VehicleInspectionHeadId, m.FuelTypeId })
            .ToListAsync(ct);
        var schedules = await db.Set<VehicleInspectionSchedule>().AsNoTracking()
            .Where(s => s.VehicleId == vehicleId && !s.IsDeleted
                && s.ServiceStatus != ServiceStatusEnum.Cancelled
                && s.ServiceStatus != ServiceStatusEnum.Completed)
            .ToListAsync(ct);

        var applicable = heads.Where(h =>
        {
            var fuelIds = fuelMappings.Where(m => m.VehicleInspectionHeadId == h.Id).Select(m => m.FuelTypeId).ToList();
            return fuelIds.Count == 0 || fuelIds.Contains(vehicle.FuelTypeId);
        }).ToList();

        var rows = applicable.Select(h =>
        {
            var open = schedules.Where(s => s.InspectionHeadId == h.Id)
                .OrderBy(s => s.DueDate).FirstOrDefault();
            return new
            {
                id = open?.Id,
                vehicleId,
                inspectionHeadName = h.Name,
                inspectionHeadId = h.Id,
                dueDate = open?.DueDate ?? vehicle.LastInspectionDate,
                amount = open?.Amount ?? 0m,
                serviceProvider = open?.ServiceProvider,
                serviceStatus = open?.ServiceStatus.ToString() ?? ServiceStatusEnum.Pending.ToString(),
                certificateRequired = h.CertificateRequired,
                isActive = open is not null,
            };
        }).ToList();

        var earliestDue = schedules.Select(s => (DateOnly?)s.DueDate).DefaultIfEmpty().Min()
            ?? DateOnly.FromDateTime(DateTime.UtcNow);
        return RequestResponse.Ok(data: new
        {
            vehicleId,
            vehicleNo = vehicle.VehicleNo,
            dueDate = earliestDue,
            heads = rows,
        });
    }

    // ==================== Paging helper ====================

    private static async Task<PagedGridResult<object>> PageAsync<T>(
        IQueryable<T> ordered, SearchParams q, CancellationToken ct)
        where T : class
    {
        var count = await ordered.CountAsync(ct);
        var rows = await ordered.Skip(q.Skip).Take(q.PageSize).ToListAsync(ct);
        return new PagedGridResult<object>
        {
            Count = count,
            HasNext = q.Skip + q.PageSize < count,
            HasPrevious = q.Skip > 0,
            Entities = rows.Cast<object>().ToList(),
        };
    }
}
