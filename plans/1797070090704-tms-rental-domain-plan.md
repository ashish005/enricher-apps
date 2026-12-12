# Plan: TMS Rental Domain — Vehicle-Agnostic Rent / Lease / Cab-Taxi Platform

## Goal

Build a single, flexible rental management domain inside `tms` that supports:

- **Short-term rental** (days/weeks — EV scooters, bikes, cars)
- **Long-term lease** (months/years — cars, commercial vehicles)
- **Cab / taxi rental** (with or without driver)
- **Fleet / corporate clients**
- **Any vehicle type** — no EV-specific entities; EV is just one `VehicleCategory`
- **Multi-country KYC** — document types are data, not code
- **Multi-tenant** — every entity inherits `OrgEntityAudit`/`OrgBranchEntityAudit`, so tenant write-enforcement (AuditInterceptor) and read-isolation (global query filters) apply automatically

Reference: the "Divine Mobility Services" EV Rental demo (meridian-9567.ai.studio) — but generalized beyond EV.

## Domain Map

```
tms.Core/Domains/
├── Rental/                      # NEW — vehicle-agnostic rental domain
│   ├── ServiceLocation.cs       # OrgEntityAudit — hubs/branches (Koramangala, Airport, ...)
│   ├── DocumentType.cs          # OrgEntityAudit — generic KYC doc master (shape defined by FieldSchema JSON)
│   ├── KycDocument.cs           # OrgEntityAudit — per-renter uploaded doc + verification
│   ├── RentalPlan.cs            # OrgEntityAudit — pricing plans per model
│   ├── RentalVehicleModel.cs    # OrgEntityAudit — rental catalog entry (wraps VehicleModel)
│   ├── RentalVehicle.cs         # OrgBranchEntityAudit — physical fleet unit
│   ├── RentalAgreement.cs       # OrgBranchEntityAudit — RentalAgreement + RentalRecharge
│   ├── RentalPayment.cs         # OrgBranchEntityAudit — all money movement
│   ├── RenterKyc.cs             # OrgEntityAudit — KYC profile header (1:1 with Rider)
│   ├── RentalDamage.cs          # OrgBranchEntityAudit — damage + settlement
│   └── RenterEntities.cs        # RenterActivity, RenterReferral, RenterNotification
├── Rider/Rider.cs               # EXTENDED — rental fields + navs to all Rental entities
├── Vehicle/, Driver/, Contractor/, Tracker/, Bas/   # EXISTING — untouched
└── Enums/TmsEnums.cs            # 15 rental enums appended
```

`AppDbContext` (tms.Infra) registers 16 DbSets; `ApplyTenantQueryFilters` scopes every `OrgEntityAudit`/`OrgBranchEntityAudit` entity by `OrgUnitId` (+`OrgBranchId` for branch-level) automatically.

## Entity Reference

### Master data (Org-level — shared across all branches in the org)

