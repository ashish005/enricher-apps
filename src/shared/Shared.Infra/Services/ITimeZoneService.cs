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