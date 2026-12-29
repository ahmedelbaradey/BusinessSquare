using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreementPlaces;

public sealed record ListAgreementPlacesQuery(Guid PropertyId) : IQuery<BaseResponse<IReadOnlyList<AgreementPlaceDto>>>;
