namespace BusinessSquare.Shared.Contracts;

public sealed record FloorLocation(Guid FloorId, Guid BuildingId, Guid PropertyId, Guid OperatorOrganizationId);
