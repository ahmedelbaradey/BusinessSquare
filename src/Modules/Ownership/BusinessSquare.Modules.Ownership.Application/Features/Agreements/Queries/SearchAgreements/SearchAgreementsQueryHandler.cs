using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;

internal sealed class SearchAgreementsQueryHandler(IAgreementReader agreements)
    : IQueryHandler<SearchAgreementsQuery, BaseResponse<PaginatedResult<OwnershipAgreementDto>>>
{
    public async Task<BaseResponse<PaginatedResult<OwnershipAgreementDto>>> Handle(SearchAgreementsQuery request, CancellationToken ct) =>
        Response.Success(await agreements.SearchAsync(request, ct));
}