| Entity | Key fields | Notes |
|---|---|---|
| `ServiceLocation` | Name, Address, City, Phone, Email, Lat/Lng, OperatingHours, IsActive | Replaces `EvHub`. GPS coords enable future geo-matching. |
| `DocumentType` | Code, Name, **Category** (DocumentCategory), CountryCode (null=global), IsRequired, RequiresPhoto, **VerificationMethod** (None/Otp/ApiLookup/ManualReview/Biometric), ValidationPattern (regex), **FieldSchema** (JSON field definitions), SortOrder, IsActive | **Fully generic KYC**: document shape is data, not code. `FieldSchema` JSON defines each document's fields (number, expiry, category options…) so Aadhaar vs SSN vs passport differ only by rows. `Category` groups docs into IdentityProof/AddressProof/DrivingLicense/etc. |
| `RentalPlan` | VehicleModelId→VehicleModel, PlanType, Duration, Rate, SecurityDeposit, IncludedMileageKm, ExcessMileageRate, Includes{Driver,Fuel,Maintenance,Insurance}, EarlyTerminationFeePct, Min/MaxLeaseMonths, SortOrder, IsActive | One model → many plans (3-day, weekly, monthly, 12-month lease). Inclusion flags express "with driver + fuel" cab packages vs bare self-drive. |
| `RenterKyc` | RenterId→Rider (1:1), Status, AllDocumentsVerified, BackgroundCheckDone, CompletedAt, ExpiresAt, CountryCode, Metadata | Header record only — **no document-specific fields**. Required docs resolved from `DocumentType` by `CountryCode`+`Category`; `AllDocumentsVerified` computed by BAL from verified `KycDocument`s. |
| `KycDocument` | DocumentTypeId, RenterId, RenterKycId, DocumentNumber, DocumentNumberMasked, FrontPhoto, BackPhoto, OtpVerified(+At), Status, VerifiedBy/At, RejectionReason, ExpiresAt, **FieldValues** (JSON per FieldSchema), Metadata (raw provider/OCR) | One row per uploaded document of any type/country. `FieldValues` holds normalized values for every field the document type defines. |
| `RentalVehicleModel` | VehicleModelId→base VehicleModel, RentalName, Category, DefaultSecurityDeposit, Seats, FuelType, Transmission, HasAc, HasIot, RequiresDriver, LuggageCapacity, ImageUrl, Features, IsActive | Wraps existing `VehicleModel` rather than duplicating make/specs. `RequiresDriver` flag drives cab/taxi flows. |

### Branch-level transactional data

| Entity | Key fields | Notes |
|---|---|---|
| `RentalVehicle` | VehicleId?→base Vehicle, RentalVehicleModelId, ServiceLocationId, FleetCode, RegistrationNumber, OdometerKm, BatteryHealthPct (EV), FuelLevelPct, IotDeviceId, IotState, FleetStatus, ConditionNotes, Photos, AssignedRenterId, ActiveAgreementId, maintenance/insurance/reg/permit expiry dates | Optional link to base `Vehicle` for shared compliance data. Battery% null for non-EV; FuelLevel% for ICE. IoT fields power remote lock/unlock + cutoff automation. |
| `RentalAgreement` | AgreementRef, AgreementType (Rent/Lease), CustomerType (Rider/Lessee/CabPartner/FleetClient), RenterId, RentalVehicleModelId, RentalPlanId?, Duration+DurationUnit ("days"/"months"), Rate, SecurityDeposit, TotalPayable, TermsAccepted, PaymentStatus, TransactionId, AgreementStatus, AllottedVehicleId, AllottedRegNumber/FleetCode (snapshot), AssignedDriverId?, Pickup/DropoffLocationId, PickupAt/DropoffAt, AgreementDate, StartAt, ExpiryAt, CompletedAt, AllotmentPhotos, AllotmentCondition, ExchangeHistory, RemindersSent, IotEvents, TerminationDetails, IncludedMileageKm, ExcessMileageRate, TotalMileageUsedKm, Pickup/DropoffFuelLevelPct | **The core entity.** Rent and lease are the same row distinguished by `AgreementType` + `DurationUnit`. Snapshot fields (RegNumber/FleetCode) preserve history if vehicle is re-registered. `AssignedDriverId` enables cab-with-driver. JSON-string fields (ExchangeHistory, IotEvents, RemindersSent) hold event logs without extra tables. |
| `RentalRecharge` | RechargeRef, AgreementId, RenterId, Duration+Unit, Amount, PreviousExpiryAt, NewExpiryAt, UnblockedVehicle, TransactionId, PaymentStatus | Extends an active agreement; `UnblockedVehicle` ties into IoT re-enable after payment. |
| `RentalPayment` | TransactionId, IdempotencyKey (unique), RenterId, VehicleNumber?, Type, Mode, Amount, Status, ReferenceId (agreement/recharge/damage), Notes, VerifiedServerSide, GatewayResponse, ProcessedAt | Single ledger for ALL money: booking, deposit, recharge, damage recovery, refund, lease installment, late fee. IdempotencyKey prevents double-charging on retries. |
| `RentalDamage` | DamageRef, AgreementId, RenterId, VehicleId, Source (PICKUP/RETURN/INSPECTION/ACCIDENT), Category, Description, Photos, DamageAmount, RecoveryAmount, PaidAmount, OutstandingAmount, SettlementStatus (Pending/Partial/Settled/Waived), AuthorizedBy, AdminNotes, SettledAt | Partial-settlement tracking: renter can pay in installments; deposit deduction math lives in BAL. |
| `RenterActivity` | RenterId, Action, Details, Timestamp | Append-only audit trail of renter lifecycle events. |
| `RenterReferral` | ReferralRef, ReferrerRenterId, RefereeRenterId, ReferralCode, RewardAmount, ReferralStatus, RewardedAt | Referral program: code on Rider, reward credited as WalletCredits or RentalPayment refund. |
| `RenterNotification` | RenterId, Channel (APP/SMS/WhatsApp), Title, Message, Type, IsRead, ReadAt, CreatedAt | In-app notification center; Channel field ready for WhatsApp/push via Cavu providers. |

