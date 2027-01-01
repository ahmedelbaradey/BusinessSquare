using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

public class UnitRuleTests
{
    private static UnitLocation PlaceOf(Unit unit) =>
        new(FloorId: unit.FloorId, BuildingId: unit.BuildingId, PropertyId: unit.PropertyId, OperatorOrganizationId: unit.OperatorOrganizationId);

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
    public void Delivery_levels_are_kept_once_each_from_the_barest_up()
    {
        var unit = Samples.Unit();
        unit.Update(PlaceOf(unit), Samples.UnitDetails with { DeliveryLevels = [DeliveryLevel.Serviced, DeliveryLevel.CoreAndShell, DeliveryLevel.Serviced] });
        Assert.Equal([DeliveryLevel.CoreAndShell, DeliveryLevel.Serviced], unit.DeliveryLevels);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_website_shows_no_unit_without_a_delivery_level(bool wasPublished)
    {
        var unit = Samples.Unit();
        unit.AddMedia(UnitMediaKind.Image, "k", "a.png", "image/png", 1);
        unit.ChangePhysicalStatus(PhysicalStatus.Ready);
        unit.ChangeAvailability(AvailabilityStatus.Open);
        if (wasPublished) unit.Publish();
        void TakeThemAway() => unit.Update(PlaceOf(unit), Samples.UnitDetails with { AreaSqm = 70, DeliveryLevels = [] });
        if (wasPublished)
        {
            Assert.Equal("unit.delivery_level_required", CodeOf(TakeThemAway));
            Assert.Equal((50m, 1), (unit.AreaSqm, unit.DeliveryLevels.Count));
            return;
        }
        TakeThemAway();
        Assert.Equal("unit.delivery_level_required", CodeOf(unit.Publish));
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
