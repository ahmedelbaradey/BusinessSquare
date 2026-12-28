using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.ListAgreements;

public sealed record ListAgreementsQuery(Guid PropertyId) : IQuery<BaseResponse<IReadOnlyList<OwnershipAgreementDto>>>;
