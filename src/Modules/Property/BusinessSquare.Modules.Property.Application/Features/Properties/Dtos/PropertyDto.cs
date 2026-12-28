using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

public sealed record PropertyDto(
    Guid Id, string Code, string NameAr, string NameEn, string? DescriptionAr, string? DescriptionEn, OperatingModel OperatingModel,
    Guid OperatorOrganizationId, LocalizedName? OperatorName, string Governorate, string City, string AddressAr, string AddressEn,
    decimal? Latitude, decimal? Longitude, bool IsActive, IReadOnlyList<BuildingDto> Buildings, DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt, uint Version);
