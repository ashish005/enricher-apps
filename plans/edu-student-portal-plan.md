# edu Student Portal — Implementation Plan

## 0. References and constraints

- Feature spec: `/Users/apple/Downloads/edu/src/components/ims/StudentPortal.tsx`, `/Users/apple/Downloads/edu/src/types/ims.ts` (`Student`, `StudentBatch`, `FeeChallan`, `FeeChallanDetail`, `FeeChallanReceipt`, `FeeStructureSchedule`, `FeeReminder`, `Transport`, `Vechile`, `TransportRoute`, `TransportRouteSchedule`, `TransportUser`, `Subject`, `PortalNotice`, `StudentPortalSection`).
- Backend foundation: `.kilo/plans/1797140271937-edu-multi-region-modernization.md` (schema `edu`, country/branch/time-zone, `DateTimeOffset`/`DateOnly`, tiered seed, external sync). Accounting and user management are delegated to `enricher-ai-extension`; edu stores operational amounts plus `ExternalInvoiceId`/`ExternalVoucherRef`/`ExternalPaymentRef`/`ExternalAccountRef`.
- Stack: .NET 10 (existing edu solution) + Angular (repo standard; standalone + signals). The reference UI is React/TSX; translate feature-for-feature to Angular.
- Auth: tokens from enricher-ai-extension/IdP; edu stores `ExternalSubject` only and row-scopes to the student. Tenant/branch/country/time-zone from `ITenantContext`.
- External: `IEnricherAiClient` for student account provisioning and finance-document/voucher/payment posting/confirmation. Payment gateway/PSP is external; edu records receipts and syncs.
- Frontend: `frontend/cavu/src/portals/education/student-portal` (existing dashboard/user/enrolled/transaction views). Add fees/pay/receipts/transport/academics/notices routes/modules; keep existing admin/fee views separate.
- Cross-cutting: automation, multi-provider/third-party support, offline-first, and local+external are defined in `plans/edu-platform-cross-cutting-plan.md`; this plan references them and adds role-specific behavior.

## 1. Goal

Deliver a student self-service portal for fees (challans, balances, online payment, receipts/vouchers, installment schedule), transport, academics/subjects, and notices/fee reminders — with correct balances/status, external payment sync, and row-scoped access.

## 2. Modules we can implement

| # | Module | Scope | Notes |
|---|--------|-------|-------|
| 1 | Student dashboard | Total billed, paid to date, balance due, concession applied, active challans with pay/voucher, transport card, recent notices | Derived from existing fee/transport/notice data |
| 2 | My fees & payments | Challan list (no, due, total, paid, balance, status, actions), full installment schedule (fee components/tax/amounts) | Reuses `FeeChallan*`, `FeeStructure*`, `FeeStructureSchedule` |
| 3 | Online payment & receipts | Pay modal (amount ≤ balance, mode, reference), create receipt, post to ledger externally, receipt list, printable voucher | Idempotent by reference/payment id; external confirmation |
| 4 | Receipts & vouchers | Payment history (receipt ref, challan, date, mode/UTR, amount, voucher), print voucher | Reuses `FeeChallanReceipt` |
| 5 | My transport | Assigned route, vehicle, operator/vendor, daily timings, monthly fee; opt-in message if unassigned | Reuses `Transport*`/`TransportUser`; opt-in is admin/transport office |
| 6 | Academics & subjects | Program/course, batch/class/section, enrollment IDs (roll/application form), enrolled subjects | Reuses `Course*`, `Subject`, `OrgBatch/Class/ClassSection`, `StudentBatch` |
| 7 | Notices & fee reminders | Official announcements (audience student/all) and scheduled fee reminders | Reuses `PortalNotice`, `FeeReminder` |
| 8 | Status/overdue/penalty display | Paid/Partially Paid/Overdue, overdue days, penalty (from `FeePenalityTypeRule`) where applied | Pure BAL logic; optional challan recalc |
| 9 | Print/exports | Printable challan/receipt voucher; optional fee statement CSV | Client print or server PDF |
| 10 | Automation/workers | Challan generation from fee schedules, fee-due reminders, overdue/penalty recalc, payment status polling/external sync, notices | Per-branch zone-aware, idempotent |

