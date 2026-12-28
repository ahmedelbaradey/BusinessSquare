using BusinessSquare.Modules.Identity.Api.Controllers;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserMemberships;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class UsersControllerTests : ControllerTests<UsersController>
{
    [Fact]
    public Task List()
    {
        var query = new ListUsersQuery(2, 10, "sara");
        return Sends(query, Policies.SuperAdminOnly, x => x.List(query));
    }

    [Fact]
    public Task Get() => Sends(new GetUserQuery(Id), Policies.SuperAdminOnly, x => x.Get(Id));

    [Fact]
    public Task Create() => Sends(Samples.User, Policies.SuperAdminOnly, x => x.Create(Samples.User));

    [Fact]
    public Task Update() => Sends(
        new UpdateUserCommand(Id, "Sara", "0100", "ar"), Policies.SuperAdminOnly, x => x.Update(Id, new UpdateUserRequest("Sara", "0100", "ar")));

    [Fact]
    public Task SetRoles()
    {
        string[] roles = ["Finance"];
        return Sends(new SetUserRolesCommand(Id, roles), Policies.SuperAdminOnly, x => x.SetRoles(Id, new SetRolesRequest(roles)));
    }

    [Fact]
    public Task SetMemberships()
    {
        Guid[] organizations = [OtherId];
        return Sends(new SetUserMembershipsCommand(Id, organizations), Policies.SuperAdminOnly, x => x.SetMemberships(Id, new SetMembershipsRequest(organizations)));
    }

    [Fact]
    public Task SetStatus() => Sends(
        new SetUserStatusCommand(Id, AccountStatus.Suspended, "Left"), Policies.SuperAdminOnly,
        x => x.SetStatus(Id, new SetStatusRequest(AccountStatus.Suspended, "Left")));
}
