using BusinessSquare.Api.Features.Dashboard.Dtos;
using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Api.Features.Dashboard.Queries.GetDashboardSummary;

public sealed record GetDashboardSummaryQuery : IQuery<BaseResponse<DashboardSummary>>;
