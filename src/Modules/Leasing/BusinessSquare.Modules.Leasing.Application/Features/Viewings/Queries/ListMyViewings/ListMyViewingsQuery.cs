using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;

/// <summary>The calendar of whoever asks (R65).</summary>
public sealed record ListMyViewingsQuery(DateOnly From, DateOnly To) : IQuery<BaseResponse<IReadOnlyList<ViewingDto>>>;