## 2b. Cross-cutting platform requirements (role-specific)

See `plans/edu-platform-cross-cutting-plan.md` for the full platform model. Role-specific behavior:

- **Automation:** challan generation from fee schedules (idempotent per schedule/student), fee-due reminders, overdue/penalty recalculation, payment status polling/external sync, transport/academic sync, offline queue flush, scheduled reconciliation. Per-branch/zone-aware, retries/DLQ/alerts.
- **Multi-provider / third-party:** payment gateway/PSP for online payments (UPI/card/bank/net banking, partial/refunds, webhooks, sandbox/prod, failover); notification provider for reminders/notices; accounting/finance-document provider (enricher-ai-extension or configured ERP) for receipts/vouchers/ledger posting; optional identity/ERP. Configure per institution/requirement with capability-based selection, failover, secret storage, idempotent calls, and reconciliation. Adding a provider = adapter + config (no domain changes).
- **Offline-first:** cache challans/details/receipts/transport/subjects/fee reminders/notices; view/print vouchers offline. Online payment requires the gateway/PSP; offline, support queued payment/offline cash/offline reference entry (per policy) that syncs and reconciles — never mark paid until confirmed. Queue submissions/references idempotently; background sync on reconnect; pending/sync states; conflicts server-authoritative for money/status (field-level/LWW for non-critical with audit). Define supported offline payment modes and security.
- **Local + external:** local edu DB operational for students/challans/receipts/transport/academics/notices; external identity/accounts and finance-document/voucher/payment posting (enricher-ai-extension or configured provider); payment gateway external; optional ERP. Support local-only/external-primary/hybrid modes; outbox/inbox, idempotent dual-write, import/migration, fallback/local mode when external/gateway is unavailable; source-of-truth matrix; reconciliation; no local accounting/user tables (external refs only).

Shared/prerequisite modules: country/branch/time-zone, edu persistence/migrations, fee/transport/academic entities and seed, external sync, auth/tenant plumbing, error/logging conventions. Admin/ops modules (student enrollment, challan generation, fee-plan setup, transport assignment, ledger/reports) are shared and owned by the admin/fee plan; this portal consumes their data.

## 3. Data model (reuse; minimal additions)

Reuse existing edu entities: `Student`, `StudentBatch`, `Course`, `CourseSection`, `Subject`, `OrgSession`, `OrgBatch`, `OrgClass`, `OrgClassSection`, `FeePlan`, `FeeStructure`, `FeeStructureSchedule`, `FeeChallan`, `FeeChallanDetail`, `FeeChallanReceipt`, `FeeReminder`, `FeePenalityType(Rule)`, `Transport`, `Vechiles`, `TransportRoute`, `TransportRouteSchedule`, `TransportUser`.

Possible additions/changes only if missing:
- Ensure `FeeChallan` has `ExternalInvoiceId`/`ExternalVoucherRef`, `FeeChallanReceipt` has `ExternalPaymentRef`, and shared `PaymentMethod` (per multi-region plan).
- `StudentBatch` must carry `FeePlanId`, `FeeConcessionTypeId`, class/section/course/batch, roll/application form (reference shape).
- `TransportUser` links student ↔ vehicle/route (reference shape).
- Optional `StudentPortalPreference` (not in reference; skip unless needed).

No local accounting/journal tables: receipts are operational; ledger posting is external.

## 4. Business rules and validation

