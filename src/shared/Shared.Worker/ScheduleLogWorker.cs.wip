
public sealed class ScheduleLogWorker(IServiceScopeFactory scopeFactory, ILogger<ScheduleLogWorker> logger) : ResilientWorker(scopeFactory, logger)
{
    protected override TimeSpan PollInterval => TimeSpan.FromSeconds(100);
    private const int BatchSize = 50;
    protected override async Task ExecuteCycleAsync(IServiceProvider services, CancellationToken ct)
    {
        var _context = services.GetRequiredService<IApplicationDbContext>();

        DateTime now = DateTime.UtcNow;

        var runnable = await LoadRunnableTasks(_context, now, ct);

        foreach (var taskReq in runnable)
        {
            await MarkRunning(_context, taskReq.Id, true, ct);
            try
            {
                await ExecutePipeline(_context, taskReq, now, ct);
            }
            finally
            {
                await MarkRunning(_context, taskReq.Id, false, ct);
            }
        }
    }

    private async Task<List<OrgTask_JobReq>> LoadRunnableTasks(IApplicationDbContext db, DateTime now, CancellationToken ct)
    {
        var runnable = await db.Set<OrgTaskLog>().IgnoreQueryFilters().AsNoTracking()
            .Where(t =>
                t.IsAutoRun &&

                // Task must not be scheduled for a future time
                t.DueDate <= now &&

                // Due "right now" at minute-level
                t.DueDate.Year == now.Year &&
                t.DueDate.Month == now.Month &&
                t.DueDate.Day == now.Day &&
                t.DueDate.Hour == now.Hour &&
                t.DueDate.Minute == now.Minute &&

                // Exclude tasks inside StartDate → EndDate no-run window
                !(
                    t.StartDate <= now && t.EndDate != null && now <= t.EndDate
                )
            )
            .Select(e => new OrgTask_JobReq
            {
                TaskLogId = e.Id,
                DueDate = e.DueDate,

                // TaskStatusTypeId = e.TaskStatusTypeId,
                // TaskStatusTypeName = e.TaskStatusType.Name,
                // Trigger exactly at same minute
                TriggerNow = e.DueDate <= now &&
                    e.DueDate.Year == now.Year &&
                    e.DueDate.Month == now.Month &&
                    e.DueDate.Day == now.Day &&
                    e.DueDate.Hour == now.Hour &&
                    e.DueDate.Minute == now.Minute,

                // Task is expired if due date passed AND inside no-run window
                IsExpired =
                    e.DueDate < now &&
                    e.StartDate <= now &&
                    (e.EndDate == null || now <= e.EndDate),

                IsSuccess = e.IsSuccess,
                IsAutoRun = e.IsAutoRun,
                OrgUnitId = e.OrgUnitId,
                // Target = e.Target,
                // TargetLink = e.TargetLink,

                OrgTaskSchedulerId = e.OrgTaskScheduleId,
                FrequencyTypeId = e.OrgTaskSchedule.FrequencyTypeId,
                FrequencyMasterType = e.OrgTaskSchedule.FrequencyType.MasterType,

                Id = e.OrgTaskSchedule.OrgTaskId,
                OrgProcessId = e.OrgTaskSchedule.OrgTask.OrgProcessId,
                Name = e.OrgTaskSchedule.OrgTask.Name,
                Remark = e.OrgTaskSchedule.OrgTask.Remark,

                IsRunning = e.OrgTaskSchedule.OrgTask.IsRunning ?? false,
                IsActive = Status.Active.Equals(e.OrgTaskSchedule.OrgTask.Status) && true != e.OrgTaskSchedule.OrgTask.IsDeleted,

                VerifiedById = e.OrgTaskSchedule.OrgTask.VerifiedById,
                ReportedToId = e.OrgTaskSchedule.OrgTask.ReportedToId,
                AssignedToId = e.OrgTaskSchedule.OrgTask.AssignedToId,

                Config = new OrgTaskConfig_JobReq
                {
                    IsVerificationRequired = e.OrgTaskSchedule.OrgTask.IsVerificationRequired,
                    IsStatusOnMailRequired = e.OrgTaskSchedule.OrgTask.IsStatusOnMailRequired,
                    IsStatusOnMailDaily = e.OrgTaskSchedule.OrgTask.IsStatusOnMailDaily,
                    IsStatusOnMailWeekly = e.OrgTaskSchedule.OrgTask.IsStatusOnMailWeekly,
                    IsStatusOnMailMonthly = e.OrgTaskSchedule.OrgTask.IsStatusOnMailMonthly,
                },
                Options = new SchedulerOptions_JobReq
                {
                    IsTaskDelay = e.OrgTaskSchedule.IsTaskDelay,
                    TaskDelayDuration = e.OrgTaskSchedule.TaskDelayDuration,
                    IsRepeatTask = e.OrgTaskSchedule.IsRepeatTask,
                    RepeatTaskStart = e.OrgTaskSchedule.RepeatTaskStart,
                    RepeatTaskDuration = e.OrgTaskSchedule.RepeatTaskDuration,
                    IsStopTaskAtEndRepetition = e.OrgTaskSchedule.IsStopTaskAtEndRepetition,
                    IsStopTaskIfLongerThan = e.OrgTaskSchedule.IsStopTaskIfLongerThan,
                    TaskMaxDuration = e.OrgTaskSchedule.TaskMaxDuration
                }
            })
            .ToListAsync(ct);
        return runnable;
    }

