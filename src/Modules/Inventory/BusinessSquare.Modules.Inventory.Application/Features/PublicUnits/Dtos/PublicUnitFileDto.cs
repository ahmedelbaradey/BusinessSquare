using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;

public sealed record PublicUnitFileDto(Guid Id, UnitMediaKind Kind, string ContentType);
