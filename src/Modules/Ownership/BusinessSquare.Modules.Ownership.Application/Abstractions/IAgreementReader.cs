using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;

namespace BusinessSquare.Modules.Ownership.Application.Abstractions;

public interface IAgreementReader
{
    Task<IReadOnlyList<OwnershipAgreementDto>> ListAsync(Guid propertyId, CancellationToken ct);
    Task<PaginatedResult<OwnershipAgreementDto>> SearchAsync(SearchAgreementsQuery query, CancellationToken ct);
}
