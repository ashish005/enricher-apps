# OrgTaskSchedule — Distributed Scheduler Kernel (Implementation Plan)

## Goals
Rebuild the distributed scheduler kernel as a normalized, tenant-scoped domain with DST-correct local→UTC time engine, atomic cross-region claiming, and full scenario coverage. Replaces legacy flat-flag scheduler in `Shared.Core/Domains/OrgTaskSchedule.cs.wip`.

## Key decisions (resolved)

| # | Decision | Recommendation |
|---|----------|----------------|
| 1 | `OrgTask` entity location | **New shared `OrgTask`** in `Shared.Core/Domains/Scheduler/`, independent of edu's legacy `IMS.CoreEntities.OrgTask`. Plan says "no legacy entity deps." |
| 2 | `WorkerIdentity` visibility | Make **`public sealed`** so scheduler workers in `Shared.Worker/Scheduler/` can read `OwnerId` without changing `ResilientWorker` ctor. |
| 3 | Entity registration in AppDbContexts | Add `DbSet<T>` properties for scheduler entities to all 4 AppDbContexts (rms/hms/tms/edu) AND call `ApplySchedulerModel` for indexes/config. Matches tms pattern. |
| 4 | Branch/timezone resolution | **Option (b)**: each `OrgTaskSchedule` stores its own `TimeZoneId`; engine/services read from the entity, not tenant context. Workers only use `SetSystemContext()` for org/branch row-level security bypass. |
| 5 | Project references | `Shared.Worker.csproj`: add `Shared.Core` + `Shared.BAL` project refs. `Shared.Infra.csproj`: add `Microsoft.Extensions.Http` package (needed for Http action handler `IHttpClientFactory`). |
| 6 | hms migrations | Create `hms.Migrations` project with initial migration matching rms/tms/edu pattern (Phase 5 says "EF migrations per app"). |

## Deliverables by phase

### Phase 1 — Shared.Core: entities + enums + contracts
New files under `src/shared/Shared.Core/Domains/Scheduler/`:
- `OrgTask.cs` — `OrgBranchEntityAudit`: Name, Description, Category, IsVerificationRequired, IsManual, IsPrimary, AssigneeRef/ReportedToRef/VerifiedByRef/ProcessRef/PriorityRef (strings), Metadata JSON, navs: Schedules
- `OrgTaskSchedule.cs` — `OrgBranchEntityAudit`: ScheduleRef, OrgTaskId?, ScheduleStatus, RecurrenceType, Interval, RecurrenceRule JSON, AnchorLocalDate, AnchorLocalTime, TimeZoneId, IsAllDay, CountryId, StartLocalDate, EndLocalDate, HasNoExpiration, computed StartAtUtc/EndAtUtc/NextDueAtUtc/LastRunAtUtc/RunCount, legacy single action fields, execution policy block (DelayMinutes, TimeoutSeconds, TimeoutBehavior, RepeatIntervalMinutes, RepeatCount?, RepeatWindowMinutes?, StopAtEndRepetition, MaxConcurrentRuns, MisfirePolicy, CoalesceMissedRuns, RunWindowStartLocal?, RunWindowEndLocal?, MinIntervalBetweenRunsMinutes, JitterSeconds, NonExistentLocalTimePolicy, AmbiguousLocalTimePolicy, FiscalYearStartMonth/Day nullable), navs: Logs/Dependencies/Reminders/Pipeline/Policies/OrgTask
- `OrgTaskLog.cs` — OccurrenceKey (unique, idempotency), LogKind, OrgTaskScheduleReminderId?, OrgTaskScheduleActionId?, RelatedLogId?, DueAtUtc, FireAtUtc?, ClaimedBy/ClaimedAtUtc/LeaseExpiresAtUtc, OccurrenceStatus, Attempts, NextRetryAtUtc, LastError, ResultPayload, PipelineState JSON, CompletedAtUtc, RepeatIndex?/RepeatOfLogId?
- `OrgTaskScheduleExecution.cs` — StepIndex?/StepName?, ActionType?/ActionKey? snapshots, WorkerId, timings, DurationMs, Output, Error, TimedOut
- `OrgTaskScheduleAction.cs` — Sequence, Trigger, ActionType, ActionKey, Payload, Target, StepName, IsCritical, OnFailure, DelaySeconds?, TimeoutSeconds?, IsEnabled
- `OrgTaskScheduleDependency.cs` — DependsOnScheduleId?/DependsOnLogId?, DependencyType, Condition, SortOrder
- `OrgTaskScheduleReminder.cs` — TriggerType, OffsetMinutes, Channel, TitleTemplate, MessageTemplate, RecipientRefs JSON, IsEnabled
- `OrgTaskSchedulePolicy.cs` — PolicyType, ConfigJson, IsEnabled (XML doc config shapes)
- `OrgHoliday.cs` — `OrgCountryEntityAudit`: HolidayDate, Name, IsRecurring
- `WorkCalendarProfile.cs` — `OrgCountryEntityAudit`: WeekendDaysMask, WorkingDateOverrides JSON

Update `Shared.Core/Enums/ScheduleEnum.cs`:
- Add: ActionTriggerType, SchedulePolicyType, ActionFailureBehavior, ScheduleLogKind (+FollowUp), MisfirePolicyType, TimeoutBehaviorType
- Add `FetchDocument=13`, `ExtractData=14` to ScheduledActionType
- Add `NonExistentLocalTimePolicy`, `AmbiguousLocalTimePolicy` enums
- Remove: RetryPolicyType, YearModeEnum; drop TargetLink, NoRun*, RowVersion

