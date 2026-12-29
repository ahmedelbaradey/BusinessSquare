using BusinessSquare.Api.Features.Dashboard.Dtos;
using BusinessSquare.Api.Features.Dashboard.Queries.GetDashboardSummary;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class DashboardHandlerTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task GetDashboardSummaryQueryHandler_puts_the_figures_of_the_modules_together()
    {
        var (properties, units, occupancy) = (Substitute.For<IPropertyDirectory>(), Substitute.For<IUnitDirectory>(), Substitute.For<IOccupancyDirectory>());
        var figures = new OccupancyFigures(33.3m, 50, 150, 1, 3);
        properties.CountAsync(Ct).Returns(new PropertyCounts(4, 5));
        units.CountAsync(Ct).Returns(new UnitCounts(6, 2, 1));
        occupancy.MeasureAsync(Ct).Returns(figures);
        var response = await new GetDashboardSummaryQueryHandler(properties, units, occupancy).Handle(new GetDashboardSummaryQuery(), Ct);
        Assert.Equal(new DashboardSummary(4, 5, 6, 2, 1, figures), response.Data);
    }
}
