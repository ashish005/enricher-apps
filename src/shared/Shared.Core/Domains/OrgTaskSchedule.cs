namespace Shared.Core.Domains;

public class OrgTaskSchedule : OrgBranchEntityAudit
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int OrgTaskId { get; set; }
    public int? AfterSucessOnTaskId { get; set; }
    public int FrequencyTypeId { get; set; }
    public YearModeEnum YearMode { get; set; } // Calendar or Financial
    public int FyStartDay { get; set; } // e.g., 4 (April), 7 (July)
    public int FyStartMonth { get; set; } // e.g., 4 (April), 7 (July)
    public DateOnly StartDate { get; set; }
    [DataType(DataType.Time)]
    public TimeSpan StartTime { get; set; }
    public string StartTimeZone { get; set; }

    public DateOnly? EndDate { get; set; }
    [DataType(DataType.Time)]
    public TimeSpan EndTime { get; set; }
    public string EndTimeZone { get; set; }
    public bool HasNoExpiration { get; set; }

    public DateTimeOffset StartTimeZoneDate { get; set; }
    public DateTimeOffset? EndTimeZoneDate { get; set; }
    public DateTimeOffset? NextDueDate { get; set; }

    public bool IsAllDay { get; set; }
    //Daily: begins
    public int? DayInterval { get; set; }
    public int? HourInterval { get; set; }
    public int? MinuteInterval { get; set; }
    //Daily: ends

    //Weekly: begins
    public bool IsAllWeekDay { get; set; }
    public int WeekInterval { get; set; }
    public string? WeekDayNo { get; set; }//‘4,5,6’
    //Weekly: ends

    //Monthly: begins
    public bool IsAllWeek { get; set; } //— monthly
    public bool IsAllMonth { get; set; } //— monthly
    public int? MonthInterval { get; set; } //— monthly
    public string? DayNo { get; set; } //— monthly
    public string? WeekNo { get; set; } //— monthly
    public string? MonthNo { get; set; } //— monthly
    public string? MonthlyWeekDayNo { get; set; } //— monthly
    //Monthly: ends
    public string? Target { get; set; }
    public string? TargetLink { get; set; }
    public bool IsTaskDelay { get; set; }
    public int? TaskDelayDuration { get; set; }
    public bool IsRepeatTask { get; set; }
    public int? RepeatTaskStart { get; set; }
    public int? RepeatTaskDuration { get; set; }
    public bool IsStopTaskAtEndRepetition { get; set; }
    public bool IsStopTaskIfLongerThan { get; set; }
    public int? TaskMaxDuration { get; set; }

    [InverseProperty("OrgTaskSchedules")]
    public virtual OrgTask OrgTask { get; set; }
    public virtual OrgTask AfterSucessOnTask { get; set; }
    public FrequencyType FrequencyType { get; set; }
    public virtual ICollection<OrgTaskLog> OrgTaskLogs { get; set; }
    // public OrgTaskLogSummaryResponse LastSuccessRun() => OrgTaskLogs?.Where(r => r.IsSuccess.Equals(true) && DateTime.Compare(DateTime.UtcNow, r.DueDate) > 0)?.OrderByDescending(r => r.DueDate).FirstOrDefault()?.ScheduledLogSummary();
    // public OrgTaskLogSummaryResponse LastDueRun() =>  OrgTaskLogs?.Where(r => DateTime.Compare(DateTime.UtcNow, r.DueDate) > 0)?.OrderByDescending(r => r.DueDate).FirstOrDefault()?.ScheduledLogSummary();
    // public OrgTaskLogSummaryResponse NextDueRun() => OrgTaskLogs?.Where(r => NextDueDate.HasValue && DateTime.Compare(r.DueDate, NextDueDate.Value) >= 0)?.OrderBy(r => r.DueDate).FirstOrDefault()?.ScheduledLogSummary();
    // public OrgTaskLogSummaryResponse TodayRun() => OrgTaskLogs?.FirstOrDefault(r => r.TodayRun.Equals(true))?.ScheduledLogSummary();

    //public bool hasLogAlreadyGenerated(DateTime? nextDueDate) => nextDueDate.HasValue && OrgTaskLogs.Any(r => r.hasLogAlreadyGenerated(nextDueDate));
    //public bool IsExpired { get { return (!HasNoExpiration && EndTimeZoneDate.HasValue && DateTime.UtcNow.Subtract(EndTimeZoneDate.Value).Minutes > 0); } }
}

public class OrgTaskLog : OrgBranchEntityAudit
{
    public int Id { get; set; }
    public DateTimeOffset StartDate { get; set; }//utc
    public DateTimeOffset? EndDate { get; set; }//utc
    public DateTimeOffset DueDate { get; set; }//utc
    public bool IsAutoRun { get; set; }
    public bool IsSuccess { get; set; }  // This is used to filter remaining active logs 
    public string? Remark { get; set; }
    public string? VerificationRemark { get; set; }
    public int OrgTaskScheduleId { get; set; }
    public TaskStatusType TaskStatusType { get; set; }
    public virtual OrgTaskSchedule OrgTaskSchedule { get; set; }
}

public enum YearModeEnum
{
    Custom = 0,         // User-defined year boundaries
    CalendarYear = 1,   // Jan -> Dec
    FinancialYear = 2   // Based on FinancialYearStartMonth
}