namespace BusinessSquare.BuildingBlocks.Application;

public static class EgyptCalendar
{
    private static readonly TimeZoneInfo Egypt = TimeZoneInfo.FindSystemTimeZoneById("Africa/Cairo");

    /// <summary>Servers run on UTC, where the day changes two or three hours later than for the people using the system.</summary>
    public static DateOnly TodayInEgypt(this TimeProvider clock) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Egypt).DateTime);

    /// <summary>When a day begins in Egypt. On the day the clocks go forward that is one o'clock, because midnight is skipped.</summary>
    public static DateTimeOffset StartInEgypt(this DateOnly day)
    {
        var midnight = day.ToDateTime(TimeOnly.MinValue);
        return TimeZoneInfo.ConvertTimeToUtc(Egypt.IsInvalidTime(midnight) ? midnight.AddHours(1) : midnight, Egypt);
    }
}
