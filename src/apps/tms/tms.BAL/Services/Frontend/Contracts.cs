namespace Tms.BAL.Services.Frontend;

/// <summary>
/// Query-string contract shared by the cavu transportation grids
/// (skip/take paging + optional code search + entity-specific filters).
/// </summary>
public sealed record SearchParams
{
    public int Skip { get; init; }
    public int Take { get; init; } = 25;
    public string? Code { get; init; }
    public int? VehicleId { get; init; }
    public string? TillDate { get; init; }

    public int PageSize => Math.Clamp(Take <= 0 ? 25 : Take, 1, 200);
    public string? Search => string.IsNullOrWhiteSpace(Code) ? null : Code.Trim();
}

/// <summary>Envelope matching the frontend CorePageResponse/CoreResponse contract.</summary>
public sealed class PagedGridResult<T>
{
    public bool IsSuccess { get; set; } = true;
    public string Message { get; set; } = string.Empty;
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }
    public long Count { get; set; }
    public List<T> Entities { get; set; } = new();
    public object? Data { get; set; }
}

/// <summary>Envelope for write/action endpoints (frontend RequestResponse).</summary>
public sealed class RequestResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Data { get; set; }

    public static RequestResponse Ok(string message = "", object? data = null)
        => new() { IsSuccess = true, Message = message, Data = data };

    public static RequestResponse Fail(string message)
        => new() { IsSuccess = false, Message = message };
}

// ==================== Save payloads (frontend serializer shapes) ====================

public sealed class VehicleSaveReq
{
    public int? Id { get; set; }
    public string? VehicleNo { get; set; }
    public double? Mileage { get; set; }
    public int? MileageType { get; set; }
    public string? RegistrationValidity { get; set; }
    public string? InsuranceNo { get; set; }
    public string? InsuranceValidity { get; set; }
    public bool IsDriveByOwner { get; set; }
    public int ModelId { get; set; }
    public int FuelTypeId { get; set; }
    public int? PlanId { get; set; }
    /// <summary>Frontend "report type" maps to tms TripSheetLineTypeId.</summary>
    public int? ReportTypeId { get; set; }
    public int? InsuranceCompanyId { get; set; }
    public int? InsuranceTypeId { get; set; }
    public Guid? ContractorId { get; set; }
    public int? ContractTypeId { get; set; }
    public decimal ContractAmount { get; set; }
    public int? InspectionFrequency { get; set; }
    public string? LastInspectionDate { get; set; }
    public string? LastServiceDate { get; set; }
    public int? VehicleStatus { get; set; }
    public int? RegistrationDocumentId { get; set; }
    public int? InsuranceDocumentId { get; set; }
}

public sealed class DriverSaveReq
{
    public Guid? Id { get; set; }
    public string? UserId { get; set; }
    public string? Name { get; set; }
    public string? FName { get; set; }
    public string? LName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Dob { get; set; }
    public string? DlNumber { get; set; }
    public string? DlValidity { get; set; }
    public int? DlDocumentId { get; set; }
    public string? Experience { get; set; }
    public string? InsuranceValidity { get; set; }
    public string? JoiningDate { get; set; }
    public int LicenseTypeId { get; set; }
    public int? ShiftId { get; set; }
    public int PlanId { get; set; }
}

public sealed class PlanHeadReq
{
    public int? Id { get; set; }
    public int HeadId { get; set; }
    public string? HeadName { get; set; }
    public decimal Amount { get; set; }
    public int BasedOn { get; set; }
    public int Frequency { get; set; }
    public bool IsActive { get; set; } = true;
    public int? Status { get; set; }
}

public sealed class DriverPayoutPlanSaveReq
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public bool IsDefault { get; set; }
    public int? PayoutFrequency { get; set; }
    public int? PayoutDay { get; set; }
    public int? WeekDay { get; set; }
    public List<PlanHeadReq> PlanHeads { get; set; } = new();
}

public sealed class VehiclePayoutPlanSaveReq
{
    public int? Id { get; set; }
    public string? Name { get; set; }
    public bool IsDefault { get; set; }
    public List<PlanHeadReq> PlanHeads { get; set; } = new();
}

public sealed class ScheduleHeadReq
{
    public int? Id { get; set; }
    public int InspectionHeadId { get; set; }
    public string? InspectionHeadName { get; set; }
    public string? DueDate { get; set; }
    public decimal? Amount { get; set; }
    public string? ServiceProvider { get; set; }
    public int? ServiceStatus { get; set; }
    public bool? CertificateRequired { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class ScheduleInspectionSaveReq
{
    public int VehicleId { get; set; }
    public string? VehicleNo { get; set; }
    public string? DueDate { get; set; }
    public List<ScheduleHeadReq> Heads { get; set; } = new();
}

public sealed class InspectionDetailReq
{
    public int? Id { get; set; }
    public int InspectionHeadId { get; set; }
    public string? InspectionHeadName { get; set; }
    public int? InspectionScheduleId { get; set; }
    public int? RateInspection { get; set; }
    public bool IsInspected { get; set; }
    public object? InspectionStatus { get; set; }
    public bool IsRepairRequired { get; set; }
    public string? Remark { get; set; }
}

public sealed class InspectionSaveReq
{
    public int? Id { get; set; }
    public int? VehicleId { get; set; }
    public string? VehicleNo { get; set; }
    public string? DueDate { get; set; }
    public object? InspectionStatus { get; set; }
    public string? InspectedById { get; set; }
    public string? InspectedByName { get; set; }
    public List<InspectionDetailReq> Details { get; set; } = new();
}
