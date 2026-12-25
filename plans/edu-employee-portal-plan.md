# edu Employee Portal — Implementation Plan

## 0. References and constraints

- Feature spec: `/Users/apple/Downloads/edu/src/components/ims/EmployeePortal.tsx`, `/Users/apple/Downloads/edu/src/types/ims.ts` (`Employee`, `PayslipRecord`, `LeaveRequest`, `ExpenseClaim`, `PortalNotice`, `EmployeePortalSection`).
- Backend foundation: `.kilo/plans/1797140271937-edu-multi-region-modernization.md` (schema `edu`, country/branch/time-zone, `DateTimeOffset`/`DateOnly`, tiered seed, external sync). Accounting and user management are delegated to `enricher-ai-extension`; no local `User`/`Account`/`Voucher`/journal tables in edu.
- Stack: .NET 10 (existing `edu.Api`/`edu.BAL`/`edu.Infra`/`edu.Worker`/`edu.Migrations`) + Angular (repo standard; standalone + signals). The reference UI is React/TSX; translate feature-for-feature to Angular.
- Auth: tokens issued by enricher-ai-extension/IdP; edu stores `ExternalSubject` only and row-scopes to the staff member. Tenant/branch/country/time-zone come from `ITenantContext`, never the request body.
- External: `IEnricherAiClient` for staff account provision/update and finance-document/voucher posting for paid claims. Store `ExternalAccountRef`, `ExternalVoucherRef`, `ExternalPaymentRef`; keep edu operational.
- Frontend: `frontend/cavu/src/portals/education/employee-portal` (existing admin/academics/fee modules). Add staff self-service routes/modules under it (or a sibling `staff-portal`); keep admin routes separate.
- Cross-cutting: automation, multi-provider/third-party support, offline-first, and local+external are defined in `plans/edu-platform-cross-cutting-plan.md`; this plan references them and adds role-specific behavior.

## 1. Goal

Deliver staff self-service (payslips, expense claims, leave) plus manager/finance approvals, staff directory, and notices — with automation, auditability, and external ledger posting — built on the existing edu backend foundation.

## 2. Modules we can implement

| # | Module | Scope | Notes |
|---|--------|-------|-------|
| 1 | Staff master & directory | Staff/StaffBatch, employee code, designation, department, contact, salary, allowances, tax %, bank last4, `canApprove`, leave quota, join date, active | Reference `Employee`; aligns with plan's `Staff`/`StaffBatch` |
| 2 | Payslips & tax | Monthly earnings/deductions/net, voucher ref, pay date, status (`Paid`/`Processing`), printable slip, CSV export | Idempotent per staff+period |
| 3 | Expense claims | Claim no, date, expense account (external code/ref), description, amount, tax, receipt ref, status (`Pending`/`Approved`/`Paid`/`Rejected`), reviewer | Submit self; approve/pay by approver |
| 4 | Leave requests | Type (`Casual`/`Sick`/`Earned`/`Academic`), from/to, days, reason, applied date, status, reviewer; annual quota/balance | Inclusive days, overlap/quota validation |
| 5 | Approvals queue | Pending claims (reject / approve & pay+post to ledger) and pending leaves (approve/reject) | Only for `canApprove`/permission |
| 6 | Notices & bulletins | Audience (`employee`/`all`), title, date, issuer, body | Staff/all filtering |
| 7 | Dashboard | Latest net pay, pending reimbursements, leave balance, approvals count/bank last4, recent payslips/claims, notices | Role-aware |
| 8 | Exports & print | Payslip PDF/print, payslips CSV, optional claim/leave list export | Server print DTO or client print |
| 9 | Automation/workers | Monthly payroll run, approved-claim posting/retry, leave accrual/notices, staff external-account sync, dashboard freshness | Per-branch zone-aware, idempotent |
| 10 | External integrations | Staff account sync, paid-claim finance document/voucher + payment ref, failure logging/retry | Consume `IEnricherAiClient` only |

## 2b. Cross-cutting platform requirements (role-specific)

See `plans/edu-platform-cross-cutting-plan.md` for the full platform model. Role-specific behavior:

- **Automation:** monthly payroll/payslip generation (idempotent per staff/period); approved-claim posting/retry to the configured accounting/finance provider; leave accrual/approval notifications; staff external-account sync; dashboard freshness; offline queue flush; scheduled reconciliation of payslips/claims/ledger refs. Per-branch, zone-aware, distributed locks for payroll, retries/DLQ/alerts.
- **Multi-provider / third-party:** identity/HR provider for staff accounts; accounting/finance-document provider for paid claims (or enricher-ai-extension by default); notification provider for leave/claim/payroll messages; optional payroll/ERP provider. Configure per institution/branch/requirement with capability-based selection, failover, secret storage, webhooks, idempotent calls, and reconciliation. Adding a provider = adapter + config (no domain changes).
- **Offline-first:** cache payslips, leave balance/quota, claims/leaves history, directory, and notices; allow offline claim/leave submission queued locally and flushed on reconnect (idempotent, server-authoritative validation). Approvals remain server-side/online (or queued decisions with conflict handling). Show pending/sync states; do not mark approved until confirmed. Offline payslip view/print from cache. Conflicts: server authoritative for money/status; non-critical edits field-level/LWW with audit. Define offline submission limits and security/encryption.
- **Local + external:** local edu DB is operational for staff/payslips/leave/claims/notices; external identity/accounts and finance-document/voucher posting (enricher-ai-extension or configured provider); optional payroll/ERP/HR provider. Support local-only, external-primary, and hybrid modes per requirement; outbox/inbox, idempotent dual-write, import/migration, and fallback/local mode when external is unavailable. Source-of-truth matrix per domain; reconciliation; no local accounting/user tables (external refs only).

Shared/prerequisite modules (from the multi-region plan, not re-implemented): country/branch/time-zone model, edu persistence/migrations, external sync service, seed infrastructure, auth/tenant plumbing, error/logging conventions.

## 3. Data model to add (edu.Core)

All inherit the existing shared audit bases (`OrgEntityAudit`/`OrgBranchEntityAudit`); use `DateTimeOffset` for instants and `DateOnly` for calendar dates. Namespace `IMS.CoreEntities`, consistent with existing entities.

- `Staff` (reference `Employee`): `EmployeeCode`, names, `Designation`, `Department`, email/phone, `JoiningDate`, `MonthlySalary`, `Allowances`, `TaxWithheldPercent`, `BankAccountLast4`, `CanApprove`, `AnnualLeaveQuota`, `ExternalSubject`, `IsActive`, org/branch/country as per base. Optional `StaffBatch` for hiring/contract history.
- `Payslip`: `StaffId`, `Period` (month/year or `DateOnly` period), `BasicSalary`, `Allowances`, `TaxDeduction`, `OtherDeductions`, `NetPay`, `VoucherRef`, `PayDate`, `Status` (`Processing`/`Paid`), `ExternalVoucherRef`, `ExternalPaymentRef`, `PaymentMode`, `IsActive`, audit. Unique on (staff, period) for idempotency.
- `LeaveRequest`: `StaffId`, `LeaveType` (enum), `FromDate`/`ToDate` (`DateOnly`), `Days`, `Reason`, `AppliedOn`, `Status` (`Pending`/`Approved`/`Rejected`), `ReviewedBy`, optional decision date, audit. Unique/overlap checks in service.
- `LeaveBalance` (optional but recommended): `StaffId`, `Year`, `AnnualQuota`, `ApprovedDays`, `Accrual`, `Residual`; derived from leaves if not materialized.
- `ExpenseClaim`: `ClaimNo` (unique), `StaffId`, `Date`, `ExpenseAccountCode` (external COA code) + optional `ExternalAccountRef`, `Description`, `Amount`, `TaxAmount`, `ReceiptRef`, `Status` (`Pending`/`Approved`/`Paid`/`Rejected`), `ReviewedBy`, `ExternalVoucherRef`/`ExternalPaymentRef`, optional linked operational expense ref, audit.
- `PortalNotice`: `Audience` (`employee`/`all`), `Title`, `Date`, `Issuer`, `Body`, audit. Reuse shape for student notices (separate audience or shared notices with audience).
- Optional `PayrollRun` for generation/audit (period, generated count, status).

