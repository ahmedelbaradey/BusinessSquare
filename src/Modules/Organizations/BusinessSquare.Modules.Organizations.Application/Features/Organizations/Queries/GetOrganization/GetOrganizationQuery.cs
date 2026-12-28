using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.GetOrganization;

public sealed record GetOrganizationQuery(Guid Id) : IQuery<BaseResponse<OrganizationDto>>;
