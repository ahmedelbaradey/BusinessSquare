using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Queries.ListPropertyOwnerships;

public sealed record ListPropertyOwnershipsQuery(Guid PropertyId) : IQuery<BaseResponse<IReadOnlyList<PropertyOwnershipDto>>>;
