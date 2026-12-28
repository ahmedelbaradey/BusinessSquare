using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Api.Requests;

public sealed record SetStatusRequest(AccountStatus Status, string? Reason);
