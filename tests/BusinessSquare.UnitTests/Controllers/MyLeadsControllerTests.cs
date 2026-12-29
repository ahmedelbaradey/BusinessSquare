using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.GetMyLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class MyLeadsControllerTests : ControllerTests<MyLeadsController>
{
    [Fact]
    public Task List() => Sends(new ListMyLeadsQuery(2), Permissions.Leads.ViewOwn, x => x.List(new ListMyLeadsQuery(2, 20, null)));

    [Fact]
    public Task Get() => Sends(new GetMyLeadQuery(Id), Permissions.Leads.ViewOwn, x => x.Get(Id));
}