Do not add local accounting/journal/account entities; expense account is an external COA code/ref, and ledger posting is external.

## 4. Business rules and validation

- Payslip: net = basic + allowances − tax − other deductions; status transitions `Processing → Paid`; one slip per staff/period (idempotent regenerate only if allowed); pay date and period validated.
- Leave: inclusive day count; no overlapping approved/pending requests for the same staff; requested days ≤ remaining balance (unless policy overrides); rejection leaves balance unchanged; reviewer required on decision; decisions audited.
- Claims: amount and tax ≥ 0 with amount > 0; expense account must exist externally or be a valid configured code; status transitions `Pending → Approved → Paid` or `→ Rejected`; "Pay & Post" posts to the ledger externally, stores the external voucher/payment ref, then marks `Paid` (or marks then posts with retry — define order; prefer post-then-mark with idempotent retries); duplicate submission prevented by claim no/reference.
- Approvals: only staff with `CanApprove`/the approval permission may act; cannot approve own claim/leave (policy); actions audited with reviewer.
- Notices: audience filtering; staff sees `employee` and `all`.
- All writes tenant/branch/country/zone aware; concurrency via optimistic concurrency or idempotency keys; external calls degrade gracefully and are retryable.

## 5. API surface (edu.Api)

Authentication: existing JWT/`ITenantContext`; authorization policies (self, approver, admin). Row scoping: resolve `ExternalSubject` → `Staff`; staff endpoints return only that staff's data; approver endpoints scoped by permission.

Staff self-service:
- `GET /api/edu/staff/me` — profile/directory summary (bank last4, leave quota, approvals flag).
- `GET /api/edu/staff/me/payslips` — list (period desc).
- `GET /api/edu/staff/me/payslips/{id}` — detail/print DTO.
- `GET /api/edu/staff/me/claims` — list.
- `POST /api/edu/staff/me/claims` — create (idempotent by claim no/ref).
- `GET /api/edu/staff/me/leaves` — list.
- `POST /api/edu/staff/me/leaves` — create (validated).
- `GET /api/edu/staff/me/notices` — audience-filtered.
- `GET /api/edu/staff/me/balance` — leave balance + pending totals (or fold into `/me`).

Approver:
- `GET /api/edu/approvals/leaves?status=Pending`.
- `POST /api/edu/approvals/leaves/{id}/approve` and `/reject` (reviewer, optional comment).
- `GET /api/edu/approvals/claims?status=Pending,Approved`.
- `POST /api/edu/approvals/claims/{id}/approve`, `/reject`, `/pay` (pay posts externally then marks Paid).

Admin/ops (setup, if exposed): staff CRUD, payroll run/generate, notice CRUD, claim/leave oversight. Keep lifecycle transitions server-validated; no generic status CRUD.

CSV/print: `GET /api/edu/staff/me/payslips/export` (CSV) and a print-friendly payslip DTO/view (server PDF optional).

## 6. UI (Angular)

Frontend: `frontend/cavu/src/portals/education/employee-portal` (existing admin/academics/fee modules). Add staff self-service routes/modules (recommended `views/staff/...` or a sibling `staff-portal`), keeping admin routes separate.

- Routes (staff self-service): `dashboard`, `payslips`, `claims`, `leaves`, `approvals`, `directory` (notices accessible from dashboard/directory or a notices tab).
- Components: employee-dashboard, payslips-list + payslip-print, claims-list + claim-form-modal, leaves-list + leave-form-modal, approvals-queue (claims/leaves tabs), directory, notices; shared money/date/format utilities.
- Mirror reference behavior: dashboard cards (latest net pay, pending reimbursements, leave balance, approvals queue/bank last4), recent payslips/claims, staff bulletins; payslips table + CSV + view/print; claims table + new-claim modal (date, expense account, description, amount, tax, receipt ref); leaves table + apply-modal (type, from/to, reason, computed days); approvals with Reject / Approve / Pay & Post to Ledger (role-gated); directory table.
- Role-based nav/actions (`canApprove`); loading/empty/error states; success toasts; confirm dialogs for decisions; print via `window.print` or server PDF.
- Offline/sync + provider states: cached reads with pending/queued submissions, sync/offline banner, payslip print from cache; claim posting/posting retries show pending/confirmed/failed and retry; never show final paid/approved until confirmed.
- Services: `EduStaffService`, `EduPayrollService`, `EduExpenseService`, `EduLeaveService`, `EduApprovalService`, `EduNoticeService` (or one `EduPortalService`), signals/store as needed.

