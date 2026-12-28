namespace BusinessSquare.Modules.Inventory.Domain;

public sealed record UnitLocation(Guid FloorId, Guid BuildingId, Guid PropertyId, Guid OperatorOrganizationId);
