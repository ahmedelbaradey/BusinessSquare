using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;

public sealed record UnitMediaDto(Guid Id, UnitMediaKind Kind, string FileName, string ContentType, long SizeBytes);
