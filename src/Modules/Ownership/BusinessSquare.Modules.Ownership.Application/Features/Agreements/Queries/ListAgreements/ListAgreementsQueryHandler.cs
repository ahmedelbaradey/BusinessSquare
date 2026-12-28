using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreements;

internal sealed class ListAgreementsQueryHandler(IAgreementReader agreements) : IQueryHandler<ListAgreementsQuery, BaseResponse<IReadOnlyList<OwnershipAgreementDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<OwnershipAgreementDto>>> Handle(ListAgreementsQuery request, CancellationToken ct) =>
        Response.Success(await agreements.ListAsync(request.PropertyId, ct));
}
