using BusinessSquare.Modules.Properties.Api.Controllers;
using BusinessSquare.Modules.Properties.Api.Requests;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.DeleteBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class BuildingsControllerTests : ControllerTests<BuildingsController>
{
    [Fact]
    public Task AddBuilding() => Sends(
        new AddBuildingCommand(Id, "A", "مبنى", "Building"), Permissions.Properties.Edit, x => x.AddBuilding(Id, new AddBuildingRequest("A", "مبنى", "Building")));

    [Fact]
    public Task UpdateBuilding() => Sends(
        new UpdateBuildingCommand(Id, ChildId, "مبنى", "Building", Version), Permissions.Properties.Edit,
        x => x.UpdateBuilding(Id, ChildId, new UpdateBuildingRequest("مبنى", "Building", Version)));

    [Fact]
    public Task DeleteBuilding() => Sends(new DeleteBuildingCommand(Id, ChildId), Permissions.Properties.Edit, x => x.DeleteBuilding(Id, ChildId));
}
