using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

public sealed record UserDto(
    Guid Id, string FullName, string Email, string? PhoneNumber, string PreferredLanguage, AccountStatus AccountStatus,
    IReadOnlyList<string> Roles, IReadOnlyList<Guid> OrganizationIds, DateTimeOffset CreatedAt);
