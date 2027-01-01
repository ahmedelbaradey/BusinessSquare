using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.DeleteUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.GetUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class UnitHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly FloorLabel Label = new(3, new LocalizedName("مبنى", "Building"), new LocalizedName("برج", "Tower"));
    private readonly IUnitReader _reader = Substitute.For<IUnitReader>();
    private readonly IUnitWriter _writer = Substitute.For<IUnitWriter>();
    private readonly IPropertyDirectory _properties = Substitute.For<IPropertyDirectory>();

    public UnitHandlerTests() => _properties.GetFloorLabelsAsync(Arg.Is<IReadOnlyCollection<Guid>>(x => x.Single() == OtherId), Ct)
        .Returns(new Dictionary<Guid, FloorLabel> { [OtherId] = Label });

    [Fact]
    public async Task ListUnitsQueryHandler_adds_the_location_and_asks_once_per_floor()
    {
        var query = new ListUnitsQuery();
        var unit = new UnitListItemDto(Id, "A-1", UnitType.PrivateOffice, [], 50, 5, Id, OtherId, null, default, default, default, default, default);
        _reader.ListAsync(query, Ct).Returns(Samples.Page(unit, unit with { Code = "A-2" }));
        var page = (await new ListUnitsQueryHandler(_reader, _properties).Handle(query, Ct)).Data!;
        Assert.All(page.Items, x => Assert.Equal(Label, x.Location));
        Assert.Equal(["A-1", "A-2"], page.Items.Select(x => x.Code));
    }

    [Fact]
    public async Task GetUnitQueryHandler_adds_the_location_and_the_allowed_next_statuses()
    {
        _reader.GetAsync(Id, Ct).Returns(new UnitDto(
            Id, "A-1", UnitType.PrivateOffice, [], 50, 5, null, null, null, null, Id, Id, Id, OtherId, null, PhysicalStatus.AwaitingInspection,
            AvailabilityStatus.OffMarket, CommercialStatus.Vacant, PublicationStatus.Hidden, UnitLabel.OffMarket, null, null, null, [], default, null, 1));
        var unit = (await new GetUnitQueryHandler(_reader, _properties).Handle(new GetUnitQuery(Id), Ct)).Data!;
        Assert.Equal(Label, unit.Location);
        Assert.Equal([PhysicalStatus.Ready, PhysicalStatus.UnderMaintenance], unit.Next!.Physical);
        Assert.Equal([CommercialStatus.Reserved], unit.Next.Commercial);
    }

    [Fact]
    public async Task CreateUnitCommandHandler_answers_with_the_new_id()
    {
        var command = new CreateUnitCommand(OtherId, "A-1", Samples.UnitDetails);
        _writer.CreateAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new CreateUnitCommandHandler(_writer).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdateUnitCommandHandler_saves_the_changes()
    {
        var command = new UpdateUnitCommand(Id, OtherId, Samples.UnitDetails, 1);
        Answer.IsDone(await new UpdateUnitCommandHandler(_writer).Handle(command, Ct));
        await _writer.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task DeleteUnitCommandHandler_deletes_the_unit()
    {
        Answer.IsDone(await new DeleteUnitCommandHandler(_writer).Handle(new DeleteUnitCommand(Id), Ct));
        await _writer.Received(1).DeleteAsync(Id, Ct);
    }
}
