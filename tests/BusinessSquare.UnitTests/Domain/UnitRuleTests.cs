using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

public class UnitRuleTests
{
    private static string CodeOf(Action action) => Assert.Throws<BusinessRuleException>(action).Code;

    [Fact]
    public void A_refused_change_leaves_the_unit_as_it_was()
    {
        var unit = Samples.Unit();
        Assert.Equal("unit.must_be_open_first", CodeOf(() => unit.ChangeCommercialStatus(CommercialStatus.Reserved)));
        Assert.Equal("unit.not_marketable", CodeOf(unit.Publish));
        Assert.Equal("unit.block_end_passed", CodeOf(() => unit.Block("Works", Samples.Day.AddDays(-1), Samples.Day)));
        Assert.Equal((CommercialStatus.Vacant, PublicationStatus.Hidden, AvailabilityStatus.OffMarket), (unit.CommercialStatus, unit.PublicationStatus, unit.AvailabilityStatus));
    }

    [Fact]
    public void Only_a_published_unit_can_be_unpublished() => Assert.Equal("unit.not_published", CodeOf(Samples.Unit().Unpublish));

    [Fact]
    public void A_unit_holds_30_files_and_no_more()
    {
        var unit = Samples.Unit();
        for (var i = 0; i < Unit.MaxMedia; i++) unit.AddMedia(UnitMediaKind.Image, $"k{i}", "a.png", "image/png", 1);
        Assert.Equal("unit.too_many_files", CodeOf(() => unit.AddMedia(UnitMediaKind.Image, "k", "a.png", "image/png", 1)));
        Assert.Equal(30, unit.Media.Count);
    }

    [Fact]
    public void A_unit_stays_in_its_property()
    {
        var unit = Samples.Unit();
        var floor = unit.FloorId;
        Assert.Equal("unit.cannot_change_property",
            CodeOf(() => unit.Update(new UnitLocation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()), Samples.UnitDetails)));
        Assert.Equal(floor, unit.FloorId);
    }
}
