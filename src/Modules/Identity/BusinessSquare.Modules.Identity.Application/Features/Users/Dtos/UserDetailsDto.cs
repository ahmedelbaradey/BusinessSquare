using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

public sealed record UserDetailsDto(
    Guid Id, string FullName, string Email, string? PhoneNumber, string PreferredLanguage, AccountStatus AccountStatus, string? LastStatusReason,
    IReadOnlyList<string> Roles, IReadOnlyList<UserOrganizationDto> Organizations, DateTimeOffset CreatedAt);
