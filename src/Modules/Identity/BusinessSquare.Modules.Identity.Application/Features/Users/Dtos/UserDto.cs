using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

/// <param name="Roles">Every role the user holds anywhere, each once.</param>
public sealed record UserDto(
    Guid Id, string FullName, string Email, string? PhoneNumber, string PreferredLanguage, AccountStatus AccountStatus,
    IReadOnlyList<string> Roles, DateTimeOffset CreatedAt);
