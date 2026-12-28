using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;

namespace BusinessSquare.Modules.Organizations.Application.Abstractions;

public interface IOrganizationReader
{
    Task<PaginatedResult<OrganizationDto>> ListAsync(ListOrganizationsQuery query, CancellationToken ct);
    Task<OrganizationDto> GetAsync(Guid id, CancellationToken ct);
}
