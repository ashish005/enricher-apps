using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Infra.Persistence;
using Shared.Infra.Persistence.DbContext.Helper;
using Shared.Infra;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;

namespace Tms.Infra.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext tenantContext, ILogger<AppDbContext> logger)
    : CoreDbContext(options, tenantContext, logger)
{
    private const string DefaultSchema = "tms";

    // Core TMS entities
    public DbSet<Rider> Riders => Set<Rider>();
    public DbSet<RideBooking> RideBookings => Set<RideBooking>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleModel> VehicleModels => Set<VehicleModel>();

    // Rental entities
    public DbSet<ServiceLocation> ServiceLocations => Set<ServiceLocation>();
    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<KycDocument> KycDocuments => Set<KycDocument>();
    public DbSet<RentalPlan> RentalPlans => Set<RentalPlan>();
    public DbSet<RentalVehicleModel> RentalVehicleModels => Set<RentalVehicleModel>();
    public DbSet<RentalVehicle> RentalVehicles => Set<RentalVehicle>();
    public DbSet<RentalAgreement> RentalAgreements => Set<RentalAgreement>();
    public DbSet<RentalRecharge> RentalRecharges => Set<RentalRecharge>();
    public DbSet<RentalPayment> RentalPayments => Set<RentalPayment>();
    public DbSet<RentalDamage> RentalDamages => Set<RentalDamage>();
    public DbSet<RenterKyc> RenterKycs => Set<RenterKyc>();
    public DbSet<RenterActivity> RenterActivities => Set<RenterActivity>();
    public DbSet<RenterReferral> RenterReferrals => Set<RenterReferral>();
    public DbSet<RenterNotification> RenterNotifications => Set<RenterNotification>();

    public string Schema => DefaultSchema;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.HasDefaultSchema(DefaultSchema);
        base.OnModelCreatingExtension(builder);

        // Rental entities
        builder.Entity<ServiceLocation>(b => b.ToTable("ServiceLocations", DefaultSchema));
        builder.Entity<DocumentType>(b => b.ToTable("DocumentTypes", DefaultSchema));
        builder.Entity<KycDocument>(b => b.ToTable("KycDocuments", DefaultSchema));
        builder.Entity<RentalPlan>(b => b.ToTable("RentalPlans", DefaultSchema));
        builder.Entity<RentalVehicleModel>(b => b.ToTable("RentalVehicleModels", DefaultSchema));
        builder.Entity<RentalVehicle>(b => b.ToTable("RentalVehicles", DefaultSchema));
        builder.Entity<RentalAgreement>(b => b.ToTable("RentalAgreements", DefaultSchema));
        builder.Entity<RentalRecharge>(b => b.ToTable("RentalRecharges", DefaultSchema));
        builder.Entity<RentalPayment>(b => b.ToTable("RentalPayments", DefaultSchema));
        builder.Entity<RentalDamage>(b => b.ToTable("RentalDamages", DefaultSchema));
        builder.Entity<RenterKyc>(b => b.ToTable("RenterKycs", DefaultSchema));
        builder.Entity<RenterActivity>(b => b.ToTable("RenterActivities", DefaultSchema));
        builder.Entity<RenterReferral>(b => b.ToTable("RenterReferrals", DefaultSchema));
        builder.Entity<RenterNotification>(b => b.ToTable("RenterNotifications", DefaultSchema));

        // Relationships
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

        builder.Entity<RenterKyc>()
            .HasOne(k => k.Renter).WithOne(r => r.Kyc).HasForeignKey<RenterKyc>(k => k.RenterId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<KycDocument>()
            .HasOne(d => d.RenterKyc).WithMany(k => k.Documents).HasForeignKey(d => d.RenterKycId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<KycDocument>()
            .HasOne(d => d.DocumentType).WithMany(t => t.Documents).HasForeignKey(d => d.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<KycDocument>()
            .HasOne(d => d.Renter).WithMany(r => r.KycDocuments).HasForeignKey(d => d.RenterId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RentalPlan>()
            .HasOne(p => p.VehicleModel).WithMany().HasForeignKey(p => p.VehicleModelId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RenterActivity>()
            .HasOne(a => a.Renter).WithMany(r => r.Activities).HasForeignKey(a => a.RenterId).OnDelete(DeleteBehavior.Cascade);

        builder.Entity<RenterReferral>()
            .HasOne(r => r.Referrer).WithMany(rider => rider.ReferralsMade).HasForeignKey(r => r.ReferrerRenterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RenterReferral>()
            .HasOne(r => r.Referee).WithMany(rider => rider.ReferralsReceived).HasForeignKey(r => r.RefereeRenterId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<RenterNotification>()
            .HasOne(n => n.Renter).WithMany(r => r.Notifications).HasForeignKey(n => n.RenterId).OnDelete(DeleteBehavior.Cascade);

        ApplyTenantQueryFilters(builder);
    }
}
