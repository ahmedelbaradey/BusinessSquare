using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Api.Requests;

public sealed record ChangePhysicalStatusRequest(PhysicalStatus Status, uint Version);
