using BusinessSquare.Modules.Tenancy.Api.Controllers;
using BusinessSquare.Modules.Tenancy.Api.Requests;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.RemoveTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Queries.ListTenantMembers;
using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class TenantMembersControllerTests : ControllerTests<TenantMembersController>
{
    [Fact]
    public Task List() => Sends(new ListTenantMembersQuery(Id), Permissions.PortalUsers.View, x => x.List(Id));

    [Fact]
    public Task AddMember() => Sends(
        new AddTenantMemberCommand(Id, "sara@example.com", TenantMemberRole.Employee), Permissions.PortalUsers.Manage,
        x => x.AddMember(Id, new AddTenantMemberRequest("sara@example.com", TenantMemberRole.Employee)));

    [Fact]
    public Task RemoveMember() => Sends(new RemoveTenantMemberCommand(Id, OtherId), Permissions.PortalUsers.Manage, x => x.RemoveMember(Id, OtherId));
}
