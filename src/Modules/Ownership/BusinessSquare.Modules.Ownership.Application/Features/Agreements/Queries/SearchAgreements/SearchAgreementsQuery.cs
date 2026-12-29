using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;

/// <param name="Search">Part of a reference number or of an owner's name.</param>
public sealed record SearchAgreementsQuery(int Page = 1, int PageSize = 20, string? Search = null, AgreementType? Type = null, AgreementStatus? Status = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<OwnershipAgreementDto>>>;
