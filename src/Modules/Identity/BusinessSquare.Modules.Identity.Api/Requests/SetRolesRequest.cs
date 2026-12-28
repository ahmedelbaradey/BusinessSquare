namespace BusinessSquare.Modules.Identity.Api.Requests;

public sealed record SetRolesRequest(IReadOnlyList<string> Roles);
