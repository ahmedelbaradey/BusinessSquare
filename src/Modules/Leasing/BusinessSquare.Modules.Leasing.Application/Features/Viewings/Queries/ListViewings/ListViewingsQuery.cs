using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewings;

/// <summary>The calendar from one day to another, both included, as days in Egypt.</summary>
public sealed record ListViewingsQuery(DateOnly From, DateOnly To) : IQuery<BaseResponse<IReadOnlyList<ViewingDto>>>;