- Balances: `paid = sum(FeeChallanReceipt.paid)`; `balance = totalFee − paid`; status derived: `Paid` if balance ≈ 0, `Overdue` if due date < today and balance > 0, else `Partially Paid`/`Open`. Use tolerance for decimals.
- Overdue days and penalty: compute from due date and `FeePenalityTypeRule` (fixed/percentage, daily/day-range) when applicable; either store on challan or compute on read (choose one; keep consistent).
- Online payment: amount ≤ balance (allow partial); mode from allowed set; reference required/idempotent; create receipt and sync payment/voucher externally; only mark challan settled/paid when confirmed (or immediately in demo, with external confirmation in production). Duplicate submissions prevented by reference/idempotency key.
- Receipts: immutable once posted; reference/voucher stored; print DTO includes details and totals.
- Transport: display active `TransportUser` for the student; route/vehicle/schedules active; no self opt-in (admin/transport assigns).
- Academics: subjects by the student's `CourseSection`; enrollment/batch/class/section from `StudentBatch`.
- Notices: audience `student` or `all`; fee reminders listed (global or plan-specific per reference).
- All reads/writes tenant/branch/country/zone aware; `DateTimeOffset`/`DateOnly` rules; concurrency/idempotency on writes.

## 5. API surface (edu.Api)

Auth: JWT/`ITenantContext`; authorization policies (student self, admin/ops). Row scoping: resolve `ExternalSubject` → `Student` → `StudentBatch`; all student endpoints return only that student's data.

- `GET /api/edu/students/me` — profile + enrollment summary (course/batch/section, roll/form, fee plan/concession).
- `GET /api/edu/students/me/challans` — list with derived paid/balance/status/overdue.
- `GET /api/edu/students/me/challans/{id}` — detail with details/receipts (print DTO).
- `POST /api/edu/students/me/challans/{id}/receipts` — record online payment (amount, mode, reference, paidAt); idempotent; syncs externally.
- `GET /api/edu/students/me/receipts` — payment history.
- `GET /api/edu/students/me/fee-schedules` — installment schedule for the student's fee plan.
- `GET /api/edu/students/me/fee-reminders` — scheduled reminders.
- `GET /api/edu/students/me/transport` — assigned route/vehicle/operator/schedules or empty.
- `GET /api/edu/students/me/academics` — program/course/batch/section/subjects.
- `GET /api/edu/students/me/notices` — audience-filtered.
- `GET /api/edu/students/me/challans/{id}/print` — printable voucher (server PDF or print DTO).
- Optional: `GET /api/edu/students/me/statement` — fee statement (CSV/PDF).

Admin/ops (prerequisite, not student-facing): student enrollment, challan generation, fee-plan setup, transport assignment, penalty recalc, ledger/reporting.

## 6. UI (Angular)

Frontend: `frontend/cavu/src/portals/education/student-portal` (existing dashboard/user/enrolled/transaction views). Add fees/pay/receipts/transport/academics/notices routes/modules; keep existing admin/fee views separate.

- Routes (student self-service): `dashboard`, `fees`, `receipts`, `transport`, `academics`, `notices`.
- Components: student-dashboard (totals + active challans + transport card + notices), fees (challans table + installment schedule + pay modal), receipts (list + print), transport (route/vehicle/timings or opt-in message), academics (program/batch/subjects), notices (announcements + reminders), printable voucher modal.
- Mirror reference behavior: dashboard cards and active challans with Pay Now/Voucher; fees table with total/paid/balance/status and Pay/Print; full installment schedule; receipts table with print; transport details; academics identifiers/subjects; notices + fee reminders; pay modal (amount, mode UPI/Card/Bank Transfer, reference) with success banner; voucher modal with components/tax/concession and totals.
- States: loading/empty/error, overdue highlighting, settled state, payment success message; print via `window.print`/server PDF.
- Offline/sync + payment states: cached challans/receipts/transport/subjects/reminders, offline print; pay/pending states show queued/awaiting-confirmation/failed, never falsely paid; reconcile on reconnect; provider failures with retry/fallback.
- Services: `EduStudentService` (or split fee/transport/academics/notices), signals/store as needed; reuse money/date/format utilities.

