using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Shared.Core;
using TMS.DomainEntities;
using TMS.DomainEntities.Admin;
using TMS.DomainEntities.Rental;
using TMS.DomainEntities.Tracker;
using TMS.Enums;

namespace TMS.BAL.Services;

public sealed partial class SeedTenantService
{
    private static readonly Guid SystemUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public async Task SeedDemoDataAsync(SeedTenantReq request, CancellationToken ct = default)
    {
        if (!request.EnableDemo)
        {
            logger.LogDebug("Demo data seeding disabled (EnableDemo=false) for org {OrgId}", request.OrgId);
            return;
        }

        var orgId = request.OrgId;
        var branchId = request.OrgBranchId;
        var now = DateTimeOffset.UtcNow;
        var rng = new Random(42);

        // ---- Lookup dictionaries (must already be seeded by catalog seeders) ----
        var vehicleTypes = await db.Set<VehicleType>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var manufacturers = await db.Set<VehicleManufacturer>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var fuelTypes = await db.Set<FuelType>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var models = await db.Set<VehicleModel>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).Include(m => m.VehicleType).Include(m => m.FuelType).ToListAsync(ct);
        var contractTypes = await db.Set<ContractType>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var insuranceCos = await db.Set<InsuranceCompany>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var insuranceTypes = await db.Set<InsuranceType>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var driverPlans = await db.Set<DriverPayoutPlan>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var licenseTypes = await db.Set<LicenseType>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var shifts = await db.Set<TransportShift>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var vehiclePayoutPlans = await db.Set<VehiclePayoutPlan>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var rideBookingTypes = await db.Set<RideBookingType>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var serviceLocations = await db.Set<ServiceLocation>().Where(x => x.OrgUnitId == orgId && x.OrgBranchId == branchId && !x.IsDeleted).ToListAsync(ct);
        var rentalPlans = await db.Set<RentalPlan>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).Include(p => p.VehicleModel).ToListAsync(ct);
        var rideServiceProviders = await db.Set<RideServiceProvider>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);
        var rentalVehicleModels = await db.Set<RentalVehicleModel>().Where(x => x.OrgUnitId == orgId && !x.IsDeleted).ToListAsync(ct);

        if (!models.Any() || !serviceLocations.Any())
        {
            logger.LogWarning("Skipping demo data: prerequisite masters not seeded for org {OrgId}", orgId);
            return;
        }

        // ---- Rental vehicle models (wrap base models; used by rentals/agreements) ----
        var rentalModelIds = await db.Set<RentalVehicleModel>()
            .Where(x => x.OrgUnitId == orgId && !x.IsDeleted)
            .Select(x => x.VehicleModelId)
            .Distinct()
            .ToListAsync(ct);
        foreach (var model in models)
        {
            if (rentalModelIds.Contains(model.Id)) continue;
            db.Set<RentalVehicleModel>().Add(new RentalVehicleModel
            {
                VehicleModelId = model.Id,
                RentalName = model.Name,
                Category = (VehicleCategory)(rng.Next(1, 11)),
                DefaultSecurityDeposit = rng.Next(1000, 25000),
                Seats = rng.Next(2, 8),
                FuelType = model.FuelType?.Name,
                Transmission = rng.Next(0, 2) == 0 ? "Automatic" : "Manual",
                HasAc = rng.Next(0, 2) == 0,
                HasIot = true,
                RequiresDriver = rng.Next(0, 4) == 0,
                LuggageCapacity = rng.Next(1, 5),
                ImageUrl = null,
                Features = null,
                OrgUnitId = orgId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-180)
            });
            rentalModelIds.Add(model.Id);
        }
        await db.SaveChangesAsync(ct);
        rentalVehicleModels = await db.Set<RentalVehicleModel>()
            .Where(x => x.OrgUnitId == orgId && !x.IsDeleted)
            .ToListAsync(ct);

        // ---- Staff accounts (Employee portal) ----
        var staffSeed = new[]
        {
            ("Aditya Rao", "aditya.rao@tmsdemo.in", StaffRole.Admin),
            ("Priya Mehta", "priya.mehta@tmsdemo.in", StaffRole.Operations),
            ("Rohit Verma", "rohit.verma@tmsdemo.in", StaffRole.Finance),
            ("Sneha Iyer", "sneha.iyer@tmsdemo.in", StaffRole.Support),
            ("Karan Singh", "karan.singh@tmsdemo.in", StaffRole.Viewer),
        };
        foreach (var (name, email, role) in staffSeed)
        {
            var exists = await db.Set<StaffAccount>().AnyAsync(s => s.OrgUnitId == orgId && s.EmailId == email && !s.IsDeleted, ct);
            if (exists) continue;
            db.Set<StaffAccount>().Add(new StaffAccount
            {
                ExternalSubject = $"staff:{email}",
                EmailId = email,
                FullName = name,
                MobileNo = $"9{rng.Next(100000000, 999999999)}",
                Role = role,
                OrgUnitId = orgId,
                OrgBranchId = branchId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-30)
            });
        }
        await db.SaveChangesAsync(ct);

        // ---- Vehicle contractors ----
        var contractorNames = new[] { "BlueFleet Logistics", "GreenRide Fleet Pvt Ltd", "MetroWheels Contracting", "UrbanMove Transport", "SwiftHaul Carriers" };
        var contractors = new List<VehicleContractor>();
        foreach (var cn in contractorNames)
        {
            var exists = await db.Set<VehicleContractor>().AnyAsync(c => c.OrgUnitId == orgId && c.Name == cn && !c.IsDeleted, ct);
            if (exists) continue;
            var c = new VehicleContractor
            {
                Id = Guid.NewGuid(),
                ExternalSubject = $"contractor:{cn.ToLower().Replace(' ', '-')}",
                Name = cn,
                EmailId = $"ops@{cn.ToLower().Replace(" ", "")}.com",
                MobileNo = $"9{rng.Next(100000000, 999999999)}",
                OrgUnitId = orgId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-60)
            };
            db.Set<VehicleContractor>().Add(c);
            contractors.Add(c);
        }
        await db.SaveChangesAsync(ct);
        contractors = contractors.Any() ? contractors : await db.Set<VehicleContractor>().Where(c => c.OrgUnitId == orgId && !c.IsDeleted).ToListAsync(ct);

        // ---- Vehicles (Employee portal fleet grid) ----
        var vehicleList = new List<Vehicle>();
        var usedVehicleNos = new HashSet<string>();
        for (int i = 0; i < 40; i++)
        {
            string vehicleNo;
            do { vehicleNo = $"MH{rng.Next(1, 100):D2}{(char)('A' + rng.Next(0, 26))}{(char)('A' + rng.Next(0, 26))}{rng.Next(1000, 9999):D4}"; } while (!usedVehicleNos.Add(vehicleNo));
            var exists = await db.Set<Vehicle>().AnyAsync(v => v.OrgUnitId == orgId && v.VehicleNo == vehicleNo && !v.IsDeleted, ct);
            if (exists) continue;
            var model = models[rng.Next(models.Count)];
            var contractor = contractors[rng.Next(contractors.Count)];
            var status = (VehicleStatus)rng.Next(1, 7);
            var v = new Vehicle
            {
                ContractorId = contractor.Id,
                ContractTypeId = contractTypes.Any() ? contractTypes[rng.Next(contractTypes.Count)].Id : (int?)null,
                ContractAmount = contractTypes.Any() ? (decimal)rng.Next(20000, 80000) : 0,
                ManagerExternalSubject = $"staff:{staffSeed[rng.Next(staffSeed.Length)].Item2}",
                InspectionFrequency = (InspectionFrequencyEnum)rng.Next(1, 6),
                LastInspectionDate = DateOnly.FromDateTime(now.AddDays(-rng.Next(1, 90)).DateTime),
                LastServiceDate = DateOnly.FromDateTime(now.AddDays(-rng.Next(1, 60)).DateTime),
                IsUnderInspection = rng.Next(0, 10) < 2,
                IsUnderService = rng.Next(0, 10) < 2,
                VehicleStatus = status,
                VehicleNo = vehicleNo,
                RegistrationValidity = DateOnly.FromDateTime(now.AddMonths(rng.Next(1, 24)).DateTime),
                ModelId = model.Id,
                FuelTypeId = model.FuelTypeId,
                Mileage = rng.Next(5, 40) + rng.NextDouble(),
                MileageType = (MileageTypeEnum)rng.Next(1, 4),
                PlanId = vehiclePayoutPlans.Any() ? vehiclePayoutPlans[rng.Next(vehiclePayoutPlans.Count)].Id : (int?)null,
                TripSheetLineTypeId = null,
                InsuranceNo = $"IN-{rng.Next(100000, 999999)}",
                InsuranceValidity = DateOnly.FromDateTime(now.AddMonths(rng.Next(1, 18)).DateTime),
                InsuranceCompanyId = insuranceCos.Any() ? insuranceCos[rng.Next(insuranceCos.Count)].Id : (int?)null,
                InsuranceTypeId = insuranceTypes.Any() ? insuranceTypes[rng.Next(insuranceTypes.Count)].Id : (int?)null,
                RegistrationDocumentId = rng.Next(1, 1000),
                InsuranceDocumentId = rng.Next(1, 1000),
                IsDriveByOwner = rng.Next(0, 2) == 0,
                OrgUnitId = orgId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-rng.Next(1, 180))
            };
            db.Set<Vehicle>().Add(v);
            vehicleList.Add(v);
            if (vehicleList.Count % 10 == 0) await db.SaveChangesAsync(ct);
        }
        await db.SaveChangesAsync(ct);
        vehicleList = vehicleList.Any() ? vehicleList : await db.Set<Vehicle>().Where(v => v.OrgUnitId == orgId && !v.IsDeleted).ToListAsync(ct);

        // ---- Drivers (Employee portal driver grid) ----
        var driverList = new List<Driver>();
        if (driverPlans.Any() && licenseTypes.Any())
        {
            var driverNames = new[] { "Amit Sharma", "Sunita Patel", "Rajesh Kumar", "Kavita Nair", "Manoj Reddy", "Divya Joshi", "Suresh Yadav", "Pooja Singh", "Vikram Malhotra", "Anita Desai" };
            for (int i = 0; i < 25; i++)
            {
                var dlNo = $"DL{rng.Next(100000000, 999999999)}";
                var exists = await db.Set<Driver>().AnyAsync(d => d.OrgUnitId == orgId && d.LicenseNumber == dlNo && !d.IsDeleted, ct);
                if (exists) continue;
                var d = new Driver
                {
                    Id = Guid.NewGuid(),
                    ExternalSubject = $"driver:{dlNo}",
                    FullName = driverNames[i % driverNames.Length] + (i >= driverNames.Length ? $" {i}" : ""),
                    EmailId = $"driver{i}@tmsdemo.in",
                    MobileNo = $"9{rng.Next(100000000, 999999999)}",
                    PlanId = driverPlans[rng.Next(driverPlans.Count)].Id,
                    LicenseTypeId = licenseTypes[rng.Next(licenseTypes.Count)].Id,
                    LicenseNumber = dlNo,
                    LicenseValidity = DateOnly.FromDateTime(now.AddYears(rng.Next(1, 5)).DateTime),
                    LicenseDocumentId = rng.Next(1, 1000),
                    ShiftId = shifts.Any() ? shifts[rng.Next(shifts.Count)].Id : null,
                    Experience = rng.Next(1, 15),
                    InsuranceValidity = DateOnly.FromDateTime(now.AddMonths(rng.Next(1, 18)).DateTime),
                    JoiningDate = DateOnly.FromDateTime(now.AddDays(-rng.Next(30, 700)).DateTime),
                    OrgUnitId = orgId,
                    CreatedBy = SystemUserId,
                    CreatedDate = now.AddDays(-rng.Next(1, 300))
                };
                db.Set<Driver>().Add(d);
                driverList.Add(d);
            }
            await db.SaveChangesAsync(ct);
        }
        driverList = driverList.Any() ? driverList : await db.Set<Driver>().Where(d => d.OrgUnitId == orgId && !d.IsDeleted).ToListAsync(ct);

        // ---- Riders (Rider portal) ----
        var riderList = new List<Rider>();
        var riderNames = new[] { "Arjun Mehta", "Kavya Iyer", "Rohan Das", "Sneha Rao", "Vikram Joshi", "Neha Agarwal", "Aditi Sharma", "Rahul Nair", "Ishaan Kapoor", "Diya Menon" };
        for (int i = 0; i < 30; i++)
        {
            var mobile = $"9{rng.Next(100000000, 999999999)}";
            var exists = await db.Set<Rider>().AnyAsync(r => r.OrgUnitId == orgId && r.MobileNo == mobile && !r.IsDeleted, ct);
            if (exists) continue;
            var r = new Rider
            {
                Id = Guid.NewGuid(),
                ExternalSubject = $"rider:{mobile}",
                Name = riderNames[i % riderNames.Length] + (i >= riderNames.Length ? $" {i}" : ""),
                MobileNo = mobile,
                EmailId = $"rider{i}@tmsdemo.in",
                City = new[] { "Bangalore", "Mumbai", "Delhi", "Gurgaon", "Pune", "Hyderabad" }[rng.Next(6)],
                LocationLabel = "Zone A",
                LocationConsent = true,
                ContactsConsent = true,
                ConsentUpdatedAt = now.AddDays(-rng.Next(1, 90)),
                ReferralCode = $"REF{rng.Next(1000, 9999)}",
                RegistrationDate = now.AddDays(-rng.Next(1, 365)),
                OrgUnitId = orgId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-rng.Next(1, 365))
            };
            db.Set<Rider>().Add(r);
            riderList.Add(r);
        }
        await db.SaveChangesAsync(ct);
        riderList = riderList.Any() ? riderList : await db.Set<Rider>().Where(r => r.OrgUnitId == orgId && !r.IsDeleted).ToListAsync(ct);

        // ---- Customers (Customer portal) ----
        var customerList = new List<Customer>();
        var customerNames = new[] { "Rohan Mehra", "Ananya Das", "Siddharth Rao", "Isha Kapoor", "Kunal Verma", "Meera Nair", "Arun Kumar", "Sonal Gupta", "Tarun Joshi", "Riya Malhotra" };
        for (int i = 0; i < 20; i++)
        {
            var mobile = $"9{rng.Next(100000000, 999999999)}";
            var exists = await db.Set<Customer>().AnyAsync(c => c.OrgUnitId == orgId && c.MobileNo == mobile && !c.IsDeleted, ct);
            if (exists) continue;
            var c = new Customer
            {
                Id = Guid.NewGuid(),
                ExternalSubject = $"customer:{mobile}",
                Name = customerNames[i % customerNames.Length] + (i >= customerNames.Length ? $" {i}" : ""),
                MobileNo = mobile,
                EmailId = $"customer{i}@tmsdemo.in",
                City = new[] { "Bangalore", "Mumbai", "Delhi", "Gurgaon", "Pune", "Hyderabad" }[rng.Next(6)],
                LocationLabel = "Zone B",
                LocationConsent = true,
                ContactsConsent = true,
                ConsentUpdatedAt = now.AddDays(-rng.Next(1, 90)),
                ReferralCode = $"CUSTREF{rng.Next(1000, 9999)}",
                RegistrationDate = now.AddDays(-rng.Next(1, 365)),
                OrgUnitId = orgId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-rng.Next(1, 365))
            };
            db.Set<Customer>().Add(c);
            customerList.Add(c);
        }
        await db.SaveChangesAsync(ct);
        customerList = customerList.Any() ? customerList : await db.Set<Customer>().Where(c => c.OrgUnitId == orgId && !c.IsDeleted).ToListAsync(ct);

        // ---- Rental vehicles (rental fleet) ----
        var rentalVehicleList = new List<RentalVehicle>();
        var usedRegs = new HashSet<string>();
        for (int i = 0; i < 30; i++)
        {
            var regNo = $"KA05{rng.Next(1000, 9999):D4}";
            if (!usedRegs.Add(regNo)) continue;
            var exists = await db.Set<RentalVehicle>().AnyAsync(rv => rv.OrgUnitId == orgId && rv.RegistrationNumber == regNo && !rv.IsDeleted, ct);
            if (exists) continue;
            var location = serviceLocations[rng.Next(serviceLocations.Count)];
            var rvm = rentalVehicleModels.Any() ? rentalVehicleModels[rng.Next(rentalVehicleModels.Count)] : null;
            var baseVehicle = vehicleList.Any() ? vehicleList[rng.Next(vehicleList.Count)] : null;
            var rv = new RentalVehicle
            {
                VehicleId = baseVehicle?.Id,
                RentalVehicleModelId = rvm?.Id ?? 1,
                ServiceLocationId = location.Id,
                FleetCode = $"FLT-{i + 1:D3}",
                RegistrationNumber = regNo,
                OdometerKm = rng.Next(5000, 150000),
                BatteryHealthPct = rng.Next(60, 101),
                FuelLevelPct = rng.Next(20, 101),
                IotDeviceId = $"IOT-{rng.Next(10000, 99999)}",
                IotState = (IotState)rng.Next(1, 4),
                FleetStatus = (FleetStatus)rng.Next(1, 6),
                ConditionNotes = "Good condition",
                Photos = null,
                AssignedRenterId = null,
                ActiveAgreementId = null,
                LastMaintenanceDate = DateOnly.FromDateTime(now.AddDays(-rng.Next(1, 90)).DateTime),
                NextMaintenanceDate = DateOnly.FromDateTime(now.AddDays(rng.Next(1, 90)).DateTime),
                InsuranceExpiryDate = DateOnly.FromDateTime(now.AddMonths(rng.Next(1, 18)).DateTime),
                RegistrationExpiryDate = DateOnly.FromDateTime(now.AddMonths(rng.Next(1, 24)).DateTime),
                PermitExpiryDate = DateOnly.FromDateTime(now.AddMonths(rng.Next(1, 24)).DateTime),
                OrgUnitId = orgId,
                OrgBranchId = branchId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-rng.Next(1, 200))
            };
            db.Set<RentalVehicle>().Add(rv);
            rentalVehicleList.Add(rv);
        }
        await db.SaveChangesAsync(ct);
        rentalVehicleList = rentalVehicleList.Any() ? rentalVehicleList : await db.Set<RentalVehicle>().Where(rv => rv.OrgUnitId == orgId && !rv.IsDeleted).ToListAsync(ct);

        // ---- Rental agreements (Customer portal - My Bookings / Documents) ----
        var agreementList = new List<RentalAgreement>();
        for (int i = 0; i < 25; i++)
        {
            var rider = riderList[rng.Next(riderList.Count)];
            var location = serviceLocations[rng.Next(serviceLocations.Count)];
            var plan = rentalPlans.Any() ? rentalPlans[rng.Next(rentalPlans.Count)] : null;
            var rv = rentalVehicleList.Any() ? rentalVehicleList[rng.Next(rentalVehicleList.Count)] : null;
            var refNo = $"RA-2026-{rng.Next(1000, 9999)}";
            var exists = await db.Set<RentalAgreement>().AnyAsync(a => a.OrgUnitId == orgId && a.AgreementRef == refNo && !a.IsDeleted, ct);
            if (exists) continue;
            var type = (AgreementType)rng.Next(1, 3);
            var duration = type == AgreementType.Lease ? rng.Next(6, 25) : rng.Next(1, 15);
            var rate = plan?.Rate ?? rng.Next(500, 5000);
            var deposit = plan?.SecurityDeposit ?? rng.Next(1000, 10000);
            var status = (RentalStatus)rng.Next(1, 9);
            var startAt = now.AddDays(-rng.Next(1, 120));
            var expiryAt = type == AgreementType.Lease ? startAt.AddMonths(duration) : startAt.AddDays(duration);
            var a = new RentalAgreement
            {
                AgreementRef = refNo,
                AgreementType = type,
                CustomerType = CustomerType.Rider,
                RenterId = rider.Id,
                RentalVehicleModelId = rv?.RentalVehicleModelId ?? 1,
                RentalPlanId = plan?.Id,
                Duration = duration,
                DurationUnit = type == AgreementType.Lease ? "months" : "days",
                Rate = rate,
                SecurityDeposit = deposit,
                TotalPayable = rate * duration + deposit,
                TermsAccepted = true,
                CurrencyCode = "INR",
                PaymentStatus = PaymentStatus.Success,
                TransactionId = $"TXN-{rng.Next(100000, 999999)}",
                AgreementStatus = status,
                InstallmentGenerationMode = InstallmentGenerationMode.Rolling,
                AllottedVehicleId = rv?.Id,
                AllottedRegNumber = rv?.RegistrationNumber,
                AllottedFleetCode = rv?.FleetCode,
                AssignedDriverId = driverList.Any() ? (rng.Next(0, 2) == 0 ? driverList[rng.Next(driverList.Count)].Id : null) : null,
                PickupLocationId = location.Id,
                DropoffLocationId = location.Id,
                PickupAt = startAt.AddHours(-1),
                DropoffAt = null,
                AgreementDate = startAt,
                StartAt = startAt,
                ExpiryAt = expiryAt,
                CompletedAt = status == RentalStatus.Completed ? expiryAt.AddDays(-1) : null,
                AllotmentCondition = "Good",
                ExchangeHistory = null,
                RemindersSent = null,
                IotEvents = null,
                TerminationDetails = null,
                EarlyTerminationFeePct = null,
                TerminationReason = null,
                TerminationFeeAmount = null,
                TerminatedAt = null,
                LateFeeAccrued = status == RentalStatus.Overdue ? rng.Next(100, 2000) : 0m,
                DepositRefundStatus = status == RentalStatus.Completed ? "Refunded" : "None",
                IncludedMileageKm = rng.Next(100, 500),
                ExcessMileageRate = 15m,
                TotalMileageUsedKm = rng.Next(50, 400),
                PickupOdometerKm = rv?.OdometerKm,
                DropoffOdometerKm = rv?.OdometerKm + rng.Next(50, 300),
                PickupFuelLevelPct = rng.Next(40, 101),
                DropoffFuelLevelPct = rng.Next(20, 100),
                OrgUnitId = orgId,
                OrgBranchId = branchId,
                CreatedBy = SystemUserId,
                CreatedDate = startAt
            };
            db.Set<RentalAgreement>().Add(a);
            agreementList.Add(a);
        }
        await db.SaveChangesAsync(ct);
        agreementList = agreementList.Any() ? agreementList : await db.Set<RentalAgreement>().Where(a => a.OrgUnitId == orgId && !a.IsDeleted).ToListAsync(ct);

        // ---- Bookings (Customer portal - My Bookings) ----
        for (int i = 0; i < 30; i++)
        {
            var renter = riderList[rng.Next(riderList.Count)];
            var refNo = $"BK-2026-{rng.Next(1000, 9999)}";
            var exists = await db.Set<Booking>().AnyAsync(b => b.OrgUnitId == orgId && b.BookingRef == refNo && !b.IsDeleted, ct);
            if (exists) continue;
            var bType = rideBookingTypes.Any() ? rideBookingTypes[rng.Next(rideBookingTypes.Count)].Id : 1;
            var b = new Booking
            {
                BookingRef = refNo,
                IdempotencyKey = Guid.NewGuid().ToString("N"),
                RiderId = renter.Id,
                CustomerId = null,
                BookingTypeId = bType,
                VehicleId = null,
                RentalAgreementId = agreementList.Any() ? (rng.Next(0, 2) == 0 ? agreementList[rng.Next(agreementList.Count)].Id : null) : null,
                RideBookingId = null,
                Status = (BookingStatus)rng.Next(1, 8),
                LocationFrom = serviceLocations[rng.Next(serviceLocations.Count)].Name,
                LocationTo = serviceLocations[rng.Next(serviceLocations.Count)].Name,
                BookingDate = now.AddDays(-rng.Next(1, 60)),
                StartAt = null,
                EndAt = null,
                PickupLocationId = serviceLocations[rng.Next(serviceLocations.Count)].Id,
                DropoffLocationId = serviceLocations[rng.Next(serviceLocations.Count)].Id,
                TravelDistance = rng.Next(5, 200) + rng.NextDouble(),
                IsRoundTrip = rng.Next(0, 2) == 0,
                Amount = rng.Next(200, 5000),
                CurrencyCode = "INR",
                PaymentStatus = PaymentStatus.Success,
                ConfirmationCode = $"CONF{rng.Next(10000, 99999)}",
                Notes = null,
                SourceChannel = "app",
                SourceReference = null,
                OrgUnitId = orgId,
                OrgBranchId = branchId,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-rng.Next(1, 60))
            };
            db.Set<Booking>().Add(b);
        }
        await db.SaveChangesAsync(ct);

        // ---- Ride bookings (Rider portal - My Bookings) ----
        for (int i = 0; i < 25; i++)
        {
            var rider = riderList[rng.Next(riderList.Count)];
            var rb = new RideBooking
            {
                OrgUnitId = orgId,
                RiderId = rider.Id,
                ParentId = null,
                BookingTypeId = rideBookingTypes.Any() ? rideBookingTypes[rng.Next(rideBookingTypes.Count)].Id : 1,
                TripSheetId = null,
                BookingDate = now.AddDays(-rng.Next(1, 60)),
                TravelDateFrom = now.AddDays(-rng.Next(1, 60)).AddHours(rng.Next(8, 20)),
                TravelDateTo = now.AddDays(-rng.Next(1, 60)).AddHours(rng.Next(8, 20)).AddHours(2),
                LocationFrom = serviceLocations[rng.Next(serviceLocations.Count)].Name,
                LocationTo = serviceLocations[rng.Next(serviceLocations.Count)].Name,
                TravelDistance = rng.Next(2, 80) + rng.NextDouble(),
                IncludeRoundTrip = rng.Next(0, 2) == 0,
                CreatedBy = SystemUserId,
                CreatedDate = now.AddDays(-rng.Next(1, 60))
            };
            db.Set<RideBooking>().Add(rb);
        }
        await db.SaveChangesAsync(ct);

        // ---- Driver payouts (Employee portal - Driver Payouts) ----
        var driverPayoutList = new List<DriverPayout>();
        if (driverList.Any())
        {
            for (int i = 0; i < 40; i++)
            {
                var driver = driverList[rng.Next(driverList.Count)];
                var month = rng.Next(1, 13);
                var year = rng.Next(2025, 2027);
                var idemKey = $"DP-{orgId}-{driver.Id}-{year}-{month}";
                var exists = await db.Set<DriverPayout>().AnyAsync(p => p.OrgUnitId == orgId && p.IdempotencyKey == idemKey && !p.IsDeleted, ct);
                if (exists) continue;
                var dueAmount = rng.Next(15000, 60000);
                var paidAmount = rng.Next(0, 100) < 80 ? dueAmount : rng.Next(0, dueAmount);
                var dp = new DriverPayout
                {
                    OrgUnitId = orgId,
                    DriverId = driver.Id,
                    Month = month,
                    Year = year,
                    OtherDeduction = rng.Next(0, 5000),
                    OtherPayble = rng.Next(0, 3000),
                    DueDate = DateOnly.FromDateTime(new DateTime(year, month, 1).AddMonths(1).AddDays(-5)),
                    PaidDate = paidAmount > 0 ? now.AddDays(-rng.Next(1, 30)) : null,
                    ConfirmedPaidAmount = paidAmount,
                    Mode = PaymentMethod.Online,
                    PayoutStatus = paidAmount >= dueAmount ? "ConfirmedPaid" : "Calculated",
                    IdempotencyKey = idemKey,
                    ExternalPaymentRef = paidAmount > 0 ? $"EXT-{rng.Next(100000, 999999)}" : null,
                    ExternalVoucherRef = null,
                    ExternalPayslipRef = paidAmount > 0 ? $"PSL-{rng.Next(10000, 99999)}" : null,
                    Remark = "Monthly payout",
                    CreatedBy = SystemUserId,
                    CreatedDate = now.AddDays(-rng.Next(1, 90))
                };
                db.Set<DriverPayout>().Add(dp);
                driverPayoutList.Add(dp);
            }
            await db.SaveChangesAsync(ct);

            // Driver payout details
            var payoutHeads = await db.Set<DriverPayoutHead>().Where(h => h.OrgUnitId == orgId && !h.IsDeleted).ToListAsync(ct);
            foreach (var dp in driverPayoutList)
            {
                foreach (var head in payoutHeads.Take(4))
                {
                    var due = rng.Next(2000, 15000);
                    var tax = due * 0.1m;
                    db.Set<DriverPayoutDetail>().Add(new DriverPayoutDetail
                    {
                        OrgUnitId = orgId,
                        PayoutId = dp.Id,
                        PayoutHeadId = head.Id,
                        DueAmount = due,
                        TaxDeduction = tax,
                        NetAmount = due - tax,
                        BasisValue = rng.Next(100, 1000),
                        BasisUnit = "km",
                        Remark = head.Name,
                        CreatedBy = SystemUserId,
                        CreatedDate = now.AddDays(-rng.Next(1, 90))
                    });
                }
            }
            await db.SaveChangesAsync(ct);
        }

        // ---- Vehicle payouts (Employee portal - Vehicle Payouts) ----
        var vehiclePayoutList = new List<VehiclePayout>();
        if (vehicleList.Any())
        {
            for (int i = 0; i < 30; i++)
            {
                var vehicle = vehicleList[rng.Next(vehicleList.Count)];
                var month = rng.Next(1, 13);
                var year = rng.Next(2025, 2027);
                var idemKey = $"VP-{orgId}-{vehicle.Id}-{year}-{month}";
                var exists = await db.Set<VehiclePayout>().AnyAsync(p => p.OrgUnitId == orgId && p.IdempotencyKey == idemKey && !p.IsDeleted, ct);
                if (exists) continue;
                var dueAmount = rng.Next(20000, 80000);
                var paidAmount = rng.Next(0, 100) < 70 ? dueAmount : rng.Next(0, dueAmount);
                var vp = new VehiclePayout
                {
                    OrgUnitId = orgId,
                    VehicleId = vehicle.Id,
                    Month = month,
                    Year = year,
                    DueDate = DateOnly.FromDateTime(new DateTime(year, month, 1).AddMonths(1).AddDays(-5)),
                    OtherDeduction = rng.Next(0, 5000),
                    OtherPayble = rng.Next(0, 3000),
                    PaidDate = paidAmount > 0 ? now.AddDays(-rng.Next(1, 30)) : null,
                    ConfirmedPaidAmount = paidAmount,
                    Mode = PaymentMethod.Online,
                    PayoutStatus = paidAmount >= dueAmount ? "ConfirmedPaid" : "Calculated",
                    IdempotencyKey = idemKey,
                    ExternalPaymentRef = paidAmount > 0 ? $"EXT-{rng.Next(100000, 999999)}" : null,
                    ExternalVoucherRef = null,
                    ExternalPayslipRef = paidAmount > 0 ? $"VPSL-{rng.Next(10000, 99999)}" : null,
                    Remark = "Vehicle monthly payout",
                    CreatedBy = SystemUserId,
                    CreatedDate = now.AddDays(-rng.Next(1, 90))
                };
                db.Set<VehiclePayout>().Add(vp);
                vehiclePayoutList.Add(vp);
            }
            await db.SaveChangesAsync(ct);

            // Vehicle payout details
            var vehiclePayoutHeads = await db.Set<VehiclePayoutHead>().Where(h => h.OrgUnitId == orgId && !h.IsDeleted).ToListAsync(ct);
            foreach (var vp in vehiclePayoutList)
            {
                foreach (var head in vehiclePayoutHeads.Take(4))
                {
                    var due = rng.Next(3000, 20000);
                    var tax = due * 0.05m;
                    db.Set<VehiclePayoutDetail>().Add(new VehiclePayoutDetail
                    {
                        OrgUnitId = orgId,
                        PayoutId = vp.Id,
                        PayoutHeadId = head.Id,
                        DueAmount = due,
                        TaxDeduction = tax,
                        NetAmount = due - tax,
                        BasisValue = rng.Next(100, 1000),
                        BasisUnit = "km",
                        Remark = head.Name,
                        CreatedBy = SystemUserId,
                        CreatedDate = now.AddDays(-rng.Next(1, 90))
                    });
                }
            }
            await db.SaveChangesAsync(ct);
        }

        // ---- Trip sheets (Employee portal - Dispatch / Trip Tracker) ----
        if (driverList.Any() && vehicleList.Any() && rideServiceProviders.Any())
        {
            for (int i = 0; i < 20; i++)
            {
                var driver = driverList[rng.Next(driverList.Count)];
                var vehicle = vehicleList[rng.Next(vehicleList.Count)];
                var op = rideServiceProviders[rng.Next(rideServiceProviders.Count)];
                var trackerNo = $"TS-{rng.Next(10000, 99999)}";
                var exists = await db.Set<TripSheet>().AnyAsync(t => t.OrgUnitId == orgId && t.TrackerNo == trackerNo && !t.IsDeleted, ct);
                if (exists) continue;
                var from = now.AddDays(-rng.Next(1, 60));
                var fromMeter = rng.Next(10000, 100000);
                var tillMeter = fromMeter + rng.Next(50, 500);
                var ts = new TripSheet
                {
                    OrgUnitId = orgId,
                    TrackerNo = trackerNo,
                    DriverId = driver.Id,
                    VehicleId = vehicle.Id,
                    OperatorId = op.Id,
                    TravelCharges = rng.Next(1000, 5000),
                    FromDate = from,
                    TillDate = from.AddDays(rng.Next(1, 5)),
                    FromMeterReading = fromMeter,
                    TillMeterReading = tillMeter,
                    TravelDistance = tillMeter - fromMeter,
                    CreatedBy = SystemUserId,
                    CreatedDate = from
                };
                db.Set<TripSheet>().Add(ts);
            }
            await db.SaveChangesAsync(ct);
        }

        // ---- Vehicle inspections (Employee portal - Compliance) ----
        if (vehicleList.Any())
        {
            for (int i = 0; i < 20; i++)
            {
                var vehicle = vehicleList[rng.Next(vehicleList.Count)];
                var dueDate = DateOnly.FromDateTime(now.AddDays(rng.Next(-30, 60)).DateTime);
                var status = (InspectionStatusEnum)rng.Next(1, 5);
                var insp = new VehicleInspection
                {
                    OrgUnitId = orgId,
                    VehicleId = vehicle.Id,
                    DueDate = dueDate,
                    InspectorExternalSubject = $"inspector:{rng.Next(1, 10):D5}",
                    InspectionStatus = status,
                    CreatedBy = SystemUserId,
                    CreatedDate = now.AddDays(-rng.Next(1, 90))
                };
                db.Set<VehicleInspection>().Add(insp);
            }
            await db.SaveChangesAsync(ct);
        }

        // ---- Notifications (all portals) ----
        var notifTitles = new[] { "Payment confirmed", "Document expiring soon", "Inspection due", "Payout calculated", "Assignment overdue", "Vehicle available", "New booking received", "Damage reported" };
        var notifTypes = new[] { NotificationType.PaymentConfirmed, NotificationType.DocumentExpiring, NotificationType.InspectionDue, NotificationType.PayoutCalculated, NotificationType.AgreementOverdue, NotificationType.DepositRefund, NotificationType.General };
        var channels = new[] { NotificationChannel.App, NotificationChannel.Sms, NotificationChannel.Email, NotificationChannel.Push };
        // Rider notifications
        foreach (var rider in riderList.Take(15))
        {
            for (int j = 0; j < 3; j++)
            {
                db.Set<Notification>().Add(new Notification
                {
                    OrgUnitId = orgId,
                    OrgBranchId = branchId,
                    RecipientKind = RecipientKind.Rider,
                    RecipientRef = rider.Id.ToString(),
                    Channel = channels[rng.Next(channels.Length)],
                    Type = notifTypes[rng.Next(notifTypes.Length)],
                    Title = notifTitles[rng.Next(notifTitles.Length)],
                    Message = $"Demo notification {j + 1} for {rider.Name}",
                    IsRead = rng.Next(0, 2) == 0,
                    ReadAt = null,
                    CreatedAt = now.AddDays(-rng.Next(1, 30)),
                    DeliveryStatus = NotificationDeliveryStatus.Delivered,
                    DeliveredAt = now.AddDays(-rng.Next(1, 30)),
                    DeliveryAttempts = 1
                });
            }
        }
        // Customer notifications
        foreach (var customer in customerList.Take(10))
        {
            for (int j = 0; j < 2; j++)
            {
                db.Set<Notification>().Add(new Notification
                {
                    OrgUnitId = orgId,
                    OrgBranchId = branchId,
                    RecipientKind = RecipientKind.Customer,
                    RecipientRef = customer.Id.ToString(),
                    Channel = channels[rng.Next(channels.Length)],
                    Type = notifTypes[rng.Next(notifTypes.Length)],
                    Title = notifTitles[rng.Next(notifTypes.Length)],
                    Message = $"Demo notification {j + 1} for {customer.Name}",
                    IsRead = rng.Next(0, 2) == 0,
                    ReadAt = null,
                    CreatedAt = now.AddDays(-rng.Next(1, 30)),
                    DeliveryStatus = NotificationDeliveryStatus.Delivered,
                    DeliveredAt = now.AddDays(-rng.Next(1, 30)),
                    DeliveryAttempts = 1
                });
            }
        }
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Demo data seeded for org {OrgId}, branch {BranchId}: {Vehicles} vehicles, {Drivers} drivers, {Riders} riders, {Customers} customers, {Agreements} agreements, {RentalVehicles} rental vehicles, {DriverPayouts} driver payouts, {VehiclePayouts} vehicle payouts, {TripSheets} trip sheets, {Inspections} inspections",
            orgId, branchId, vehicleList.Count, driverList.Count, riderList.Count, customerList.Count, agreementList.Count, rentalVehicleList.Count, driverPayoutList.Count, vehiclePayoutList.Count, 20, 20);
    }
}
