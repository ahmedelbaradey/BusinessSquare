namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>The unit a visitor asked about, copied so the request still makes sense when the unit changes.</summary>
public sealed record RequestedUnit(Guid UnitId, string Code, Guid PropertyId, Guid OrganizationId);
