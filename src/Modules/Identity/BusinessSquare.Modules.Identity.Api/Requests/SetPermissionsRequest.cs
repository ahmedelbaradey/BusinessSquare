using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Api.Requests;

public sealed record SetPermissionsRequest(IReadOnlyList<string> Permissions);
