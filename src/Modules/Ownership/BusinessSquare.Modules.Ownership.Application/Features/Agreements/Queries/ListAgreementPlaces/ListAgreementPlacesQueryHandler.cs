using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreementPlaces;

internal sealed class ListAgreementPlacesQueryHandler(IAgreementPlaceReader places)
    : IQueryHandler<ListAgreementPlacesQuery, BaseResponse<IReadOnlyList<AgreementPlaceDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<AgreementPlaceDto>>> Handle(ListAgreementPlacesQuery request, CancellationToken ct) =>
        Response.Success(await places.ListAsync(request.PropertyId, ct));
}
