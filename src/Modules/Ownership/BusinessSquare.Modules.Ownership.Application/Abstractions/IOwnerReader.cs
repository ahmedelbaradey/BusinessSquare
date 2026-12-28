using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IOwnerReader
{
    Task<PaginatedResult<OwnerDto>> ListAsync(ListOwnersQuery query, CancellationToken ct);
    Task<OwnerDto> GetAsync(Guid id, CancellationToken ct);
}
