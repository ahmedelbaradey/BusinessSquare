using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.Modules.Properties.Api.Requests;

public sealed record UpdatePropertyRequest(PropertyDetails Details, bool IsActive, uint Version);
