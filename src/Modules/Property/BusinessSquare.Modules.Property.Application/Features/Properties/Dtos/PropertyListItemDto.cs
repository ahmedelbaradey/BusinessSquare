using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

public sealed record PropertyListItemDto(
    Guid Id, string Code, string NameAr, string NameEn, OperatingModel OperatingModel, Guid OperatorOrganizationId,
    string Governorate, string City, bool IsActive, int BuildingCount);
