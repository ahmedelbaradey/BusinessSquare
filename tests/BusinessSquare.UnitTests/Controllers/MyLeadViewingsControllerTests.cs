using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyLeadViewings;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class MyLeadViewingsControllerTests : ControllerTests<MyLeadViewingsController>
{
    private static readonly DateTimeOffset Start = new(2027, 2, 1, 10, 0, 0, TimeSpan.FromHours(2));

    [Fact]
    public Task List() => Sends(new ListMyLeadViewingsQuery(Id), Permissions.Viewings.ManageOwn, x => x.List(Id));

    [Fact]
    public Task Plan() => Sends(new PlanMyViewingCommand(Id, Start), Permissions.Viewings.ManageOwn, x => x.Plan(Id, new PlanMyViewingRequest(Start)));
}