## 7. Seed/demo

- Seed students with enrollments (student batch → class/section/course/section/batch/fee plan/concession), fee plans/structures/schedules, challans (some fully paid, some partial, some overdue), receipts (partial/full), transport assignments (routes/vehicles/schedules; some unassigned), subjects, notices, and fee reminders.
- Include scenarios: one fully settled student, one with open balance, one overdue; one with transport, one without; multiple fee components and concession.
- Ensure derived balances/status/overdue and dashboard totals are correct; idempotent/env-gated/tenant-aware seed; no local accounting rows.

## 8. Automation/workers (edu.Worker)

- Challan generation: create challans from active `FeeStructureSchedule` per student/batch (idempotent by schedule/challan), respecting plans/sessions.
- Fee-due reminders: zone-local due dates; use `FeeReminder` windows; notify/queue reminders (external notification if available; otherwise log/follow-up per multi-region plan).
- Overdue/penalty: recompute overdue days and penalties (stored or derived); keep consistent with reads.
- Payment sync: poll/confirm external payment status; store `ExternalPaymentRef`; update receipts/challan status; retry idempotently.
- Transport/academic sync: keep assignments/enrollments consistent with source systems (if applicable).
- Notices: publish/schedule.
- All `ResilientWorker`, per-branch isolation, distributed locks where needed, idempotent, zone-aware.

## 9. Phased plan

- P0 — Confirm and scaffold: confirm frontend location/Angular version; verify enricher-ai-extension account/finance-document/payment contracts; ensure fee/transport/academic entities/seed and external refs exist; migration if additions needed; API/auth conventions.
- P1 — Read paths + fees: me/profile, challans list/detail, fee schedules, receipts list, notices, academics, transport read; dashboard; seed; tests for balances/status.
- P2 — Online payment + receipts + print: pay endpoint (idempotent), receipt creation, external sync/confirmation, receipts list, voucher print, error/retry handling.
- P3 — Automation: challan generation, reminders, overdue/penalty, payment status sync, transport/academic sync, notifications.
- P4 — Hardening: statement/export, accessibility, print styling, performance, observability, production seed/config, docs.

## 10. Acceptance criteria

- Student sees only their own challans/receipts/transport/academics/notices; balances/status/overdue correct (including partial/overdue/settled scenarios).
- Online payment creates a receipt, updates balance/status, and syncs externally idempotently; duplicates rejected; confirmation/retry handled.
- Receipts and voucher print correctly; installment schedule and concession display correctly; transport/academics/notices match data.
- Seed yields expected dashboard/queue numbers; build clean; tests cover balance math, status/overdue, payment idempotency, scoping, and external-sync failure/retry; no local accounting/user tables; tenant/branch/country/zone aware.
- Offline cached views and queued payment/reference submissions sync idempotently; payments are never falsely marked paid; PSP/accounting provider failover and reconciliation work; automated challan/reminder/sync jobs run idempotently per branch.

## 11. Risks and open questions

Confirmed (2026-12-25): providers = payment gateway/PSP, notifications, accounting/ERP, identity/HR; offline = web/PWA only; offline payments = queued/offline reference reconciled later (never falsely paid); source of truth = hybrid (local operational + external identity/accounting via enricher/PSP/ERP/HR).

Remaining open:
- PSP contract and confirmation model (sync vs webhook/polling); ledger posting order vs receipt status; provider failover/reconciliation and secret management.
- Which offline payment modes are allowed (queued/offline cash/reference) and when status becomes confirmed; conflict/duplicate handling on sync.
- Challan generation ownership (student portal assumes challans exist) and fee-schedule edge cases (lapses, changes, concessions, refunds).
- Migration/parallel-run for local/external modes; auth token flow.
- Whether penalty is stored on challan or derived; refunds/adjustments not in the reference scope — confirm.
