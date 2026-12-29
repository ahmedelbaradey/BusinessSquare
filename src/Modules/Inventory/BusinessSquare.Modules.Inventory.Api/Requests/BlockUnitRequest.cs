namespace BusinessSquare.Modules.Inventory.Api.Requests;

public sealed record BlockUnitRequest(string Reason, DateOnly Until, uint Version);
