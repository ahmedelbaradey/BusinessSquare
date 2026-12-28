using BusinessSquare.Api.Controllers;
using BusinessSquare.Api.Features.Dashboard.Queries.GetDashboardSummary;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class DashboardControllerTests : ControllerTests<DashboardController>
{
    [Fact]
    public Task Summary() => Sends(new GetDashboardSummaryQuery(), Permissions.Dashboard.View, x => x.Summary());
}
