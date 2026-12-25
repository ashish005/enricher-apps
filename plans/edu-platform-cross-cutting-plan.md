# edu Platform — Cross-Cutting Plan (Automation, Multi-Provider, Offline, Local + External)

This plan covers platform-wide concerns for the edu employee and student portals. The role plans (`edu-employee-portal-plan.md`, `edu-student-portal-plan.md`) define domain modules; this plan defines how the platform automates, integrates with many providers, works offline, and supports local and external systems.

## 1. Principles

- **Automation-first:** scheduled/idempotent jobs handle routine work; humans only handle exceptions and approvals that require judgment.
- **Provider-agnostic / open:** domain code depends on abstractions; third-party providers are adapters configured per institution/requirement. No hard-coded vendor in the domain.
- **Offline-first where it matters:** staff/students can view and queue work without connectivity; the server remains authoritative for money and status.
- **Local + external:** support local operational storage and external systems; source of truth is configurable per domain; graceful degradation and reconciliation.
- **Safe by default:** idempotency, retries with bounds, secrets management, audit, PCI/privacy compliance, and no duplicate side effects.

## 2. Architecture

- **Local (edu):** `edu.Api`/`edu.BAL`/`edu.Infra`/`edu.Worker`/`edu.Migrations` (schema `edu`) as the operational system of record for configurable domains (students, batches, fee plans, challans, receipts, staff, payslips, leave, claims, notices, transport, academics).
- **External systems:** `enricher-ai-extension` (identity/accounts, finance documents/vouchers/payment requests), payment gateways/PSPs, notification providers (SMS/email/push), optional ERP/accounting, payroll/HR, identity/IdP.
- **Provider layer:** interfaces → adapters → registry/factory; per-institution/per-branch/per-requirement configuration; capability discovery; secret storage; resilience (timeouts, circuit breaker, retries with idempotency, fallback, webhooks, reconciliation).
- **Async messaging:** outbox (local domain events → external) and inbox (external webhooks/responses → local), workers, retries/backoff, dead-letter, distributed locks, idempotency keys, correlation IDs, observability.
- **Offline:** Angular PWA/service worker + IndexedDB/SQLite cache + sync engine + queued mutations + background sync + conflict resolution. Server authoritative for money/status; queued submissions reconcile when online.

## 3. Multi-provider model ("many providers, flexible per requirement, third-party")

- **Contracts (examples):**
  - `IPaymentProvider`: initiate/capture/refund/status/webhook; modes (UPI/card/bank/net banking), settlement, partial payments, refunds, sandbox/prod.
  - `INotificationProvider`: SMS/email/push; templates, delivery status, opt-outs.
  - `IAccountingProvider` / `IFinanceDocumentProvider`: COA, journal/voucher/finance document, payment posting, status.
  - `IIdentityProvider`: provision/update/deactivate subject, external subject mapping.
  - Optional: `IPayrollProvider` (if payroll is outsourced), `IDocumentProvider` (PDF/voucher printing), `IItemProvider`/LMS if expanded.
- **Capabilities:** supported operations, currencies, payment modes, settlement/fees, webhooks, sandbox, recovery, offline limitations. Provider selection uses capabilities + institution config, not assumptions.
- **Configuration:** per institution/branch/requirement (e.g., fee payment method, employee pay posting, notification channel), provider order/failover, feature flags, credentials in a secret store (never in DB/source), data mapping.
- **Resilience:** circuit breaker, timeouts, bounded retries with idempotency, automatic fallback to another provider, webhook verification/replay, dead-letter + alerts, reconciliation of pending/unknown states.
- **Mapping/IDs:** store external refs (`ExternalAccountRef`, `ExternalVoucherRef`, `ExternalPaymentRef`, `ExternalInvoiceId`); map external codes/IDs/taxes/currency/dates; keep local operational records.
- **Adding a provider:** implement the interface + registration/config; no domain edits; contract/sandbox tests, failure injection, webhook replay, reconciliation tests.
- **Open/extensible:** adapter interface + example third-party adapters; configurable per requirement; standards/mappings where applicable (e.g., payment/notification schemas) without locking to one vendor.

## 4. Automation model

- **Workers:** domain/branch workers (payslip/payroll run, challan generation, fee-due reminders, overdue/penalty, payment/account sync, offline queue flush, maintenance). Poll/schedule with zone-aware timing, per-branch try/catch, distributed locks for multi-step runs.
- **Idempotency:** unique keys/periods, outbox/inbox dedupe, at-least-once + dedupe, idempotent external calls; safe re-runs.
- **Orchestration:** ordered steps (calculate → post → confirm → notify), per-step timeouts/fallbacks, retries with backoff, DLQ, alerts; automation rules configurable (e.g., auto-approve within policy, auto-challan, auto-remind).
- **Reconciliation:** compare local vs external (payments, vouchers, accounts, payroll), detect/mismatch, repair, report; scheduled + on-demand; handles unknown/in-flight states.
- **Observability:** structured logs, metrics, traces, job status/audit, dashboards/alerts; offline sync status; provider health/failover events.
- **Human-in-the-loop:** approvals/exceptions remain queued for authorized staff; automation prepares/post where allowed.

