namespace Shared.Core.Enums;

public enum FrequencyMasterType
{
    Once = 1,
    Minutely = 2,
    Hourly = 3,
    Daily = 4,
    Weekly = 5,
    Monthly = 6,
    Yearly = 7
}

public enum ScheduleStatus
{
    Draft = 0,
    Active = 1,
    Paused = 2,
    Expired = 3,
    Disabled = 4
}

public enum OccurrenceStatus
{
    Pending = 0,
    Claimed = 1,
    Running = 2,
    Completed = 3,
    Failed = 4,
    RetryPending = 5,
    Cancelled = 6,
    Skipped = 7,
    DeadLetter = 8
}

public enum ExecutionStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    RetryPending = 4,
    DeadLetter = 5,
    Cancelled = 6
}

public enum RecurrenceType
{
    Once = 0,
    Daily = 1,
    Weekly = 2,
    Monthly = 3,
    Yearly = 4,
    Fiscal = 5,
    Cron = 6,
    BusinessDay = 7,
    /// <summary>Every <c>Interval</c> minutes from the start.</summary>
    Minutely = 8,
    /// <summary>Every <c>Interval</c> hours from the start.</summary>
    Hourly = 9
}

public enum ScheduleDependencyType
{
    PreviousOccurrence = 0,
    Schedule = 1,
    Task = 2,
    Workflow = 3
}

public enum DependencyCondition
{
    Success = 0,
    Completion = 1,
    Failure = 2
}

public enum ScheduledActionType
{
    None = 0,
    ExecuteTask = 1,
    RunWorkflow = 2,
    SendNotification = 3,
    SendEmail = 4,
    SendSms = 5,
    SendPush = 6,
    InApp = 8,
    Webhook = 9,
    RunOcr = 11,
    Http = 12
}

public enum ReminderTriggerType
{
    BeforeOccurrence = 0,
    AfterOccurrence = 1,
    OnFailure = 2,
    OnRetry = 3,
    BeforeExpiration = 4
}

public enum ReminderStatus
{
    Pending = 0,
    Claimed = 1,
    Sent = 2,
    Failed = 3,
    Cancelled = 4,
    RetryPending = 5
}

public enum DependencyState
{
    Satisfied,
    Waiting,
    Failed
}

public enum RetryDecisionType
{
    DoNotRetry = 1,
    Retry = 2,
    DeadLetter = 3,
    Skip = 4,
    WaitDependency = 5
}

public enum RetryBackoffType
{
    Fixed = 1,
    Linear = 2,
    Exponential = 3
}

public enum RetryJitterType
{
    None = 0,
    Full = 1,
    Equal = 2,
    Decorrelated = 3
}

public enum HolidayPolicy
{
    RunNormally = 1,
    Skip = 2,
    MoveToNextWorkingDay = 3,
    MoveToPreviousWorkingDay = 4,
    MoveToNextWorkingDayPreserveTime = 5,
    RunPreviousWorkingDay = 6
}

public enum RetryPolicyType
{
    None = 0,
    Fixed = 1,
    Linear = 2,
    Exponential = 3,
    DecorrelatedJitter = 4,
    Http = 5,
    Immediate = 6,
    Jitter = 7,
    Timeout = 8
}

public enum OutboxStatus
{
    None = 0,
    Published = 3,
    Failed = 4,
    DeadLetter = 5
}

public enum InboxStatus
{
    None = 0,
    Received = 1,
    Processing = 2,
    Processed = 3,
    Failed = 4,
    DeadLetter = 5
}
