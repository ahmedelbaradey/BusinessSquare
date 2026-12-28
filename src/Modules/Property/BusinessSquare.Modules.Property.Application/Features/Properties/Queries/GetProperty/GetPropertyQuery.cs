using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.GetProperty;

public sealed record GetPropertyQuery(Guid Id) : IQuery<BaseResponse<PropertyDto>>;