### Extended `Rider`

`City`, `LocationLabel`, `LocationConsent`, `ContactsConsent`, `ConsentUpdatedAt`, `ReferralCode`, `WalletCredits`, `RegistrationDate` + navigations to Kyc, Agreements, Payments, Referrals (both directions), Notifications, DamageRecords, Activities, KycDocuments.

## Feature Coverage — what the current entities can already do

### Rental lifecycle
- **Book → allot → activate → return → complete** via `RentalAgreement.AgreementStatus` + `RentalVehicle.FleetStatus`/`ActiveAgreementId`
- **Vehicle allotment with condition capture** — `AllotmentPhotos`, `AllotmentCondition`, odometer/fuel snapshots
- **Vehicle exchange mid-rental** — `ExchangeHistory` JSON log + `AllottedVehicleId` reassignment
- **Recharge/extension** — `RentalRecharge` shifts `ExpiryAt`; `UnblockedVehicle` restores IoT
- **Early termination** — `RentalStatus.Terminated` + `TerminationDetails` + `EarlyTerminationFeePct` on plan + `PaymentType.LateFee`
- **Over-mileage billing** — `IncludedMileageKm`, `ExcessMileageRate`, `TotalMileageUsedKm`
- **Deposit handling** — `SecurityDeposit` on agreement/plan + `PaymentType.SecurityDeposit` + refund via `PaymentType.Refund` / `PaymentStatus.PartiallyRefunded`

### Rent vs Lease
- **Same table, two modes**: `AgreementType.Rent` (DurationUnit="days", daily/weekly plan) vs `AgreementType.Lease` (DurationUnit="months", Min/MaxLeaseMonths enforced, `PaymentType.LeaseInstallment` for EMIs)
- Lease-specific: installments via multiple `RentalPayment` rows against one agreement

### Cab / taxi
- `CustomerType.CabPartner` + `AssignedDriverId` + `RentalPlan.IncludesDriver`/`IncludesFuel` + `VehicleCategory.Cab`
- Per-trip billing possible later via `RentalPayment` rows with trip references in `ReferenceId`

### KYC — fully generic, country-configured
- **No country-specific entities or fields anywhere** — `DocumentType` is a lookup table; a country's documents (national ID, passport, licence, tax ID…) are rows differing only by `Code`, `CountryCode`, `Category`, `FieldSchema`, `ValidationPattern`
- `DocumentCategory` (IdentityProof/AddressProof/DrivingLicense/IncomeProof/EmploymentProof/VehicleRelated/Photograph/Other) groups documents into KYC slots — required-doc resolution = "for renter's CountryCode, every required DocumentType must have a Verified KycDocument"
- `VerificationMethod` per type: upload-only, OTP, third-party API lookup, manual review, biometric — the flow is data-driven
- `FieldSchema` JSON defines each document's fields → dynamic forms, OCR extraction targets, and `KycDocument.FieldValues` storage; DL "type/category" or passport "issuing country" need no dedicated columns
- `DocumentNumber` + `DocumentNumberMasked` handle display/security uniformly; per-doc `ExpiresAt` + `RenterKyc.ExpiresAt` → re-KYC prompts
- `RenterKyc` carries only profile-level state (Status, AllDocumentsVerified computed by BAL, BackgroundCheckDone, CountryCode) — adding a document type never touches it

