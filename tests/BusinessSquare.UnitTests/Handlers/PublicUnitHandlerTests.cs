using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.DownloadPublicUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.GetPublicUnit;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicCities;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class PublicUnitHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), Cairo = Guid.NewGuid(), Giza = Guid.NewGuid(), Floor = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;
    private static readonly LocalizedName Name = new("برج", "Tower");

    private readonly IPublicUnitReader _units = Substitute.For<IPublicUnitReader>();
    private readonly IPublicPropertyDirectory _properties = Substitute.For<IPublicPropertyDirectory>();

    public PublicUnitHandlerTests() => _properties.GetActiveAsync(Ct).Returns(new Dictionary<Guid, PublicProperty>
    {
        [Cairo] = new(Cairo, Name, "Cairo", "New Cairo", Name, null, null), [Giza] = new(Giza, Name, "Giza", "Sheikh Zayed", Name, null, null)
    });

    [Fact]
    public async Task ListPublicUnitsQueryHandler_searches_the_properties_of_the_city()
    {
        var query = new ListPublicUnitsQuery(City: " new cairo ");
        var item = new PublicUnitListItemDto(Id, "A-1", UnitType.PrivateOffice, [], 50, false, 5, null, null, Cairo, null, null);
        _units.ListAsync(query, Arg.Is<IReadOnlyCollection<Guid>>(x => x.Single() == Cairo), Ct).Returns(Samples.Page(item));
        Assert.Equal("New Cairo", Assert.Single((await new ListPublicUnitsQueryHandler(_units, _properties).Handle(query, Ct)).Data!.Items).Property!.City);
    }

    [Fact]
    public async Task GetPublicUnitQueryHandler_adds_the_place()
    {
        _units.GetAsync(Id, Ct).Returns(Unit(Cairo));
        _properties.FindFloorLabelAsync(Floor, Ct).Returns(new FloorLabel(3, Name, Name));
        var unit = (await new GetPublicUnitQueryHandler(_units, _properties).Handle(new GetPublicUnitQuery(Id), Ct)).Data!;
        Assert.Equal(("New Cairo", 3), (unit.Property!.City, unit.Location!.FloorNumber));
    }

    [Fact]
    public async Task GetPublicUnitQueryHandler_hides_units_of_a_closed_property()
    {
        _units.GetAsync(Id, Ct).Returns(Unit(Guid.NewGuid()));
        var refusal = await Assert.ThrowsAsync<NotFoundException>(() => new GetPublicUnitQueryHandler(_units, _properties).Handle(new GetPublicUnitQuery(Id), Ct));
        Assert.Equal(UnitErrorCodes.NoLongerAvailable, refusal.Code);
    }

    [Fact]
    public async Task ListPublicCitiesQueryHandler_leaves_out_cities_without_units()
    {
        _units.ListPropertyIdsAsync(Ct).Returns([Giza, Guid.NewGuid()]);
        Assert.Equal(["Sheikh Zayed"], (await new ListPublicCitiesQueryHandler(_units, _properties).Handle(new ListPublicCitiesQuery(), Ct)).Data!);
    }

    [Fact]
    public async Task DownloadPublicUnitMediaQueryHandler_opens_the_file()
    {
        var media = new MediaContent(Stream.Null, "image/png", "room.png");
        _units.OpenMediaAsync(Id, Floor, Ct).Returns(media);
        Assert.Same(media, (await new DownloadPublicUnitMediaQueryHandler(_units).Handle(new DownloadPublicUnitMediaQuery(Id, Floor), Ct)).Data);
    }

    private static PublicUnitDto Unit(Guid property) => new(Id, "A-1", UnitType.PrivateOffice, [], 50, 5, null, null, null, null, property, null, Floor, null, []);
}
