using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Api.Requests;

public sealed record ChangeAvailabilityRequest(AvailabilityStatus Status, uint Version);