## 7. Seed/demo

- Seed 3–5 staff (including one approver), 6–12 months of payslips, leave requests (pending/approved/rejected across types), expense claims (pending/approved/paid/rejected), staff notices, and directory entries.
- Ensure dashboard math is correct (latest net pay, pending reimbursement total, leave remaining = quota − approved days, approvals counts), and external refs are placeholders that sync gracefully.
- Env-gated demo seed, idempotent, tenant/branch/country aware; never overwrite org-edited rows.

## 8. Automation/workers (edu.Worker)

- Payroll run: generate monthly payslips for active staff (idempotent by staff/period); status Processing then Paid on external posting/schedule.
- Claim processing: retry external finance-document/voucher posting for approved claims; store refs; mark Paid; log/alert on failure.
- Leave: accrual/balance maintenance; notifications on submit/decision.
- Staff external-account sync (provision/update/deactivate) via `IEnricherAiClient`, per branch, with retry/backoff.
- Dashboard freshness: derived queries, no cache invalidation complexity; optional notifications worker.
- All workers: `ResilientWorker`, per-branch try/catch, distributed lock for payroll runs, zone-local timing, idempotent.

## 9. Phased plan

- P0 — Confirm and scaffold: confirm frontend location (cavu portal vs standalone edu app) and Angular version; verify enricher-ai-extension account/finance-document contracts; add Staff/Payslip/LeaveRequest/ExpenseClaim/PortalNotice entities + migration; seed infrastructure; API/auth conventions.
- P1 — Read paths and self-service submissions: staff/me, directory, payslips list/detail/print/CSV, claims submit, leaves submit, notices; seed data; basic tests.
- P2 — Approvals and dashboard: approver queues and actions (approve/reject; pay+external post), role gating, dashboard, leave balance, notifications, validation polish.
- P3 — Automation and integrations: payroll run worker, claim posting/retry, staff account sync, idempotency/concurrency, error handling, audit.
- P4 — Hardening: exports, accessibility, print styling, performance, observability, production seed/config, docs.

## 10. Acceptance criteria

- Staff sees only their own payslips/claims/leaves/notices; approver sees and acts on the queue; cannot act outside permission.
- Payslip math correct; print/CSV work; leave days/balance/overlap rules hold; claim/leave transitions enforced and audited.
- Paid claim has an external voucher/payment ref and ledger posting (or a clear retry state); failures retry without duplicates.
- Seed yields expected dashboard/queue numbers; build is clean; tests cover math, transitions, scoping, idempotency; no local accounting/user tables; all data tenant/branch/country/zone aware.
- Offline queued claim/leave submissions sync idempotently; pending/confirmed states clear; provider failover/reconciliation works; automated payroll/claim/leave jobs run idempotently per branch.

## 11. Risks and open questions

Confirmed (2026-12-25): providers = payment gateway/PSP, notifications, accounting/ERP, identity/HR; offline = web/PWA only; offline payments = queued/offline reference reconciled later (never falsely paid; N/A for employee financial actions, but offline submissions follow the same rule); source of truth = hybrid (local operational + external identity/accounting via enricher/PSP/ERP/HR).

Remaining open:
- Payroll source of truth (HR/payroll system vs edu) and tax/PF/ESI rules — confirm before P1.
- Exact provider contracts/posting order for identity/accounting/notifications; failover/reconciliation and secret management.
- Offline submission limits/conflict rules/token-session limits/device matrix for web/PWA.
- Migration/parallel-run for local/external modes; auth token flow.
- Accounting delegation: confirm expense account is external-only (no local ledger). If local double-entry is required, it conflicts with the existing edu plan and needs a decision.
