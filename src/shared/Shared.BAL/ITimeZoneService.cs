namespace Shared.BAL;

public interface ITimeZoneService
{
    bool IsValidIanaTimeZone(string timeZoneId);
}
