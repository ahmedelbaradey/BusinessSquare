namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

/// <summary>Enough to choose a property by, for people who may not open it.</summary>
public sealed record PropertyNameDto(Guid Id, string Code, string NameAr, string NameEn, Guid OperatorOrganizationId);
