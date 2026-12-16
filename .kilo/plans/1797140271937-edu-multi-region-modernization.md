# Plan: edu Multi-Region Modernization — Colleges, Universities, Schools

## Goal

Modernize the legacy `edu` entities (`src/apps/edu/`) so the education management system (college / university / school) is deployable across multiple regions (countries), automated enough to run with minimal or no employee involvement, and straightforward to understand. Accounting and user management are delegated to `enricher-ai-extension` and are NOT rebuilt or duplicated in edu.

Scope: backend only, `src/apps/edu/` (edu.Core, edu.BAL, edu.Infra, edu.Api, edu.Worker, edu.Migrations) + minimal shared additions. Frontend, enricher-ai-extension itself (consume only), and rms/hms/tms adoption are out of scope.

## Current legacy state → modernization target

| # | Legacy feature (edu today) | Modernized target |
|---|---------------------------|-------------------|
| 1 | Accounting lives in edu: `FeeChallan`/`FeeStructure`/`FeePlan` reference `SalesVoucher`, `Account`, `VoucherType`, `AccountGroupId`, `AccountId` | Accounting owned by enricher-ai-extension. edu keeps operational fee records + external refs only: `ExternalInvoiceId`, `ExternalVoucherRef`, `ExternalPaymentRef`, shared `PaymentMethod` |
| 2 | User management local: `Student.UserId` → local `User`; `TransportUser.UserId` | Identity/users/roles owned by enricher-ai-extension. edu stores `ExternalSubject` only on `Student`/`Staff`/`TransportUser`; no local `User`/`UserRole` CRUD |
| 3 | Region: raw `int CountryId` scattered on `FeeType`, `Course`, `Study*Type` with no `Country` entity and no filtering | Proper `Country` master entity + `OrgCountryEntityAudit` base; tiered master classification (G/C/A/O); `CountryId` filters + country-scoped seed visibility |
| 4 | Time: `DateTime`/`DateTime?` instants (`DueDate`, `EnrollmentDate`, `InsuranceDueOn`, `StartTime`/`CloseTime`) | `DateTimeOffset` for instants; `DateOnly` for calendar dates (academic year, term, exam dates); IANA `TimeZoneId` per zone/branch |
| 5 | Persistence: `edu.Infra` delegates to shared DbContext (schema `enricher`), no edu DbSets, no migrations | Own `AppDbContext` (schema `edu`), full edu DbSets, baseline migration + SQL scripts |
| 6 | Domain namespaces: all 36 `edu.Core/Domains/*.cs` use `namespace IMS.CoreEntities` + `using BAS.CoreEntities/IMS.Services/BAS.Enums` — none of these namespaces/projects exist in the repo | Migrate entities to `Shared.Core.Domains` base classes (`OrgEntityAudit`, `OrgBranchEntityAudit`, `EntityAudit`) + `Shared.Core.Enums`; namespace convention resolved (keep `IMS.CoreEntities`) |
| 7 | Business logic: `edu.BAL` empty; `edu.Api` no controllers; `edu.Worker` cycle empty | BAL services + validators; minimal controllers; polling workers (auto-seed, fee-due reminders, exam/result schedule, transport schedule, account sync to enricher-ai-extension) |
| 8 | Tenancy: `OrgUnitId` only; `CountryId`/`TimeZoneId` exist on `ITenantContext` but unused by edu | `ITenantContext.CountryId`/`TimeZoneId` resolved per request/job; zone-aware scheduling |

## Base-class mapping (edu.Core entities → Shared.Core.Domains bases)

Resolves the `CountryId` duplicate-member conflict: 8 entities already declare `int CountryId` + inherit `OrgEntityAudit`. Those 8 switch to `OrgCountryEntityAudit` (drops the duplicate property, inherits `CountryId`). All others keep their current base.

