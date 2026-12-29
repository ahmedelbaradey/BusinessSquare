using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetViewing;

public sealed record GetViewingQuery(Guid Id) : IQuery<BaseResponse<ViewingDto>>;
