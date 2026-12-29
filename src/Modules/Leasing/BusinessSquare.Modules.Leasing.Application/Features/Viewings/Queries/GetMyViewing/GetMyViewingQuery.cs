using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetMyViewing;

/// <summary>A colleague's viewing answers like one that does not exist (R65).</summary>
public sealed record GetMyViewingQuery(Guid Id) : IQuery<BaseResponse<ViewingDto>>;
