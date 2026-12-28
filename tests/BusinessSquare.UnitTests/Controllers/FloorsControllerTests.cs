using BusinessSquare.Modules.Properties.Api.Controllers;
using BusinessSquare.Modules.Properties.Api.Requests;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.DeleteFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class FloorsControllerTests : ControllerTests<FloorsController>
{
    [Fact]
    public Task AddFloor() => Sends(
        new AddFloorCommand(Id, ChildId, 3, 420), Permissions.Properties.Edit, x => x.AddFloor(Id, ChildId, new AddFloorRequest(3, 420)));

    [Fact]
    public Task UpdateFloor() => Sends(
        new UpdateFloorCommand(Id, ChildId, 420, Version), Permissions.Properties.Edit, x => x.UpdateFloor(Id, ChildId, new UpdateFloorRequest(420, Version)));

    [Fact]
    public Task DeleteFloor() => Sends(new DeleteFloorCommand(Id, ChildId), Permissions.Properties.Edit, x => x.DeleteFloor(Id, ChildId));
}