| Tier | Entities | Base class | `CountryId` source |
|------|----------|------------|-------------------|
| G (global) | `StudyModeType` | `OrgEntityAudit` | n/a |
| C (country-owned) | `StudyDegreeType`, `StudyLevelType`, `StudyStreamType`, `StudyBoardType`, `StudyProgramType`, `Course`, `FeeType`, `FeeTax` | `OrgCountryEntityAudit` (was `OrgEntityAudit` + own `int CountryId` — drop the duplicate) | inherited from base |
| O (org-configured) | `OrgBatch`, `OrgClass`, `OrgClassSection`, `Period`, `OrgSession`, `Student`, `StudentBatch`, `Staff`, `StaffBatch`, `FeePlan`, `FeeStructure`, `FeeStructureSchedule`, `FeeChallan`, `FeeChallanDetail`, `FeeChallanReceipt`, `FeeReminder`, `FeePenalityType`, `FeePenalityTypeRule`, `FeeConcessionType`, `CourseSection`, `CourseStudyMode`, `CourseBranchMapping`, `Subject` | `OrgEntityAudit` or `OrgBranchEntityAudit` (unchanged) | n/a |
| Transport | `Transport`, `TransportRoute`, `TransportRouteSchedule`, `Vechiles`, `TransportUser` | `OrgEntityAudit` (unchanged) | n/a |
| NEW | `Country` | `OrgEntityAudit` | n/a (it IS the country master) |
| NEW | `OrgBranch` | `OrgBranchEntityAudit` + own `int CountryId` | regular property (zone reference row) |

## CountryId query-filtering decision