### Fleet operations
- **Availability engine**: `FleetStatus` (Available/Reserved/Allotted/Maintenance/Retired) + `ServiceLocationId` → "find vehicle near pickup point"
- **IoT integration**: `IotDeviceId` + `IotState` on vehicle; agreement-level `IotEvents` log; recharge `UnblockedVehicle` flag; future cutoff job reads `ExpiryAt`
- **Compliance tracking**: insurance/reg/permit expiry dates → renewal alerts
- **Maintenance scheduling**: `LastMaintenanceDate`/`NextMaintenanceDate` → worker jobs

### Payments & accounting
- **Idempotent payment recording** — `IdempotencyKey` unique constraint
- **Server-verified flag** — `VerifiedServerSide` distinguishes gateway-confirmed vs manual/offline entries
- **All transaction types in one ledger** — reporting across booking/recharge/damage/refund/installment/late-fee
- **Damage recovery linked to payments** — `RentalDamage.Payments` collection + `PaymentType.DamageRecovery`

### Customer engagement
- **Referral program** — code generation, tracking, reward state machine (Pending→Eligible→Rewarded)
- **Wallet credits** — stored value on `Rider.WalletCredits`, spendable against `TotalPayable`
- **Notifications** — in-app now; `Channel` field + Cavu WhatsApp/SMS providers for outbound later
- **Activity timeline** — `RenterActivity` for support/audit views

### Multi-tenancy (inherited, not per-entity)
- Org-level masters (`ServiceLocation`, `DocumentType`, `RentalVehicleModel`, `RentalPlan`, `RenterKyc`, `KycDocument`, `RenterActivity`, `RenterReferral`, `RenterNotification`) → visible across all branches of an org
- Branch-level transactions (`RentalVehicle`, `RentalAgreement`, `RentalRecharge`, `RentalPayment`, `RentalDamage`) → scoped to the renter's branch
- System/root context bypasses filters — needed for cross-tenant admin/reporting

## Flexibility — extension points already in place

| Want to add... | How — no schema redesign needed |
|---|---|
| New country | Insert `DocumentType` rows (Code/CountryCode/Category/FieldSchema/ValidationPattern); required-doc resolution is automatic |
| New document type in existing country | Same — one `DocumentType` row + optional `FieldSchema`; `KycDocument` stores values generically |
| Document needing extra fields (e.g., licence category, visa type) | Extend that type's `FieldSchema` JSON — no entity/column changes |
| New vehicle type (e.g., e-rickshaw, helicopter) | Add `VehicleCategory` enum value + catalog rows |
| New plan shape (hourly, per-km) | Add `RentalPlanType` enum + fields on `RentalPlan`; agreement already stores computed `Rate`/`TotalPayable` |
| New payment gateway | `PaymentMode` enum + `GatewayResponse` JSON already stores raw payload |
| New charge type | Add `PaymentType` enum value — ledger schema unchanged |
| Corporate billing / invoicing | `CustomerType.FleetClient` + `ReferenceId` links; invoice entity can FK to `RentalAgreement` later |
| Per-trip cab metering | Child table `CabTrip` → `AgreementId`, or reuse `RentalPayment` rows per trip |
| Telematics beyond lock/unlock (GPS trace, geofence) | `IotEvents` JSON on agreement + new entity `VehicleTelemetry` later if volume demands |
| Damage photo evidence workflow | `Photos` JSON array now; promote to `DamagePhoto` table only if query-by-photo needed |
| Multi-language notifications | `RenterNotification.Channel`/`Type` + template lookup later |
| Loyalty points | `RenterReferral.RewardAmount` pattern → new `LoyaltyLedger` entity FK to `Rider` |
| Insurance products on rentals | `RentalPlan.IncludesInsurance` flag now; partner-insurer entity later |
| Dynamic pricing / surge | `RentalPlan.Rate` is a snapshot on `RentalAgreement.Rate` — pricing engine can compute before booking |