New `Shared.Core/Domains/Scheduler/ISchedulerContracts.cs` — service contracts.

### Phase 2 — Shared.Bal/Scheduler: engine + services + handlers + DI
New files under `src/shared/Shared.BAL/Scheduler/`:
- `ScheduleTimeEngine.cs` — pure index-based resume O(1), per-type start-index for Minutely/Hourly/Daily/Weekly/Monthly/Yearly/Fiscal/BusinessDay; ToUtc ported from BAS TimeZoneSafe (IsInvalidTime→shift, IsAmbiguousTime→first offset, overridable); holiday policies then re-validate window bounds
- `HolidayCalendarService.cs` — org+country calendar (weekend mask, holidays recurring expansion, working overrides), scoped cache
- `ScheduleService.cs` — CRUD + PreviewAsync, validates tz/rule/execution fields, maintains UTC bounds + NextDueAtUtc
- `ScheduleMaterializer.cs` — expand occurrences + Before/After reminders to 72h horizon; DelayMinutes→FireAtUtc; MisfirePolicy/CoalesceMissedRuns; RunWindow deferral; repeat-child materialization; unique OccurrenceKey idempotency; NextDueAtUtc cursor
- `ScheduleDispatcher.cs` — SKIP LOCKED claim (parameterized ADO, schema from EF metadata, IsDeleted=false), MaxConcurrentRuns/MinInterval/Jitter gates, dependency gate, approval-gate check, pipeline execution (ordered steps, per-step DelaySeconds/TimeoutSeconds, exec rows, critical/continue semantics, PipelineState), legacy single-action fallback, follow-up materialization, outcome policies, retry backoff+jitter, dead-letter, retention sweep
- `BuiltInActionHandlers.cs` — Http/Webhook POST (rate-limit policy), Notification→IScheduleNotificationSink, Ocr→IOcrService
- `SchedulerServiceCollectionExtensions.AddSchedulerKernel<TContext>`

### Phase 3 — Shared.Infra model registration; Shared.Worker workers + context init + retention
- `SchedulerModelRegistration.ApplySchedulerModel(schema)` — all 10 entities + indexes (unique OccurrenceKey, (Status,DueAtUtc), (OrgTaskScheduleId,Trigger,Sequence), (RepeatOfLogId), policy unique per type)
- `Shared.Worker/Scheduler/SchedulerWorkers.cs` — MaterializerWorker (60s) + DispatcherWorker (20s) + RetentionWorker (daily, policy-driven); ResilientWorker base; SchedulerWorkerContext.Ensure() → SetSystemContext() per cycle; WorkerIdentity.OwnerId as claim owner
- Update `Shared.Worker.csproj`: add Shared.Core + Shared.BAL refs
- Update `Shared.Infra.csproj`: add Microsoft.Extensions.Http

### Phase 4 — App wiring: 4 AppDbContexts, 4 Worker Program.cs, tms sink
- All 4 AppDbContexts: add scheduler DbSet<T> properties + `builder.ApplySchedulerModel(schema)` call in OnModelCreating
- All 4 Worker Program.cs: `AddSchedulerKernel<AppDbContext>()` + hosted services for MaterializerWorker/DispatcherWorker/RetentionWorker
- WorkerIdentity: internal → public sealed
- Re-add tms `IScheduleNotificationSink` → `INotificationService` bridge

### Phase 5 — Build all apps green; EF migrations per app
- Build: all 4 workers + 4 APIs, 0 errors
- EF migrations: rms, hms (new project), tms, edu

### Phase 6 — Verification → API endpoints → tms custom ActionKey handlers → Angular later
- API endpoints for schedule CRUD/preview
- tms custom ActionKey handlers (rental expiry, inspection)
- Angular later

## Verification checklist
- Build: all 4 workers + 4 APIs, 0 errors
- Engine: daily across spring-forward (02:30 gap→shift), fall-back (01:30 ambiguous→first offset), monthly Jan31→Feb28 clamp, weekly bydays, BusinessDay skipping holiday, FY anchor, months filter
- Execution policies: delay→FireAtUtc, repeat chain (count & window bounds, StopAtEndRepetition), timeout→TimedOut, MaxConcurrentRuns deferral, misfire Skip/RunOnce/RunAll, run-window deferral, jitter range
- Materializer idempotency: run twice → zero duplicate OccurrenceKey
- Dispatcher: claim contention, lease expiry recovery, retry→dead-letter, pipeline critical vs continue, step timeout, follow-up rows, approval gate, digest batching, retention purge
- Timezone matrix: Asia/Kolkata (no DST), America/New_York (both transitions), Australia/Lord_Howe (30-min DST), UTC

## Risks
- `Both` ambiguous policy can double-fire — documented, default `First`
- Legacy RepeatTaskStart/Duration units ambiguous (minutes assumed; confirm at implementation)
- BusinessDay Interval>1 ordinal scan bounded at 6000 days (~16y)
- Minutely schedules materialize 72h (~4300 rows) — heavy but correct; per-type horizon later
- ScheduleDependencyType.Task/Workflow not evaluable → occurrences wait
- Approval gate needs API surface before usable — ship field+status now, endpoint phase 6

## Execution note
This is a plan-only artifact. No source files or migrations have been modified. To implement, switch to an implementation-capable agent and execute phases 1–6 in order.