`ApplyTenantQueryFilters` (CoreDbContext) filters by `OrgUnitId`/`OrgBranchId` only — **not** `CountryId`. Tier C country-owned masters therefore cannot rely on a global EF filter, because the country scope depends on user role:
- Branch-scoped users (`OrgBranchId` set): BAL adds `.Where(e => e.CountryId == context.CountryId)` so they see only their branch's country Tier C rows.
- Org-level users (`OrgBranchId` empty): see their org's all-country Tier C rows (org-wide decision — matches tms multi-region plan).
- `Country`/`OrgBranch` masters themselves are NOT country-filtered (they're the reference data; OrgBranch carries its own `CountryId`).

## Decisions (resolved)

1. **Region = Country.** One shared Postgres DB for all countries. "Region" = country grouping enforced by `CountryId` filters + country-scoped seed visibility. DB-per-region rejected.
2. **Accounting → enricher-ai-extension** (user mandate). No finance-detail tables in edu. edu records operational amounts + external references; enricher-ai-extension holds the books.
3. **User management → enricher-ai-extension** (user mandate). No local `User`/`UserRole`/`UserType`/`UserGroup` domain in edu. External subject references only; accounts auto-provisioned/synced to enricher-ai-extension.
4. **Tiered master classification**:
   - Tier G — Global catalog (template-seeded per org, no country filter): country-neutral study modes/levels/degrees/programs/streams.
   - Tier C — Country-owned (`CountryId` required + filtered): fee types, tax rules, document types, curricula.
   - Tier A — Availability overlay: catalog visibility per country.
   - Tier O — Org-configured operational config: fee plans, batches, classes (not country-filtered).
5. **DateTimeOffset mandatory** for instants; `DateOnly` for pure calendar dates; naive `DateTime` banned in edu domain/BAL.
6. **Automation-first / minimum human involvement.** Tenant onboarding auto-seeds; fee-due, exam, transport, and account-sync jobs run unattended per zone; humans only handle exceptions.
7. **No enricher-ai-extension replication in edu.** Use the shared `IEnricherAiClient` (`Shared.Infra/EnricherAi`) for payment/voucher/invoice posting and account provisioning; edu maps operational events to external refs.

## Fee entity evaluation — FeePlan, FeeStructure, FeeChallan, Penalty

All 36 `edu.Core/Domains/*.cs` files were read. The fee domain is the most accounting-coupled part of edu; the evaluation below drives Phase 2.5 field-level de-duplication.

| Entity | Current fields | Accounting / user coupling | Tier | Post-modernization fields (keep / replace / drop) |
|--------|---------------|---------------------------|------|--------------------------------------------------|
| `FeePlan` | Id, Name, OrgSessionId, StudyModeTypeId, LevelTypeId, CourseId?, CourseSectionId?, VoucherTypeId?, VoucherConfigId?, DefaultFrequencyTypeId?, IsDemo? + FeeStructureList/Schedules navs | `VoucherTypeId`/`VoucherConfigId`/`DefaultFrequencyTypeId` (accounting vouchers + dangling FrequencyType) | Tier O | Keep: Name, OrgSessionId, StudyModeTypeId, LevelTypeId, CourseId?, CourseSectionId?. Drop `VoucherTypeId`/`VoucherConfigId`/`DefaultFrequencyTypeId` entirely (no backing entities exist). Drop summary getters that query Schedules into dynamic (move to edu.BAL service). |
| `FeeStructure` | Id, FeePlanId, FeeTypeId, Amount, TaxAmount, SortOrder?, FrequencyTypeId, DepositDurationType?, IsDemo?, VoucherTypeId?, VoucherConfigId?, DefaultDay, DefaultMonth | `VoucherTypeId`/`VoucherConfigId` (dangling entities) | Tier O | Keep: FeePlanId, FeeTypeId, Amount, TaxAmount, DepositDurationType?, DefaultDay, DefaultMonth. Drop `VoucherTypeId`/`VoucherConfigId`/`FrequencyTypeId` entirely (no backing entities exist). `FeeType.AccountId` handled on `FeeType`. |
| `FeeChallan` | Id, ChallanNo, StudentBatchId, SalesVoucherId?, DueDate (DateTime), TotalFee + Details/Receipts navs | `SalesVoucherId` → `SalesVoucher` (accounting voucher, dangling) | Tier O | Keep: ChallanNo, StudentBatchId, TotalFee. Replace `SalesVoucherId` → `ExternalVoucherRef`/`ExternalInvoiceId`. `DueDate` → `DateTimeOffset`. Drop `GetFeeVoucherResponse()` (voucher gen → enricher-ai-extension `CreateFinanceDocumentAsync`). |
| `FeeChallanDetail` | Id, ChallanId, FeeStructureId, Amount, TaxAmount, Concession, Paid, SchDate (DateOnly) | `GetFeeVoucherDetail()` reads `FeeType.AccountId/AccountGroupId`, `SalesVoucher.*`, `PrimaryAccountTransaction()` | Tier O | Keep: ChallanId, FeeStructureId, Amount, TaxAmount, Concession, Paid, SchDate (DateOnly). Drop `GetFeeVoucherDetail()` accounting reads entirely. |
| `FeeChallanReceipt` | Id, FeeChallanId, DueAmount, ReceiptId, Paid? | `ReceiptId` → `Receipt` (accounting receipt, dangling) | Tier O | Keep: FeeChallanId, DueAmount, Paid. Replace `ReceiptId` → `ExternalPaymentRef`. |
| `FeePenalityType` | Id, Name + Rules | none | Tier C | Keep as-is (pure master). |
| `FeePenalityTypeRule` | Id, PenalityTypeId, FromDay, ToDay, Value, PenaltyFrequency, CalculationType + `CalculateAmount(NetFeeAmount, dueDate)` | none | Tier C | Keep `CalculateAmount()` as pure edu.BAL logic (fixed/percentage, no accounting dep). |
| `FeeConcessionType` | Id, Name, CalculationType, CalculationValue, Remark, ReservationCategoryId | `ReservationCategoryId` → `UserReservationCategoryType` (user mgmt, dangling) | Tier C | Keep: Name, CalculationType, CalculationValue, Remark. Drop `ReservationCategoryId` user-coupling (no backing entity). |
| `FeeType` (master) | Id, Name, CountryId, IsRefundable?, AccountId, SortOrder?, Amount, DepositDurationType?, VoucherTypeId, DefaultDay, DefaultMonth | `AccountId` (accounting head), `VoucherTypeId` (dangling) | Tier C (CountryId already present) | Keep: Name, CountryId, IsRefundable?, Amount. Replace `AccountId` → `ExternalAccountRef` (enricher-ai-extension COA id, confirmed). Drop `VoucherTypeId` entirely (no backing entity). |
| `FeeTax` | Id, FeeTypeId, TaxMapperId, StudyModeTypeId, StudyLevelTypeId | `TaxMapperId` (accounting-coupled, dangling) | Tier C | Drop `TaxMapperId` + `TaxMapper` nav entirely (no `TaxMapper` entity exists anywhere). Keep: FeeTypeId, StudyModeTypeId, StudyLevelTypeId. |
| `FeeReminder` | Id, DueDate, AfterDueDate, FirstRemainder, SecondRemainder | none | Tier O | Keep as-is; `DueDate`/`AfterDueDate` → `DateTimeOffset`. |

**Logic preserved in edu.BAL:** `FeePlan` summary breakups, `FeePenalityTypeRule.CalculateAmount()` (fixed/percentage), `FeeChallan.Paid()`/`DueFee()`.

**Logic delegated to enricher-ai-extension via `IEnricherAiClient`:** voucher generation (`GetFeeVoucherResponse`/`GetFeeVoucherDetail`), receipt/account posting (`CreateVoucherAsync`/`CreateFinanceDocumentAsync`), payment confirmation polling (`GetPaymentStatusAsync`).

**Accounting delegation confirmed:** `FeeType.AccountId` → `ExternalAccountRef` (enricher-ai-extension COA id); edu keeps correlation ref only. `VoucherTypeId`/`VoucherConfigId`/`SalesVoucherId`/`ReceiptId`/`TaxMapperId`/`ReservationCategoryId`/`DefaultFrequencyTypeId` all dropped — none have backing entities.

**Notification service:** No shared `INotificationService` impl is registered for edu (`ScopeExtension.cs` registers `IEnricherAiClient`/`ITenantContext`/`IIdentitySessionService`/`ITimeZoneService` but not `INotificationService`; the TMS.BAL one is tms-specific). edu.Worker's fee-due reminder worker therefore does NOT depend on `INotificationService` — it posts reminders to enricher-ai-extension via `IEnricherAiClient` if a notification endpoint exists, otherwise logs for follow-up (Phase 1 MVP). A shared notification contract can be added later as a follow-up.

## Shared foundation — ALREADY PRESENT (do not re-implement)

These exist in `src/shared/` and are consumed by edu:
- `Shared.Infra/EnricherAi/IEnricherAiClient` + `EnricherAiClient` — identity context, tenant/branch listing, payment request/status, voucher, finance document, account provisioning. Degrades gracefully when `EnricherAi__BaseUrl` unset or call fails.
- `Shared.App/Identity/IdentitySessionService` — cached (per subject, TTL `Identity__SessionCacheMinutes` default 5 min) hybrid fallback over `IEnricherAiClient`; fail closed.
- `Shared.App/ScopeExtension.cs` — registers `IEnricherAiClient`, `ITenantContext`, `IIdentitySessionService`, `ITimeZoneService`.
- `Shared.App/Tenancy/TenantResolutionMiddleware.cs` — reads `country_id`/`timeZoneId` JWT claims, hybrid fallback to identity session service, fail closed; runs after `UseAuthentication()`.
- `Shared.Infra/Persistence/DbContext/Helper/CoreDbContext.cs` — `ApplyTenantQueryFilters` fail-closed (uninitialized → entities match nothing) + system context bypass.
- `Shared.Infra/TenantContext.cs` — `ITenantContext` already has `CountryId`/`TimeZoneId`; `SetUserContext` accepts them.

## Domain map — edu.Core/Domains (legacy → new)

```
edu.Core/Domains/
├── Country/                  # NEW — Country master (Tier C root: Id, Name, CountryCode, DefaultTimeZoneId, CurrencyCode, MetricUnit, IsActive)
├── OrgBranch/                # NEW — zone reference row (Id, Name, CountryId, TimeZoneId, TimeZoneOverridden, IsActive)
├── Batch/                    # OrgBranchEntityAudit — OrgSession, OrgBatch, OrgClass, OrgClassSection, Period (Tier O)
├── Course/                   # Course, CourseSection, CourseStudyMode, CourseBranchMapping, Subject (+ MasterTypes: StudyMode/Level/Degree/Board/Program/Stream) — Tier G/C
├── Fee/                      # FeePlan, FeeStructure, FeeType, FeeTax, FeeReminder — Tier C/O; operational amounts only, external refs to enricher-ai-extension
│   └── (FeeChallan/FeeChallanDetail/FeeChallanReceipt/FeePenality* kept as operational fee records, no local Account/SalesVoucher)
├── Student/                  # Student, StudentBatch — ExternalSubject replaces local UserId
├── Staff/                    # NEW — Staff, StaffBatch — ExternalSubject replaces local UserId (symmetric to Student)
├── Transport/                # Transport, TransportRoute, TransportRouteSchedule, Vechiles, TransportUser — ExternalSubject replaces UserId
└── Enums/                    # shared PaymentMethod + edu-specific enums
```

`AppDbContext` (edu.Infra) registers edu DbSets; schema `edu`; `ApplyTenantQueryFilters` scopes `OrgEntityAudit`/`OrgBranchEntityAudit`/`OrgCountryEntityAudit` by `OrgUnitId` (+`OrgBranchId`) only — `CountryId` filtering for Tier C masters is applied at BAL level (see CountryId query-filtering decision).

## Ordered implementation tasks

### Phase 0 — Confirm decisions + audit (blocking, 1 review round)
1. Confirm real `IdentityAuthentication__Audience` value; create `.env.qa`/`.env.uat` templates (copy `.env.example`).
2. Verify enricher-ai-extension contract endpoints edu will call (consume-only; missing = recorded external dependency, never built in edu): (i) user-account provision/update/deactivate (`/api/v1/accounts/provision`); (ii) finance document create + payment status posting (`/api/v1/finance/documents`, `/api/v1/payments/requests`). Re-verify routes/payloads against deployed ai-extension build.
3. Verify `dotnet build enricher-apps.sln` is clean (0 warnings/0 errors); `edu.Api` `/health` and `edu.Worker` cycle established as baselines.
4. Confirm `Shared.Infra/EnricherAi` client builds and is referenced by edu projects as needed.

### Phase 1 — Shared Country base (before edu features)
1. Add `OrgCountryEntityAudit : OrgEntityAudit { int CountryId }` to `Shared.Core/Domains/EntityAudit.cs`. Ripple-check edu/rms/hms/tms compile after shared change.
2. Implement `TimeZoneService` in Shared.BAL/Infra (`ITimeZoneService.IsValidIanaTimeZone`); validate IANA ids on `Country`/`OrgBranch`.

### Phase 2 — Real edu persistence at runtime
0. Migrate `edu.Core` domain entities from legacy `BAS.CoreEntities`/`IMS.Services`/`BAS.Enums` usings to `Shared.Core.Domains` base classes (`OrgEntityAudit`, `OrgBranchEntityAudit`, `EntityAudit`) + `Shared.Core.Enums`. Keep `namespace IMS.CoreEntities` (decision confirmed — no namespace renames). `edu.Core` must compile before baseline generation.
1. `edu.Infra/Persistence/DependencyInjection.RegisterEduInfraDbContext`: register `Edu.Infra.Persistence.AppDbContext` (schema `edu`, Npgsql, migrations assembly `edu.Migrations`) instead of delegating to shared context.
2. `edu.Api` must add a project reference to `edu.Infra` and call `RegisterEduInfraDbContext(configuration)` in `Program.cs` (currently missing — `edu.Api` references `edu.BAL`/`Shared.App`/`Shared.Infra`/`Shared.Core` but not `edu.Infra`, and `Program.cs` never registers the edu DbContext).
3. `edu.Worker/Program.cs` already references `edu.Infra` and calls `RegisterEduInfraDbContext` — keep, add `Country`/`OrgBranch` DbSets to the same context. No `Shared.BAL` reference needed (no shared `INotificationService` impl exists for edu to inject).
4. Add `Country`, `OrgBranch`, and all edu entity DbSets to `AppDbContext`; `builder.HasDefaultSchema("edu")`.
5. De-duplicate accounting (pre-baseline): remove `Account`, `SalesVoucher`, `VoucherType`, `VoucherConfig`, `AccountGroupId`, `AccountId` refs from `Fee*` entities. `FeeChallan.GetFeeVoucherResponse()` reads `Student.User.AccountId`, `SalesVoucher?.VoucherNo`, `SalesVoucher?.PrimaryAccountTransaction()` — replace those reads with operational-only fields (`ExternalVoucherRef`, `ExternalInvoiceId`) or remove the response shape. Keep `FeePlan`/`FeeStructure`/`FeeChallan` as operational records with `ExternalInvoiceId`, `ExternalVoucherRef`, `ExternalPaymentRef`, shared `PaymentMethod`.
6. De-duplicate user management (pre-baseline): replace `virtual User` navigations / `UserId` FKs on `Student`, `TransportUser` (and any other `UserId` refs) with nullable `ExternalSubject` string ref. No `User`/`UserRole`/`UserType`/`UserGroup` tables in edu baseline.
7. Region-neutral identifiers: no country/region-specific terms in code identifiers; country variation lives only in seed data.
8. Generate clean baseline migration `1_0_0` from `AppDbContext`; verify `edu.Migrations/DesignTimeDbContextFactory.cs` fallback connection matches runtime config. Confirm no non-disposable DB carries a prior edu migration before squashing.

### Phase 3 — Country / region / zone model
1. Add `Country` entity; seed launch countries (IN, US, GB, DE/FR EU) system-wide first; other countries added generically on demand.
2. `OrgBranch` reference row provisioned by branch-sync polling worker listing tenants/branches from enricher-ai-extension (`GetTenantsAsync`/`GetBranchesAsync`); `TimeZoneId` from ai-ext branch record else country-default tz seed; `TimeZoneOverridden` flag protects manual corrections.
3. Tenant-resolution middleware resolves `CountryId` + `TimeZoneId` into `ITenantContext` (already reads claims). Country/zone come from tenant claims or branch reference row only — never from client query/body.

### Phase 4 — DateTimeOffset conversion (mandate)
1. Convert instant fields `DateTime`/`DateTime?` → `DateTimeOffset`/`DateTimeOffset?`: `OrgSession.StartDate/EndDate`, `OrgBatch.StartDate`, `Student.EnrollmentDate`, `FeeChallan.DueDate`, `TransportRouteSchedule.StartTime`/`CloseTime`, `Vechiles.InsuranceDueOn`/`RoadTaxDueOn`, audit timestamps.
2. Convert pure calendar dates → `DateOnly`: academic-year/term dates, exam dates, validity dates.
3. BAL/Seed/Worker: replace `DateTime.UtcNow`/`DateTime.Now` with zone-aware `DateTimeOffset`; due-checks in each worker poll cycle evaluated per branch zone from the branch reference row.
4. EF: Npgsql `timestamptz` mapping for `DateTimeOffset`; model-config test asserting no `DateTime` columns remain in edu schema (except approved `DateOnly`).
5. API JSON: `DateTimeOffset` serialized with offset (System.Text.Json default).

### Phase 5 — Tiered seed/master classification + auto-seed (seeders created new; none exist)
1. `GlobalMasterSeeder` (Tier G template per org — country-neutral study modes/levels/degrees/programs/streams; idempotent by org+name/code).
2. `CountryMasterSeeder(countryId)` (Tier C rows for that country only — fee types, tax rules, document types, curricula) + Tier A defaults.
3. `DemoSeeder` (Tier O sample fee plans/batches/classes — env-gated `Seed__DemoEnabled`, Development on, prod off).
4. Auto-seed worker (new `ResilientWorker` subclass in edu.Worker): Tier G once per org at onboarding; Tier C once per org+country when a branch country is detected; idempotent upserts, never overwrites org-edited values; evolves prospectively (retire via `IsActive=false`, never hard-delete referenced rows).
5. Seed bypass of tenant filters scoped to seeder worker/system context + design-time only.

### Phase 6 — Student/staff identity and API surface (ship backend)
1. Identity (constraint 3 — no user-management domain in edu): students/staff authenticate with tokens from enricher-ai-extension/IdP; edu validates JWT, maps claims/session → `ITenantContext`, stores `ExternalSubject` only. Student registration picks a branch/location → org from location, country/tz from branch reference row; enricher-ai-extension verifies OTP/issues tokens (edu never verifies OTPs or issues student tokens).
2. Controllers (staff console + student flows): Country, OrgBranch, OrgSession/OrgBatch/OrgClass/OrgClassSection, Course/Subject, FeePlan/FeeStructure/FeeType/FeeChallan (operational only), Student/StudentBatch, Staff/StaffBatch, Transport/TransportRoute/TransportRouteSchedule/Vechiles. Each: tenant-filtered, country-filtered masters, zone-aware times. Authorization: `[Authorize]` + per-endpoint permission policy; student/staff endpoints row-scoped (subject → `Student`/`Staff` row, own records only). Lifecycle transitions server-validated (no generic-CRUD on status/paid dates).
3. Worker jobs (new `ResilientWorker` subclasses in edu.Worker): (a) tenant enumeration + per-branch zone context init with per-branch failure isolation; (b) branch-sync (upsert from enricher-ai-extension); (c) fee-due reminder worker (zone-local due dates; posts reminder to enricher-ai-extension via `IEnricherAiClient` if a notification endpoint exists, otherwise logs for follow-up — no `INotificationService` dependency since none is registered/shared); (d) exam/result schedule worker; (e) transport schedule worker; (f) account-sync worker (provision/update/deactivate student/staff external subjects + post payment/voucher refs to enricher-ai-extension); (g) auto-seed worker (Phase 5.4). Each polls on `PollInterval` with base backoff/jitter; zone-local due-time logic. Per-branch try/catch so one tenant's failure never starves others.
4. Finance posting: every fee payment event syncs accounting to enricher-ai-extension via `IEnricherAiClient` (`CreatePaymentRequestAsync`/`CreateVoucherAsync`/`CreateFinanceDocumentAsync`); no payment is complete until its accounting posting exists. Worker-mode calls use `EnricherAi__ServiceToken`; user-mode calls pass through caller's bearer token.

## Validation
1. `dotnet build enricher-apps.sln` → 0 warnings/0 errors.
2. `./db-migration.sh edu 1_0_0 --env development` creates baseline + SQL script; `./db-apply.sh --env development` applies cleanly.
3. `edu.Api` `/health` OK; `edu.Worker` cycles OK (auto-seed + fee-reminder + account-sync workers run unattended).
4. Smoke-test `edu/rms/hms/tms` (`/health` + worker cycle) after shared Phase 1 changes (cross-app blast radius check).
5. Confirm no `DateTime` columns remain in edu schema (except approved `DateOnly`); confirm `CountryId` filters apply to Tier C masters; confirm no local `User`/`Account` tables in edu baseline migration.
6. Fee de-duplication: confirm `FeeType.AccountId`→`ExternalAccountRef`, `FeeChallan.SalesVoucherId`→`ExternalVoucherRef`/`ExternalInvoiceId`, `FeeChallanReceipt.ReceiptId`→`ExternalPaymentRef`, `FeeConcessionType.ReservationCategoryId` dropped, and `GetFeeVoucherResponse()`/`GetFeeVoucherDetail()` accounting reads removed; confirm `FeePenalityTypeRule.CalculateAmount()` remains pure edu.BAL logic.

## Risks
- Shared `EntityAudit.cs` (`OrgCountryEntityAudit`) change ripples to edu/rms/hms/tns → do shared change first, then rebuild all apps.
- Baseline regeneration is a squash — confirm no real DB carries a prior edu migration before removing history.
- enricher-ai-extension contract endpoints (account provisioning, finance posting) not yet confirmed → treat as external dependency; record missing routes, never build them in edu.

## Open questions (to confirm before Phase 0 completes)

**Resolved — namespace convention**: Keep `namespace IMS.CoreEntities` on all edu.Core domain entities; swap base classes to `Shared.Core.Domains.*` (`OrgEntityAudit`, `OrgBranchEntityAudit`, `EntityAudit`) and enums to `Shared.Core.Enums.*`. Minimizes ripple (no namespace renames across files/consumers). — *confirmed 2026-12-13*

- Real `IdentityAuthentication__Audience` value for `.env.qa`/`.env.uat`/`.env.production`.
- enricher-ai-extension account-provisioning and finance-document/payment-posting routes/payloads edu will consume (Phase 0.2 re-verification).
