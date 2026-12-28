namespace BusinessSquare.Modules.Identity.Api.Requests;

public sealed record UpdateUserRequest(string FullName, string? PhoneNumber, string PreferredLanguage);
