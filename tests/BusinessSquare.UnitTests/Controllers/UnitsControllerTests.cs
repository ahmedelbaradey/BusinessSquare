using BusinessSquare.Modules.Inventory.Api.Controllers;
using BusinessSquare.Modules.Inventory.Api.Requests;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.DeleteUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.GetUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class UnitsControllerTests : ControllerTests<UnitsController>
{
    [Fact]
    public Task List()
    {
        var query = new ListUnitsQuery(2, 10, "A-1", Id, ChildId, UnitType.MeetingRoom);
        return Sends(query, Permissions.Units.View, x => x.List(query));
    }

    [Fact]
    public Task Get() => Sends(new GetUnitQuery(Id), Permissions.Units.View, x => x.Get(Id));

    [Fact]
    public Task Create()
    {
        var command = new CreateUnitCommand(ChildId, "A-101", Samples.UnitDetails);
        return Sends(command, Permissions.Units.Create, x => x.Create(command));
    }

    [Fact]
    public Task Update() => Sends(
        new UpdateUnitCommand(Id, ChildId, Samples.UnitDetails, Version), Permissions.Units.Edit,
        x => x.Update(Id, new UpdateUnitRequest(ChildId, Samples.UnitDetails, Version)));

    [Fact]
    public Task Delete() => Sends(new DeleteUnitCommand(Id), Permissions.Units.Delete, x => x.Delete(Id));
}
