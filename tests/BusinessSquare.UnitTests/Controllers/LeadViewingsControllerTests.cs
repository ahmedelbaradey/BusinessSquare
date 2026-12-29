using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListLeadViewings;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewingEmployees;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class LeadViewingsControllerTests : ControllerTests<LeadViewingsController>
{
    private static readonly DateTimeOffset Start = new(2027, 2, 1, 10, 0, 0, TimeSpan.FromHours(2));

    [Fact]
    public Task List() => Sends(new ListLeadViewingsQuery(Id), Permissions.Viewings.View, x => x.List(Id));

    [Fact]
    public Task ListEmployees() => Sends(new ListViewingEmployeesQuery(Id), Permissions.Viewings.Manage, x => x.ListEmployees(Id));

    [Fact]
    public Task Plan() => Sends(new PlanViewingCommand(Id, Start, OtherId), $"{Permissions.Leads.View} + {Permissions.Viewings.Manage}", x => x.Plan(Id, new PlanViewingRequest(Start, OtherId)));
}
