using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.DeleteBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.DeleteFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class StructureHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly IBuildingWriter _buildings = Substitute.For<IBuildingWriter>();
    private readonly IFloorWriter _floors = Substitute.For<IFloorWriter>();

    [Fact]
    public async Task AddBuildingCommandHandler_answers_with_the_new_id()
    {
        var command = new AddBuildingCommand(Id, "A", "مبنى", "Building");
        _buildings.AddAsync(command, Ct).Returns(OtherId);
        Answer.IsCreated(OtherId, await new AddBuildingCommandHandler(_buildings).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdateBuildingCommandHandler_saves_the_changes()
    {
        var command = new UpdateBuildingCommand(Id, OtherId, "مبنى", "Building", 1);
        Answer.IsDone(await new UpdateBuildingCommandHandler(_buildings).Handle(command, Ct));
        await _buildings.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task DeleteBuildingCommandHandler_deletes_it_from_its_property()
    {
        Answer.IsDone(await new DeleteBuildingCommandHandler(_buildings).Handle(new DeleteBuildingCommand(Id, OtherId), Ct));
        await _buildings.Received(1).DeleteAsync(Id, OtherId, Ct);
    }

    [Fact]
    public async Task AddFloorCommandHandler_answers_with_the_new_id()
    {
        var command = new AddFloorCommand(Id, Guid.NewGuid(), 3, null);
        _floors.AddAsync(command, Ct).Returns(OtherId);
        Answer.IsCreated(OtherId, await new AddFloorCommandHandler(_floors).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdateFloorCommandHandler_saves_the_changes()
    {
        var command = new UpdateFloorCommand(Id, OtherId, 420, 1);
        Answer.IsDone(await new UpdateFloorCommandHandler(_floors).Handle(command, Ct));
        await _floors.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task DeleteFloorCommandHandler_deletes_it_from_its_property()
    {
        Answer.IsDone(await new DeleteFloorCommandHandler(_floors).Handle(new DeleteFloorCommand(Id, OtherId), Ct));
        await _floors.Received(1).DeleteAsync(Id, OtherId, Ct);
    }
}
