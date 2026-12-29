using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicCities;

/// <summary>The cities a visitor can choose from: those with a published unit.</summary>
public sealed record ListPublicCitiesQuery : IQuery<BaseResponse<IReadOnlyList<string>>>;
