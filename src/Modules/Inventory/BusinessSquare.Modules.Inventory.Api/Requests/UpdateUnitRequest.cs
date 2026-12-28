using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Api.Requests;

public sealed record UpdateUnitRequest(Guid FloorId, UnitDetails Details, uint Version);
