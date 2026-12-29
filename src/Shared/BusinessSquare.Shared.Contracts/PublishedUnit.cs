namespace BusinessSquare.Shared.Contracts;

/// <summary>What another module needs to know about a unit on the website.</summary>
public sealed record PublishedUnit(Guid Id, string Code, Guid PropertyId, Guid OperatorOrganizationId);
