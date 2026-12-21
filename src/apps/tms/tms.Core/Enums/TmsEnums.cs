namespace TMS.Enums;

public enum PayoutFrequencyEnum
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5
}

public enum PayoutBasisEnum
{
    Fixed = 1,
    ByBill = 2,
    PerKm = 3,
    PerDay = 4,
    PerBooking = 5,
    RevenueShare = 6,
    LeaseShare = 7
}

/// <summary>How a PerKm payout head consumes distance inputs.</summary>
public enum MileageModeEnum
{
    Total = 1,
    ExcessOnly = 2
}

/// <summary>Source rows for RevenueShare basis calculation.</summary>
public enum RevenueSourceEnum
{
    TrackerReceipts = 1,
    RentalPayments = 2,
    Both = 3
}

/// <summary>Optional RentalPlan include-flag gate for a payout head.</summary>
public enum PlanIncludeEnum
{
    Driver = 1,
    Energy = 2,
    Maintenance = 3,
    Insurance = 4
}

public enum InspectionStatusEnum
{
    NotStarted = 0,
    Pending = 1,
    InProgress = 2,
    Completed = 3,
    Failed = 4
}

public enum ServiceStatusEnum
{
    Pending = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public enum InspectionFrequencyEnum
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5
}

public enum MileageTypeEnum
{
    KmPerLitre = 1,
    KmPerKg = 2,
    LitresPer100Km = 3
}

public enum VehicleStatus
{
    Ready = 1,
    PendingInspection = 2,
    PendingService = 3,
    NeedsService = 4,
    UnderInspection = 5,
    UnderService = 6
}

// ==================== Rental Enums ====================

/// <summary>Type of rental agreement: short-term rent vs long-term lease.</summary>
public enum AgreementType
{
    Rent = 1,      // Short-term (days/weeks), daily rate
    Lease = 2      // Long-term (months/years), monthly rate
}

/// <summary>Customer type for rental agreements.</summary>
public enum CustomerType
{
    Rider = 1,        // Individual renter (EV, bike, car)
    Lessee = 2,       // Long-term lease customer
    CabPartner = 3,   // Cab/taxi operator
    FleetClient = 4   // Corporate fleet customer
}

/// <summary>Vehicle category for rental.</summary>
public enum VehicleCategory
{
    EvScooter = 1,
    EvBike = 2,
    Bike = 3,
    Scooter = 4,
    Car = 5,
    Suv = 6,
    Truck = 7,
    Cab = 8,
    TempoTraveller = 9,
    Bus = 10
}

/// <summary>Rental plan type.</summary>
public enum RentalPlanType
{
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Quarterly = 4,
    Yearly = 5,
    Custom = 6,
    Lease = 7
}

/// <summary>Status of rental agreement.</summary>
public enum RentalStatus
{
    Pending = 1,
    Confirmed = 2,
    Active = 3,
    Expired = 4,
    Completed = 5,
    Cancelled = 6,
    Terminated = 7,
    Overdue = 8
}

/// <summary>KYC verification status.</summary>
public enum IdentityVerificationStatus
{
    Pending = 1,
    Verified = 2,
    Rejected = 3,
    Expired = 4
}

/// <summary>IoT device state (for connected vehicles).</summary>
public enum IotState
{
    Locked = 1,
    Unlocked = 2,
    Offline = 3,
    Error = 4
}

/// <summary>Type of payment transaction.</summary>
public enum PaymentType
{
    InitialBooking = 1,
    SecurityDeposit = 2,
    Recharge = 3,
    DamageRecovery = 4,
    Refund = 5,
    LeaseInstallment = 6,
    LateFee = 7,
    ExcessMileage = 8,
    EarlyTerminationFee = 9
}

/// <summary>Payment status.</summary>
public enum PaymentStatus
{
    Pending = 1,
    Success = 2,
    Failed = 3,
    Refunded = 4,
    PartiallyRefunded = 5,
    Cancelled = 6
}

/// <summary>Damage settlement status.</summary>
public enum DamageSettlement
{
    Pending = 1,
    Partial = 2,
    Settled = 3,
    Waived = 4
}

/// <summary>Fleet vehicle availability status.</summary>
public enum FleetStatus
{
    Available = 1,
    Reserved = 2,
    Allotted = 3,
    UnderMaintenance = 4,
    Retired = 5
}

/// <summary>Referral status.</summary>
public enum ReferralStatus
{
    Pending = 1,
    Eligible = 2,
    Rewarded = 3,
    Expired = 4
}



// ==================== Lease / Notification Enums ====================

/// <summary>How lease installments are generated for an agreement.</summary>
public enum InstallmentGenerationMode
{
    Rolling = 1,
    UpfrontSchedule = 2
}

/// <summary>Who a generalized notification is addressed to.</summary>
public enum RecipientKind
{
    Rider = 1,
    Driver = 2,
    EmployeeSubject = 3,
    Customer = 4
}

/// <summary>Notification delivery channel.</summary>
public enum NotificationChannel
{
    App = 1,
    Sms = 2,
    Email = 3,
    Push = 4
}

/// <summary>Notification business type.</summary>
public enum NotificationType
{
    InspectionDue = 1,
    InspectionOverdue = 2,
    InspectionRepairRequired = 3,
    PayoutCalculated = 4,
    PayoutPaid = 5,
    IdentityVerificationExpiring = 6,
    DocumentExpiring = 7,
    PaymentConfirmed = 8,
    AccountSyncFailed = 9,
    AgreementOverdue = 10,
    LateFeeAccrued = 11,
    DepositRefund = 12,
    General = 99
}

/// <summary>Notification delivery state.</summary>
public enum NotificationDeliveryStatus
{
    Pending = 1,
    Delivered = 2,
    Failed = 3
}

// ==================== Booking Enums ====================

/// <summary>Lifecycle status of a booking.</summary>
public enum BookingStatus
{
    Pending = 1,
    Confirmed = 2,
    Assigned = 3,
    Active = 4,
    Completed = 5,
    Cancelled = 6,
    NoShow = 7,
    Expired = 8
}

// ==================== Automation Enums ====================

/// <summary>Status of an automated worker job execution.</summary>
public enum AutomationJobStatus
{
    Queued = 1,
    Running = 2,
    Completed = 3,
    Failed = 4,
    Retrying = 5,
    Cancelled = 6
}

/// <summary>Type of IoT event reported by a connected vehicle/device.</summary>
public enum IoTEventType
{
    Lock = 1,
    Unlock = 2,
    Heartbeat = 3,
    OdometerUpdate = 4,
    FuelLevelUpdate = 5,
    BatteryUpdate = 6,
    FaultCode = 7,
    GeofenceExit = 8,
    GeofenceEntry = 9,
    TamperDetected = 10,
    Offline = 11,
    BackOnline = 12
}

// ==================== Admin / Audit Enums ====================

/// <summary>Audited change action.</summary>
public enum AuditAction
{
    Create = 1,
    Update = 2,
    Delete = 3,
    Approve = 4,
    Reject = 5,
    Execute = 6
}

/// <summary>Staff account role.</summary>
public enum StaffRole
{
    Admin = 1,
    Operations = 2,
    Finance = 3,
    Support = 4,
    Viewer = 5
}