    private async Task MarkRunning(IApplicationDbContext db, long taskId, bool isRunning, CancellationToken ct) => await db.Set<OrgTask>().IgnoreQueryFilters().Where(t => t.Id == taskId).ExecuteUpdateAsync(s => s.SetProperty(a => a.IsRunning, a => isRunning), ct);

    // ---------------------------------------------------------------------
    // MAIN EXECUTION PIPELINE
    // ---------------------------------------------------------------------
    private async Task ExecutePipeline(IApplicationDbContext db, OrgTask_JobReq taskReq, DateTime now, CancellationToken ct)
    {
        SchedulerOptions_JobReq opt = taskReq.Options;

        // -----------------------------------------------------------
        // Step 1: Optional Delay
        // -----------------------------------------------------------
        if (opt.IsTaskDelay && opt.TaskDelayDuration > TaskDelayDuration)
        {
            await Task.Delay(opt.TaskDelayDuration.Value, ct);
        }

        // -----------------------------------------------------------
        // Step 2: Execute main logic
        // -----------------------------------------------------------
        await ExecuteTaskLogic(db, taskReq, ct);

        // -----------------------------------------------------------
        // Step 3: Handle repeating tasks
        // -----------------------------------------------------------
        if (opt.IsRepeatTask)
            await HandleRepetition(db, taskReq, now, ct);
    }

    // ---------------------------------------------------------------------
    // ACTUAL TASK LOGIC (Notification / Workload)
    // ---------------------------------------------------------------------
    private async Task ExecuteTaskLogic(IApplicationDbContext db, OrgTask_JobReq taskReq, CancellationToken ct)
    {
        var cfg = taskReq.Config;

        if (cfg.IsVerificationRequired)
            _logger.LogInformation($"Verification needed for TaskId: {taskReq.Id}");

        if (!cfg.IsStatusOnMailRequired) return;

        if (cfg.IsStatusOnMailDaily)
            await CreateNextLog(db, taskReq, taskReq.DueDate.AddDays(1).UtcDateTime, ct);

        else if (cfg.IsStatusOnMailWeekly)
            await CreateNextLog(db, taskReq, taskReq.DueDate.AddDays(7).UtcDateTime, ct);

        else if (cfg.IsStatusOnMailMonthly)
            await CreateNextLog(db, taskReq, taskReq.DueDate.AddMonths(1).UtcDateTime, ct);
    }

    // ---------------------------------------------------------------------
    // REPEAT LOGIC
    // Repeating tasks produce NEW TaskLogs
    // ---------------------------------------------------------------------
    private async Task HandleRepetition(IApplicationDbContext db, OrgTask_JobReq taskReq, DateTime now, CancellationToken ct)
    {
        var opt = taskReq.Options;

        // 1. initial delay before first repeat
        if (opt.RepeatTaskStart > 0)
            taskReq.DueDate = now.AddSeconds(opt.RepeatTaskStart.Value);

        // 2. execute repeat cycles exactly like cron: next occurrence = last + duration
        var next = taskReq.DueDate.AddSeconds(opt.RepeatTaskDuration ?? 0).UtcDateTime;

        if (opt.IsStopTaskIfLongerThan && opt.TaskMaxDuration > 0)
        {
            var allowed = taskReq.DueDate.AddSeconds(opt.TaskMaxDuration.Value).UtcDateTime;
            if (next > allowed) return;
        }

        await CreateNextLog(db, taskReq, next, ct);
    }

    private async Task CreateNextLog(IApplicationDbContext db, OrgTask_JobReq taskReq, DateTime nextDue, CancellationToken ct)
    {
        var log = new ScheduleLogReq
        {
            OrgTaskScheduleId = taskReq.OrgTaskSchedulerId,
            StartDate = DateTime.UtcNow,
            EndDate = nextDue,
            DueDate = nextDue,
            IsAutoRun = taskReq.IsAutoRun,
            VerifiedById = taskReq.VerifiedById,
            Remark = taskReq.Remark,
            OrgUnitId = taskReq.OrgUnitId
        };

        await CreateTaskLog(db, log, ct);
    }

    private static async Task CreateTaskLog(IApplicationDbContext db, ScheduleLogReq s, CancellationToken ct)
    {
        var defaultStatus = await db.Set<TaskStatusType>().AsNoTracking().IgnoreQueryFilters().FirstOrDefaultAsync(r => r.OrgUnitId == s.OrgUnitId && true == r.IsDefault && true != r.IsDeleted, ct);
        var log = new OrgTaskLog
        {
            OrgTaskScheduleId = s.OrgTaskScheduleId,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            DueDate = s.DueDate,
            IsAutoRun = s.IsAutoRun,
            VerifiedByEmployeeId = s.VerifiedById,
            Remark = s.Remark,
            OrgUnitId = s.OrgUnitId,

            TaskStatusTypeId = defaultStatus?.Id,
            IsSuccess = false,
            Status = Status.Active,
            IsDeleted = false
        };

        db.Set<OrgTaskLog>().Add(log);
        await db.SaveSeedChangesAsync(ct);
    }
}