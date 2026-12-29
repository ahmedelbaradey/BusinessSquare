using BusinessSquare.Modules.Inventory.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

/// <summary>Rule R30 of the kit: what counts towards occupancy.</summary>
public class LettableAreaTests
{
    [Theory]
    [InlineData(UnitType.ServicedOffice, AvailabilityStatus.Open, false, true)]
    [InlineData(UnitType.PrivateOffice, AvailabilityStatus.Open, false, true)]
    [InlineData(UnitType.PrivateOffice, AvailabilityStatus.Blocked, false, true)]
    [InlineData(UnitType.PrivateOffice, AvailabilityStatus.OffMarket, false, false)]
    [InlineData(UnitType.PrivateOffice, AvailabilityStatus.Open, true, false)]
    [InlineData(UnitType.MeetingRoom, AvailabilityStatus.Open, false, false)]
    [InlineData(UnitType.DayOffice, AvailabilityStatus.Open, false, false)]
    public void Only_what_we_let_ourselves_for_longer_counts(UnitType type, AvailabilityStatus availability, bool isFill, bool counts) =>
        Assert.Equal(counts, LettableArea.Includes(type, availability, isFill));
}
