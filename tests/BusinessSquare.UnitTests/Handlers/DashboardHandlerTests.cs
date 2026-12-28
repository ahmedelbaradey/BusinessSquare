using BusinessSquare.Api.Features.Dashboard.Dtos;
using BusinessSquare.Api.Features.Dashboard.Queries.GetDashboardSummary;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class DashboardHandlerTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Theory]
    [InlineData(0, 0, null)]
    [InlineData(3, 1, 33.3)]
    [InlineData(2, 2, 100.0)]
    public async Task GetDashboardSummaryQueryHandler_works_out_the_occupancy_rate(int total, int occupied, double? rate)
    {
        var (properties, units) = (Substitute.For<IPropertyDirectory>(), Substitute.For<IUnitDirectory>());
        properties.CountAsync(Ct).Returns(new PropertyCounts(4, 5));
        units.CountAsync(Ct).Returns(new UnitCounts(total, 0, occupied));
        var response = await new GetDashboardSummaryQueryHandler(properties, units).Handle(new GetDashboardSummaryQuery(), Ct);
        Assert.Equal(new DashboardSummary(4, 5, total, 0, occupied, (decimal?)rate), response.Data);
    }
}
