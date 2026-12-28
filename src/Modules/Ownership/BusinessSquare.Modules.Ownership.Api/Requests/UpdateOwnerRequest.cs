using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Api.Requests;

public sealed record UpdateOwnerRequest(OwnerDetails Details, uint Version);
