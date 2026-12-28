using BusinessSquare.Modules.Properties.Api.Controllers;
using BusinessSquare.Modules.Properties.Api.Requests;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.DeleteProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.GetProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;
using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class PropertiesControllerTests : ControllerTests<PropertiesController>
{
    [Fact]
    public Task List()
    {
        var query = new ListPropertiesQuery(2, 10, "tower", OperatingModel.MasterLease, OtherId, true);
        return Sends(query, Permissions.Properties.View, x => x.List(query));
    }

    [Fact]
    public Task Get() => Sends(new GetPropertyQuery(Id), Permissions.Properties.View, x => x.Get(Id));

    [Fact]
    public Task Create()
    {
        var command = new CreatePropertyCommand(OtherId, "NC-90", OperatingModel.MasterLease, Samples.Property);
        return Sends(command, Permissions.Properties.Create, x => x.Create(command));
    }

    [Fact]
    public Task Update() => Sends(
        new UpdatePropertyCommand(Id, Samples.Property, false, Version), Permissions.Properties.Edit,
        x => x.Update(Id, new UpdatePropertyRequest(Samples.Property, false, Version)));

    [Fact]
    public Task Delete() => Sends(new DeletePropertyCommand(Id), Permissions.Properties.Delete, x => x.Delete(Id));
}
