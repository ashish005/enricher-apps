# Plan: Multi-Microservice Architecture — 5 Softwares (edu, rms, hms, tms, enricher)

## Goal
Restructure the single `enricher-ai-extension` solution into 5 microservices (edu, rms, hms, tms, enricher), each with its own Api + Worker + Migrations, sharing common cross-cutting code. Domain entities/repositories stay per-service.

## Decisions (resolved)
- Stack: .NET (match current). DB: separate Postgres DB per service (+ MsSql via adaptor). Auth: one shared JWT identity provider (single Authority/Audience). Messaging: runtime-switchable broker (default SNS/SQS) via `IMessageBroker`. API access: direct per-service endpoints. Deploy: separate container per service. Tests: deferred.

## Structure
```
Shared/          Shared.Core, Shared.Infra, Shared.App, Shared.BAL
Services/
  edu/    edu.Core  edu.BAL  edu.Infra  edu.Api  edu.Worker  edu.Migrations
  rms/    ... (same)
  hms/    ... (same)
  tms/    ... (same)
  enricher/  Enricher.* (migrated)
```

- External provider HTTP calls (email, WhatsApp, Slack, and other channels) are managed at core via Shared.Infra/Http provider adapters; channel providers are shared, not per-service.
- Multi-channel notifications (Email, InApp, Push, SMS, Slack, WhatsApp, Webhook) via Shared.Infra providers + settings/retry.
- Webhook management (registration, delivery, retry, signature verification) in Shared.Infra/Notifications.
- Scheduler at core: Shared.Infra/Worker scheduling primitives (ResilientWorker, cron/interval triggers) used by each service's Worker to run operations.
- Outbox + inbox patterns: Shared.Infra messaging with OutboxMessageWriter + IInboxProcessor + MessageConsumerWrapper; idempotency keys on messages; distributed lock (Shared.Infra locking) to prevent duplicate processing across instances.

- Document management & OCR: Shared.Infra provides document permissions, generation (HTML/PDF), extraction via pluggable OCR providers (Textract, Azure, Google, OpenAI, Claude), and document management (S3 storage, capture) reusable across all services.
- Core: IAppDbContext, IBaseRepository<T,TKey>, BaseRepository, PagedGridResult<T>, CommonSearchParams, SearchQuery<T>, OrgMemberSeedDefinition, TenantContext, TenantAccessDeniedException, messaging contracts, exceptions, audit base
- Infra: DB provider adaptors (Postgres/MsSql), AWS S3/Textract, OCR providers, AI document understanding (summarization/extraction/classification via LLM), document management (permissions, generation, extraction), notification channels/providers (email, WhatsApp, Slack, etc.) + webhook management, external provider HTTP client management, messaging (outbox/inbox, runtime-switchable broker, idempotency), distributed lock, audit interceptors (pre-save), exception middleware + standardized errors, auth audit trail, resilience (circuit breaker/retry/timeout/bulkhead/rate limiter), distributed cache (default in-memory/Redis), health checks, OpenTelemetry tracing/metrics/correlation IDs, structured logging, worker maturity (leader election, job leasing/retry/DLQ, graceful shutdown, concurrency control), field protector, observability, config DI, env loader, scheduler primitives
- App: IAuthenticationAdapter, IIdentitySessionService, RequestResponse, app setup contract, JWT identity options
- BAL: common contracts (ITenantService, INotificationService, IOcrService, IMessageTypeResolver, IFinancialYearService, IOrgMemberProvisioningService, retry/timezone/holiday)

## Per-service (NOT shared)
Domain entities/enums, BAL services/contracts/validators, DbContext (entity sets), repositories + registration, migrations/SQL, controllers, workers/consumers, seed values (shape shared, values per service).

## Dependency direction (acyclic)
Shared.Core → none; Shared.Infra → Shared.Core; Shared.App → Shared.Core; Shared.BAL → Shared.Core (contracts only). Service: *.Core → Shared.Core; *.BAL → *.Core + Shared.BAL/Core; *.Infra → *.Core + Shared.Infra/Core; *.Api/*.Worker → *.BAL/*.Infra + Shared.*.

## Data flow
Client → Service.Api (JWT via shared IdentityOptions) → TenantContext → Service.BAL → Service.Infra (DbContext + BaseRepository) → service's own DB. Cross-service via shared messaging (outbox → broker → consumer), never direct DB.

## Audit management (pre-save)
Shared.Infra provides mature pre-save auditing: `EntityAudit` + EF Core interceptors (Shared.Infra/Persistence/DbContext/Interceptors) auto-populate audit fields (created/updated by, timestamps) and record change entries before `SaveChangesAsync`. Every service's DbContext uses these interceptors; consistent across services.

## Schema management from env
DB schema/connection managed entirely from env vars: each service reads `ConnectionStrings__DefaultConnection` (and optional `Database__Schema`) from its own `.env.<env>`; migrations target resolved DB/schema. No hardcoded schema names in code.

## Migration path
1. Create Shared/ + 4 Shared projects; move common code keeping public API stable.
2. Move Enricher.* into Services/enricher/; rename refs; update solution.
3. Each service Infra keeps own DbContext/repos/migrations; refs Shared.Infra adaptors.
4. Scaffold edu/rms/hms/tms from enricher template; implement domains.
5. Update release.sh/db-*.sh to iterate services.

## Exception & error handling + auth audit trail
Shared.Infra provides global exception middleware with standardized error responses/error codes, plus auth audit trail tracking (login/logout/permission changes) persisted via audit interceptors. Consistent across all services.

## Risks
- Large refactor of project refs/namespaces → do in small steps (Shared first, then move Enricher, then scaffold).
- Per-service DbContext boilerplate → shared ScopeExtension helper in Shared.Infra.
- Runtime broker switching requires all providers implement IMessageBroker; register in DI at startup.

## Mature microservice features (runtime-configurable)
Shared.Infra provides runtime-configurable (via IOptionsMonitor/config reload) resilience + observability for every service, with a default cache service (in-memory, swappable to Redis via config):
- Circuit breaker, retry with backoff, timeout, bulkhead, rate limiter (Polly-based) on outbound HTTP/messaging.
- Distributed cache abstraction (`ICacheService`) with default in-memory implementation; Redis provider selectable via config.
- Health checks (liveness/readiness) + graceful shutdown hooks per service.
- OpenTelemetry tracing/metrics + correlation IDs propagated across services.
- Idempotency store + distributed lock for handlers.
- Saga/outbox orchestration helpers for cross-service consistency.
All policies and cache provider selectable at runtime without redeploy.
## Observability & background worker maturity
Shared.Infra provides mature observability + worker primitives:
- Observability: structured logging (Serilog), metrics (Prometheus/OpenTelemetry), distributed tracing, health checks (liveness/readiness), log aggregation hooks, alerting thresholds.
- Worker: leader election, job leasing + retry with backoff, dead-letter queue, persisted job scheduling, graceful shutdown, concurrency control, idempotent job execution, job status tracking, circuit breaker around external calls.
All configurable at runtime via IOptionsMonitor.
## AI features (shared core)
Shared.Infra provides AI document understanding: summarization, field extraction, and classification of invoices/quotes via existing OCR + LLM provider adapters (OpenAI, Claude, etc.). Reusable across all services for document processing simplification.

## Validation
1. Migrate Enricher.* into Services/enricher/; build.
2. Extract Shared.*; update refs; build.
3. Run migrations per service; smoke-test each Api+Worker.
4. Scaffold 4 new services from template; build.