## 5. Offline-first model

- **Scope:** web/PWA first (optionally mobile); offline reads of cached masters/details; offline queued writes for eligible actions (claims, leave, profile updates, payment references/offline cash/queued payment). Financial status remains server-authoritative.
- **Storage:** IndexedDB (structured data) + service worker cache; encryption for sensitive data; least data cached; secure token handling/session limits; retention/cleanup.
- **Sync engine:** queue entries with idempotency keys (user/device/entity/version/operation); background sync on reconnect; ordered/parallel as appropriate; retry/backoff; partial-failure handling; clear pending states when confirmed.
- **Conflict resolution:** server authoritative for financials/status/approvals; non-critical local edits use field-level/last-write-wins with audit; conflicts surface for resolution rather than silent overwrite; idempotent retries prevent duplicates.
- **Offline UX:** cached payslips/leave balance/directory/notices (employee); cached challans/receipts/transport/subjects/fee reminders (student); printable vouchers; offline banner/sync indicator; pending/queued labels; when online, sync and reflect confirmed status; clear messaging that payments are not settled until confirmed.
- **Offline payments:** do not falsely mark paid; queue the payment/offline reference and reconcile with the gateway/PSP/office when online (or record cash/offline receipt per policy). Define supported offline payment modes per institution.
- **Security/compliance:** encrypted storage, access control on sync, audit, device/session management, PCI scope kept with PSP/gateway (no card data in edu), privacy/consent.
- **Testing:** offline/online transitions, duplicates/retries, conflicts, partial sync, token expiry, large datasets, background-sync reliability.

## 6. Local + external (support both)

- **Source-of-truth matrix (per domain):** local (edu), external (enricher-ai-extension/PSP/ERP/HR/payroll/IdP), or hybrid; direction (local→external, external→local, bidirectional); conflict rule; fallback behavior.
- **Modes:** local-only, external-primary, hybrid (local operational + external accounting/identity), configurable per institution/requirement. Examples: operational fee/staff/leave data local; identity/accounts and finance documents/vouchers external via enricher-ai-extension; payments via configured PSP; optional ERP/accounting bidirectional; payroll via HR/payroll provider if used.
- **Sync:** outbox/inbox, idempotent dual-write, import/migration, read models/caches, reconciliation; when external is unavailable, queue/local-mode fallback and catch up when available (never silently drop).
- **Data governance:** classification/retention/audit, secrets, PCI/privacy, consent, migration/cutover, mapping/validation, rollback.
- **Open/extensible:** adapters and config allow switching providers or adding local/external paths without domain changes; duplicate systems supported during migration (parallel run) with reconciliation.

## 7. Delivery phases

- **P0 — Platform foundation:** provider interfaces/registry/config/secret store; outbox/inbox + worker framework with retries/locks/DLQ; offline sync skeleton (queue/storage/service worker); source-of-truth matrix and config model; observability baseline.
- **P1 — Providers + automation:** payment, notification, accounting/finance-document, identity adapters (sandbox + fallback); payroll/challan/reminders/sync workers; reconciliation jobs; first provider integrations.
- **P2 — Offline:** PWA/service worker, IndexedDB cache, sync engine, queued submissions, offline views/print, conflict resolution, offline payment policy; end-to-end offline tests.
- **P3 — Scale/ops:** monitoring/DLQ/reconciliation at scale, multi-tenant/branch, security hardening, load/soak, migration/import, runbooks.
- **P4 — Extensibility:** more providers, advanced automation rules, analytics, additional integrations.

## 8. Acceptance criteria

- Adding a third-party provider requires only adapter + config (no domain changes); per-institution/requirement selection/fallback works; failures retry/are dead-lettered and reconciled.
- Automated jobs are idempotent, per-branch, observable, with retries/DLQ/alerts and reconciliation that repairs drift without duplicates/loss.
- Offline read/queued write works; sync flushes idempotently; conflicts resolve per policy; pending states clear when online; offline payment is not falsely marked settled.
- Local/external modes are configurable and data syncs per the source-of-truth matrix, with migration/parallel-run support; compliance (PCI/privacy/audit) holds.

## 9. Risks and open questions

- Which third-party domains/providers and regions/currencies are required (payments, notifications, accounting/ERP, payroll/HR, identity)? Confirm contracts/sandbox access.
- Offline scope: web/PWA vs mobile; supported offline actions and offline payment semantics; device/browser matrix.
- Source-of-truth preferences per institution/domain; migration volume/existing systems; parallel-run requirements.
- Regulatory/tax/PCI/retention requirements; reconciliation tolerances; automation/approval policy thresholds.

## 10. Confirmed decisions (2026-12-25)

- Providers first: payment gateway/PSP, notifications, accounting/ERP, identity/HR.
- Offline: web/PWA only (service worker + IndexedDB; no native mobile in this phase).
- Offline payments: queued/offline reference reconciled later with the PSP/office; never mark paid until confirmed.
- Source of truth: hybrid — local edu operational data; external identity/accounts and finance documents/vouchers/payment posting via enricher-ai-extension/PSP/ERP/HR as configured; optional ERP/HR/payroll adapters.
