namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;

public sealed record BuildingDto(Guid Id, string Code, string NameAr, string NameEn, IReadOnlyList<FloorDto> Floors, uint Version);
