using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.DeleteRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Queries.ListRoles;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class RolesControllerTests : ControllerTests<RolesController>
{
    private static readonly string[] Granted = [Permissions.Units.View];

    [Fact]
    public Task List() => Sends(new ListRolesQuery(), Policies.SuperAdminOnly, x => x.List());

    [Fact]
    public Task Create()
    {
        var command = new CreateRoleCommand("Auditor", Granted);
        return Sends(command, Policies.SuperAdminOnly, x => x.Create(command));
    }

    [Fact]
    public Task SetPermissions() =>
        Sends(new SetRolePermissionsCommand(Id, Granted), Policies.SuperAdminOnly, x => x.SetPermissions(Id, new SetPermissionsRequest(Granted)));

    [Fact]
    public Task Delete() => Sends(new DeleteRoleCommand(Id), Policies.SuperAdminOnly, x => x.Delete(Id));
}
