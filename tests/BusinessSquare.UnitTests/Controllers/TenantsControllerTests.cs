using BusinessSquare.Modules.Tenancy.Api.Controllers;
using BusinessSquare.Modules.Tenancy.Api.Requests;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.GetTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;
using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class TenantsControllerTests : ControllerTests<TenantsController>
{
    [Fact]
    public Task List()
    {
        var query = new ListTenantsQuery(2, 10, "delta");
        return Sends(query, Permissions.Tenants.View, x => x.List(query));
    }

    [Fact]
    public Task Get() => Sends(new GetTenantQuery(Id), Permissions.Tenants.View, x => x.Get(Id));

    [Fact]
    public Task Create()
    {
        var command = new CreateTenantCommand(OtherId, "دلتا", "Delta", null, null, null, null);
        return Sends(command, Permissions.Tenants.Manage, x => x.Create(command));
    }

    [Fact]
    public Task Update() => Sends(
        new UpdateTenantCommand(Id, "دلتا", "Delta", "CR", "TAX", "a@b.co", "010", TenantStatus.Suspended, Version), Permissions.Tenants.Manage,
        x => x.Update(Id, new UpdateTenantRequest("دلتا", "Delta", "CR", "TAX", "a@b.co", "010", TenantStatus.Suspended, Version)));
}
