using BusinessSquare.BuildingBlocks.Application;
using Xunit;

namespace BusinessSquare.UnitTests.EdgeCases;

public class EgyptCalendarTests
{
    [Theory]
    [InlineData("2027-01-15", "2027-01-14T22:00:00Z")] // winter, two hours ahead of UTC
    [InlineData("2027-07-15", "2027-07-14T21:00:00Z")] // summer, three hours
    [InlineData("2027-04-30", "2027-04-29T22:00:00Z")] // the clocks go forward at midnight, so the day begins at one o'clock
    [InlineData("2027-05-01", "2027-04-30T21:00:00Z")]
    [InlineData("2027-10-29", "2027-10-28T22:00:00Z")] // the clocks went back an hour before this day began
    public void A_day_begins_at_midnight_in_Egypt(string day, string start) => Assert.Equal(DateTimeOffset.Parse(start), DateOnly.Parse(day).StartInEgypt());
}
