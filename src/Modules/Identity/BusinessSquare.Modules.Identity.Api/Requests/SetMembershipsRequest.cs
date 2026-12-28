namespace BusinessSquare.Modules.Identity.Api.Requests;

public sealed record SetMembershipsRequest(IReadOnlyList<Guid> OrganizationIds);
