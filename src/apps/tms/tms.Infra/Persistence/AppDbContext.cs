using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using Shared.Infra.Persistence.DbContext;
using TMS.DomainEntities;
using TMS.DomainEntities.Admin;
using TMS.DomainEntities.Rental;
using TMS.DomainEntities.Tracker;

namespace TMS.Infra.Persistence;

/// <summary>
/// tms persistence context (schema "tms"). Tenant query filters are applied by the
/// shared CoreDbContext (fail-closed); explicit relationships below use Restrict/SetNull
/// (no cascade deletes across aggregates).
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger)
    : CoreDbContext(options, tenantContext, logger), IAppDbContext
{
    private const string DefaultSchema = "tms";

    public override string Schema => DefaultSchema;

    // Reference / tenancy (OrgBranch/OrgUser/OrgMember mapping entities are on CoreDbContext)
    public DbSet<MetricUnitType> MetricUnitTypes => Set<MetricUnitType>();
    // Fleet masters
    public DbSet<FuelType> FuelTypes => Set<FuelType>();
    public DbSet<VehicleType> VehicleTypes => Set<VehicleType>();
    public DbSet<VehicleManufacturer> VehicleManufacturers => Set<VehicleManufacturer>();
    public DbSet<VehicleModel> VehicleModels => Set<VehicleModel>();
    public DbSet<VehicleCertificateType> VehicleCertificateTypes => Set<VehicleCertificateType>();
    public DbSet<InsuranceCompany> InsuranceCompanies => Set<InsuranceCompany>();
    public DbSet<InsuranceType> InsuranceTypes => Set<InsuranceType>();
    public DbSet<LicenseType> LicenseTypes => Set<LicenseType>();
    public DbSet<ContractType> ContractTypes => Set<ContractType>();

    // Fleet operations
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleCertification> VehicleCertifications => Set<VehicleCertification>();
    public DbSet<Driver> Drivers => Set<Driver>();
    public DbSet<VehicleAssignment> VehicleAssignments => Set<VehicleAssignment>();
    public DbSet<VehicleContractor> VehicleContractors => Set<VehicleContractor>();

    // Inspections
    public DbSet<VehicleInspectionHead> VehicleInspectionHeads => Set<VehicleInspectionHead>();
    public DbSet<InspectionHeadFuelType> InspectionHeadFuelTypes => Set<InspectionHeadFuelType>();
    public DbSet<VehicleInspectionSchedule> VehicleInspectionSchedules => Set<VehicleInspectionSchedule>();
    public DbSet<VehicleInspection> VehicleInspections => Set<VehicleInspection>();
    public DbSet<VehicleInspectionDetail> VehicleInspectionDetails => Set<VehicleInspectionDetail>();

    // Trip sheets (duty ledger — not live GPS tracking)
    public DbSet<TripSheet> TripSheets => Set<TripSheet>();
    public DbSet<TripSheetLine> TripSheetLines => Set<TripSheetLine>();
    public DbSet<TripSheetLineHead> TripSheetLineHeads => Set<TripSheetLineHead>();
    public DbSet<TripSheetLineType> TripSheetLineTypes => Set<TripSheetLineType>();
    public DbSet<RideServiceProvider> RideServiceProviders => Set<RideServiceProvider>();
    public DbSet<TransportShift> TransportShifts => Set<TransportShift>();
    public DbSet<VehicleOperator> VehicleOperators => Set<VehicleOperator>();

    // Payouts
    public DbSet<DriverPayout> DriverPayouts => Set<DriverPayout>();
    public DbSet<DriverPayoutDetail> DriverPayoutDetails => Set<DriverPayoutDetail>();
    public DbSet<DriverPayoutHead> DriverPayoutHeads => Set<DriverPayoutHead>();
    public DbSet<DriverPayoutPlan> DriverPayoutPlans => Set<DriverPayoutPlan>();
    public DbSet<DriverPayoutPlanHead> DriverPayoutPlanHeads => Set<DriverPayoutPlanHead>();
    public DbSet<VehiclePayout> VehiclePayouts => Set<VehiclePayout>();
    public DbSet<VehiclePayoutDetail> VehiclePayoutDetails => Set<VehiclePayoutDetail>();
    public DbSet<VehiclePayoutHead> VehiclePayoutHeads => Set<VehiclePayoutHead>();
    public DbSet<VehiclePayoutPlan> VehiclePayoutPlans => Set<VehiclePayoutPlan>();
    public DbSet<VehiclePayoutPlanHead> VehiclePayoutPlanHeads => Set<VehiclePayoutPlanHead>();

    // Rental + rider
    public DbSet<Rider> Riders => Set<Rider>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<CustomerActivity> CustomerActivities => Set<CustomerActivity>();
    public DbSet<RideBooking> RideBookings => Set<RideBooking>();
    public DbSet<RideBookingType> RideBookingTypes => Set<RideBookingType>();
    public DbSet<ServiceLocation> ServiceLocations => Set<ServiceLocation>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<VerificationDocument> VerificationDocuments => Set<VerificationDocument>();
    public DbSet<RentalPlan> RentalPlans => Set<RentalPlan>();
    public DbSet<RentalVehicleModel> RentalVehicleModels => Set<RentalVehicleModel>();
    public DbSet<RentalVehicle> RentalVehicles => Set<RentalVehicle>();
    public DbSet<RentalAgreement> RentalAgreements => Set<RentalAgreement>();
    public DbSet<RentalRecharge> RentalRecharges => Set<RentalRecharge>();
    public DbSet<RentalPayment> RentalPayments => Set<RentalPayment>();
    public DbSet<RentalDamage> RentalDamages => Set<RentalDamage>();
    public DbSet<RenterIdentityVerification> RenterIdentityVerifications => Set<RenterIdentityVerification>();
    public DbSet<RenterActivity> RenterActivities => Set<RenterActivity>();
    public DbSet<RenterReferral> RenterReferrals => Set<RenterReferral>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<VehicleExchange> VehicleExchanges => Set<VehicleExchange>();

    // Automation + IoT
    public DbSet<IoTEvent> IoTEvents => Set<IoTEvent>();

    // Admin / audit
    public DbSet<StaffAccount> StaffAccounts => Set<StaffAccount>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);


        // Indexes
        builder.Entity<InspectionHeadFuelType>()
            .HasIndex(x => new { x.VehicleInspectionHeadId, x.FuelTypeId }).IsUnique();
        builder.Entity<RentalPayment>()
            .HasIndex(x => x.IdempotencyKey).IsUnique();

        // Rental fleet
        builder.Entity<RentalVehicle>()
            .HasOne(v => v.BaseVehicle).WithMany().HasForeignKey(v => v.VehicleId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<RentalVehicle>()
            .HasOne(v => v.Model).WithMany(m => m.Vehicles).HasForeignKey(v => v.RentalVehicleModelId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalVehicle>()
            .HasOne(v => v.Location).WithMany().HasForeignKey(v => v.ServiceLocationId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalVehicle>()
            .HasOne(v => v.AssignedRenter).WithMany().HasForeignKey(v => v.AssignedRenterId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<RentalVehicle>()
            .HasOne(v => v.ActiveAgreement).WithMany().HasForeignKey(v => v.ActiveAgreementId).OnDelete(DeleteBehavior.SetNull);

        builder.Entity<RentalAgreement>()
            .HasOne(a => a.Renter).WithMany(r => r.Agreements).HasForeignKey(a => a.RenterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalAgreement>()
            .HasOne(a => a.Model).WithMany(m => m.Agreements).HasForeignKey(a => a.RentalVehicleModelId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalAgreement>()
            .HasOne(a => a.Plan).WithMany(p => p.Agreements).HasForeignKey(a => a.RentalPlanId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<RentalAgreement>()
            .HasOne(a => a.AllottedVehicle).WithMany(v => v.AgreementHistory).HasForeignKey(a => a.AllottedVehicleId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<RentalAgreement>()
            .HasOne(a => a.PickupLocation).WithMany().HasForeignKey(a => a.PickupLocationId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<RentalAgreement>()
            .HasOne(a => a.DropoffLocation).WithMany().HasForeignKey(a => a.DropoffLocationId).OnDelete(DeleteBehavior.SetNull);

        builder.Entity<RentalRecharge>()
            .HasOne(r => r.Agreement).WithMany(a => a.Recharges).HasForeignKey(r => r.AgreementId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<RentalRecharge>()
            .HasOne(r => r.Renter).WithMany().HasForeignKey(r => r.RenterId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RentalPayment>()
            .HasOne(p => p.Renter).WithMany(r => r.Payments).HasForeignKey(p => p.RenterId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RentalDamage>()
            .HasOne(d => d.Agreement).WithMany(a => a.DamageRecords).HasForeignKey(d => d.AgreementId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalDamage>()
            .HasOne(d => d.Renter).WithMany(r => r.DamageRecords).HasForeignKey(d => d.RenterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RentalDamage>()
            .HasOne(d => d.Vehicle).WithMany(v => v.DamageRecords).HasForeignKey(d => d.VehicleId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RenterIdentityVerification>()
            .HasOne(k => k.Renter).WithOne(r => r.IdentityVerification).HasForeignKey<RenterIdentityVerification>(k => k.RenterId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<VerificationDocument>()
            .HasOne(d => d.IdentityVerification).WithMany(k => k.Documents).HasForeignKey(d => d.IdentityVerificationId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<VerificationDocument>()
            .HasOne(d => d.DocumentType).WithMany().HasForeignKey(d => d.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<VerificationDocument>()
            .HasOne(d => d.Renter).WithMany(r => r.VerificationDocuments).HasForeignKey(d => d.RenterId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RentalPlan>()
            .HasOne(p => p.VehicleModel).WithMany().HasForeignKey(p => p.VehicleModelId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RenterActivity>()
            .HasOne(a => a.Renter).WithMany(r => r.Activities).HasForeignKey(a => a.RenterId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RenterReferral>()
            .HasOne(r => r.Referrer).WithMany(rider => rider.ReferralsMade).HasForeignKey(r => r.ReferrerRenterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RenterReferral>()
            .HasOne(r => r.Referee).WithMany(rider => rider.ReferralsReceived).HasForeignKey(r => r.RefereeRenterId).OnDelete(DeleteBehavior.Restrict);

        // Trip sheets + bookings
        builder.Entity<TripSheetLine>()
            .HasOne(l => l.TripSheet).WithMany(t => t.Lines).HasForeignKey(l => l.TripSheetId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<TripSheetLine>()
            .HasOne(l => l.TripSheetLineHead).WithMany().HasForeignKey(l => l.TripSheetLineHeadId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RideBooking>()
            .HasOne(b => b.TripSheet).WithMany().HasForeignKey(b => b.TripSheetId).OnDelete(DeleteBehavior.SetNull);

        // Inspection applicability
        builder.Entity<InspectionHeadFuelType>()
            .HasOne(x => x.VehicleInspectionHead).WithMany().HasForeignKey(x => x.VehicleInspectionHeadId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<InspectionHeadFuelType>()
            .HasOne(x => x.FuelType).WithMany().HasForeignKey(x => x.FuelTypeId).OnDelete(DeleteBehavior.Restrict);

        // Availability overlay + service location branch anchor
        builder.Entity<ServiceLocation>()
            .HasOne<OrgBranch>().WithMany().HasForeignKey(x => x.OrgBranchId).OnDelete(DeleteBehavior.Restrict);

        // New production entities
        builder.Entity<Booking>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.Status });
        builder.Entity<Booking>()
            .HasIndex(x => x.IdempotencyKey).IsUnique();
        builder.Entity<Booking>()
            .HasIndex(x => new { x.RiderId, x.BookingDate });

        builder.Entity<VehicleExchange>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.AgreementId });

        builder.Entity<IoTEvent>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.EventType, x.ReceivedAt });
        builder.Entity<IoTEvent>()
            .HasIndex(x => x.EventRef).IsUnique();
        builder.Entity<IoTEvent>()
            .HasIndex(x => new { x.VehicleId, x.IsProcessed });

        builder.Entity<StaffAccount>()
            .HasIndex(x => new { x.OrgUnitId, x.OrgBranchId, x.ExternalSubject }).IsUnique();

        // Unique indexes on Code for all demo master data entities
        builder.Entity<FuelType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<VehicleType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<VehicleManufacturer>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<VehicleModel>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<MetricUnitType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<ContractType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<InsuranceType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<RideBookingType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<TransportShift>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<TripSheetLineType>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<TripSheetLineHead>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<VehicleInspectionHead>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<LicenseType>().HasIndex(x => new { x.OrgUnitId, x.Code, x.CountryId }).IsUnique();
        builder.Entity<VehicleCertificateType>().HasIndex(x => new { x.OrgUnitId, x.Code, x.CountryId }).IsUnique();
        builder.Entity<InsuranceCompany>().HasIndex(x => new { x.OrgUnitId, x.Code, x.CountryId }).IsUnique();
        builder.Entity<DriverPayoutHead>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<VehiclePayoutHead>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<DriverPayoutPlan>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<VehiclePayoutPlan>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<RentalPlan>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<RideServiceProvider>().HasIndex(x => new { x.OrgUnitId, x.Code }).IsUnique();
        builder.Entity<ServiceLocation>().HasIndex(x => new { x.OrgUnitId, x.Code, x.OrgBranchId }).IsUnique();

        base.OnModelCreating(builder);
    }
}
