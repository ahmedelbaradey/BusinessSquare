using BusinessSquare.Modules.Ownership.Api.Controllers;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.GetOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class OwnersControllerTests : ControllerTests<OwnersController>
{
    [Fact]
    public Task List()
    {
        var query = new ListOwnersQuery(2, 10, "nile");
        return Sends(query, Permissions.Owners.View, x => x.List(query));
    }

    [Fact]
    public Task Get() => Sends(new GetOwnerQuery(Id), Permissions.Owners.View, x => x.Get(Id));

    [Fact]
    public Task Create()
    {
        var command = new CreateOwnerCommand(OtherId, Samples.Owner);
        return Sends(command, Permissions.Owners.Manage, x => x.Create(command));
    }

    [Fact]
    public Task Update() => Sends(
        new UpdateOwnerCommand(Id, Samples.Owner, Version), Permissions.Owners.Manage, x => x.Update(Id, new UpdateOwnerRequest(Samples.Owner, Version)));
}
