using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;

/// <param name="City">As the property has it, in any capitalization.</param>
/// <param name="AreaFrom">In square meters, itself included.</param>
/// <param name="AreaBelow">In square meters, itself left out, so that ranges can follow one another.</param>
/// <param name="SimilarTo">A unit that need no longer be on the website. The closest ones come first, and it is left out itself (R03).</param>
public sealed record ListPublicUnitsQuery(
    int Page = 1, int PageSize = 20, string? Search = null, string? City = null, UnitType? Type = null, decimal? AreaFrom = null, decimal? AreaBelow = null,
    Guid? SimilarTo = null)
    : IPagedQuery, IQuery<BaseResponse<PaginatedResult<PublicUnitListItemDto>>>;
