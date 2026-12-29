namespace Shared.Infra.Services;

public interface ITimeZoneService
{
    DateTimeOffset UtcNow { get; }
    bool IsValidIanaTimeZone(string timeZoneId);
}
public sealed class TimeZoneService : ITimeZoneService
{
    public bool IsValidIanaTimeZone(string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId)) return false;
        try
        {
            return TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out _);
        }
        catch (Exception)
        {
            return false;
        }
    }

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

/// <summary>
/// Branch-zone calendar conversions (Phase 6d/6e). All period/due logic runs on
/// branch-zone <see cref="DateOnly"/> values; instants stay <see cref="DateTimeOffset"/>.
/// </summary>
public static class BranchCalendar
{
    public static TimeZoneInfo Resolve(string? timeZoneId)
        => !string.IsNullOrWhiteSpace(timeZoneId)
           && TimeZoneInfo.TryFindSystemTimeZoneById(timeZoneId, out var tz)
            ? tz
            : TimeZoneInfo.Utc;

    /// <summary>Today in the branch zone (fallback UTC when no zone configured).</summary>
    public static DateOnly Today(string? timeZoneId) => ZonedDate(DateTimeOffset.UtcNow, timeZoneId);

    public static DateOnly ZonedDate(DateTimeOffset instant, string? timeZoneId) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(instant, Resolve(timeZoneId)).DateTime);

    /// <summary>Start-of-day instant (UTC-normalized) for a branch-zone calendar date; safe for range comparisons.</summary>
    public static DateTimeOffset StartOfDay(DateOnly date, string? timeZoneId)
    {
        var tz = Resolve(timeZoneId);
        var unspecified = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var utc = TimeZoneInfo.ConvertTimeToUtc(unspecified, tz);
        return new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc));
    }

    /// <summary>Add months preserving wall-clock time in the branch zone.</summary>
    public static DateTimeOffset AddMonths(DateTimeOffset instant, int months, string? timeZoneId)
    {
        var tz = Resolve(timeZoneId);
        var local = TimeZoneInfo.ConvertTime(instant, tz).DateTime;
        var shifted = DateTime.SpecifyKind(local.AddMonths(months), DateTimeKind.Unspecified);
        return new DateTimeOffset(shifted, tz.GetUtcOffset(shifted));
    }

    /// <summary>Anchor-day month addition for lease periods (Jan 31 → Feb 28 → Mar 31 target months).</summary>
    public static DateOnly AddMonthsAnchored(DateOnly anchor, int months)
    {
        var target = anchor.AddMonths(months);
        var day = Math.Min(anchor.Day, DateTime.DaysInMonth(target.Year, target.Month));
        return new DateOnly(target.Year, target.Month, day);
    }
}