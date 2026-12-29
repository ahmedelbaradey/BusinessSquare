namespace BusinessSquare.BuildingBlocks.Application;

public static class EgyptCalendar
{
    private static readonly TimeZoneInfo Egypt = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

    /// <summary>Servers run on UTC, where the day changes two or three hours later than for the people using the system.</summary>
    public static DateOnly TodayInEgypt(this TimeProvider clock) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Egypt).DateTime);
}
