using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Api.Requests;

public sealed record ChangeCommercialStatusRequest(CommercialStatus Status, uint Version);
