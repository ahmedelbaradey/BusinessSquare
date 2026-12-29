using BusinessSquare.Modules.Ownership.Api.Controllers;
using BusinessSquare.Modules.Ownership.Api.Requests;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Queries.ListPropertyOwnerships;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class PropertyOwnershipsControllerTests : ControllerTests<PropertyOwnershipsController>
{
    [Fact]
    public Task ListOwnerships() => Sends(new ListPropertyOwnershipsQuery(Id), Permissions.Agreements.View, x => x.ListOwnerships(Id));

    [Fact]
    public Task Assign() => Sends(
        new AssignOwnershipCommand(Id, OtherId, 60, Samples.Day, null), Permissions.Agreements.Manage,
        x => x.Assign(Id, new AssignOwnershipRequest(OtherId, 60, Samples.Day, null)));

    [Fact]
    public Task End() => Sends(
        new EndOwnershipCommand(Id, ChildId, Samples.Day, Version), Permissions.Agreements.Manage, x => x.End(Id, ChildId, new EndOwnershipRequest(Samples.Day, Version)));
}