## Known gaps (deliberately deferred)

1. **JSON-string event logs** (`ExchangeHistory`, `IotEvents`, `RemindersSent`, `AllotmentPhotos`, `Photos`, `Features`, `Metadata`) — fine at demo scale; promote to child tables when query/reporting needs justify it.
2. **No `RentalBooking` separate from `RentalAgreement`** — the reference site had booking→rental as two steps. Here `AgreementStatus` (Pending→Confirmed→Active→Completed) covers it; split later only if pre-booking holds (inventory blocks) become a real requirement.
3. **`RenterReferral`/`RenterActivity`/`RenterNotification` are OrgEntityAudit** — branch-agnostic by design; revisit if branch-level reporting on these is needed.
4. **`RentalPlan.VehicleModelId` points to base `VehicleModel`** while `RentalAgreement.RentalVehicleModelId` points to `RentalVehicleModel` — intentional (plan catalog vs agreement snapshot target), but verify BAL always resolves through `RentalVehicleModel.Plans`… actually note: `RentalPlan.VehicleModelId` is `VehicleModel` FK while `RentalVehicleModel` also has `Plans` collection via its own Id — **needs reconciliation in BAL/migration** (see Open Issues).
5. **Currency is INR-only** (`Rate`, amounts) — multi-currency needs `Currency` column + `FinancialYear` service integration later.
6. **No OTP/auth entities** — rider OTP auth is delegated to Cavu Identity (WhatsAppOtpService); KYC doc OTP flags are stored but verification calls go through BAL→Identity.

## Open Issues to resolve before migration

- **`RentalPlan` FK inconsistency**: `RentalPlan.VehicleModelId → VehicleModel` (base) but `RentalVehicleModel.Plans` nav implies `RentalVehicleModelId`. Decide: plan belongs to `RentalVehicleModel` (preferred — keeps rental catalog self-contained) → change FK to `RentalVehicleModelId`.
- **`RentalVehicle.VehicleId` optional link to base `Vehicle`**: confirm base `Vehicle` is the right anchor for compliance docs (insurance/RC) vs duplicating on `RentalVehicle` (already has expiry date fields — likely fine either way).
- **Enum vs lookup for `VehicleCategory`, `PaymentType`**: enums are fast but require deploys to extend; `DocumentType` proves the lookup-table pattern works where flexibility matters most. Keep enums for stable sets, lookups for country/regulatory data.

## Build Order (remaining work)

1. **EF migration** in `tms.Migrations` for all Rental tables + Rider column additions
2. **BAL services** (`tms.BAL`): `IRentalAgreementService`, `IRenterKycService`, `IRentalPaymentService`, `IRentalFleetService`, `IRentalDamageService` — tenancy flows through `ITenantContext` automatically
3. **API endpoints** (`tms.Api`, minimal APIs): `/api/rental/{models,plans,locations,vehicles}` (catalog), `/api/rental/agreements` (book/allot/recharge/terminate), `/api/renter/{kyc,documents,notifications,referral}` , `/api/admin/rental/{dashboard,payments,damages}` — staff auth via existing JWT; rider auth via Cavu OTP
4. **Worker job** (`tms.Worker`): `RentalExpiryWorker` — T-1 reminder, expiry → IoT lock command, lease installment due notices, document/KYC expiry alerts
5. **Demo seeder** (`tms.BAL/Seed`): mirror reference site — riders, models, plans, fleet, active agreement, recharge, damage record
6. **Angular** (`cavu/.../transportation`): `ev-rental` modules — rider portal (KYC, catalog, book, recharge, pay, wallet) + staff views (fleet, agreements, damages, payments) — vehicle-type-agnostic naming from day one

## Files

- Entities: `src/apps/tms/tms.Core/Domains/Rental/*.cs` (11 files)
- Enums: `src/apps/tms/tms.Core/Enums/TmsEnums.cs` (lines 62–211)
- Rider extension: `src/apps/tms/tms.Core/Domains/Rider/Rider.cs`
- DbContext: `src/apps/tms/tms.Infra/Persistence/AppDbContext.cs`
