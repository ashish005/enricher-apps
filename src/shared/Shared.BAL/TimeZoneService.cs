namespace Shared.BAL;

/// <summary>IANA time-zone validation via the runtime time-zone database (.NET 10).</summary>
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
}
