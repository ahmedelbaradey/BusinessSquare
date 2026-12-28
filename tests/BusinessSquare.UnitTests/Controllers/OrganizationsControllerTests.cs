using BusinessSquare.Modules.Organizations.Api.Controllers;
using BusinessSquare.Modules.Organizations.Api.Requests;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.GetOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class OrganizationsControllerTests : ControllerTests<OrganizationsController>
{
    [Fact]
    public Task List()
    {
        var query = new ListOrganizationsQuery(2, 10, "cairo");
        return Sends(query, Permissions.Organizations.View, x => x.List(query));
    }

    [Fact]
    public Task Get() => Sends(new GetOrganizationQuery(Id), Permissions.Organizations.View, x => x.Get(Id));

    [Fact]
    public Task Create()
    {
        var command = new CreateOrganizationCommand("BS", "شركة", "Company", null, null, null);
        return Sends(command, Permissions.Organizations.Manage, x => x.Create(command));
    }

    [Fact]
    public Task Update() => Sends(
        new UpdateOrganizationCommand(Id, "شركة", "Company", "CR", "TAX", false, Version), Permissions.Organizations.Manage,
        x => x.Update(Id, new UpdateOrganizationRequest("شركة", "Company", "CR", "TAX", false, Version)));
}
