namespace BusinessSquare.Modules.Ownership.Api.Requests;

public sealed record EndOwnershipRequest(DateOnly LastDay, uint Version);
