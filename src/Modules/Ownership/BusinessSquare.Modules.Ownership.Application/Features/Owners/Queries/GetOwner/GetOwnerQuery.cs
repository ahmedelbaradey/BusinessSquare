using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.GetOwner;

public sealed record GetOwnerQuery(Guid Id) : IQuery<BaseResponse<OwnerDto>>;
