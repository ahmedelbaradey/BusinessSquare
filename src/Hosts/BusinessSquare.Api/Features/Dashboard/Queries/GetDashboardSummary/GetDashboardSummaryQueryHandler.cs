using BusinessSquare.Api.Features.Dashboard.Dtos;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Api.Features.Dashboard.Queries.GetDashboardSummary;

/// <summary>Lives in the host because it only combines what two modules already know.</summary>
internal sealed class GetDashboardSummaryQueryHandler(IPropertyDirectory properties, IUnitDirectory units)
    : IQueryHandler<GetDashboardSummaryQuery, BaseResponse<DashboardSummary>>
{
    public async Task<BaseResponse<DashboardSummary>> Handle(GetDashboardSummaryQuery request, CancellationToken ct)
    {
        var propertyCounts = await properties.CountAsync(ct);
        var unitCounts = await units.CountAsync(ct);
        decimal? occupancy = unitCounts.Total == 0 ? null : Math.Round(100m * unitCounts.Occupied / unitCounts.Total, 1);
        return Response.Success(new DashboardSummary(
            propertyCounts.Properties, propertyCounts.Buildings, unitCounts.Total, unitCounts.Available, unitCounts.Occupied, occupancy));
    }
}
