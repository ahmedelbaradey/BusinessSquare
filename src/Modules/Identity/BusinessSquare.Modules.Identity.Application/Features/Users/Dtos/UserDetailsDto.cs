using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

/// <param name="Roles">Only those that belong to no organization.</param>
public sealed record UserDetailsDto(
    Guid Id, string FullName, string Email, string? PhoneNumber, string PreferredLanguage, AccountStatus AccountStatus, string? LastStatusReason,
    IReadOnlyList<string> Roles, IReadOnlyList<OrganizationRolesDto> OrganizationRoles, DateTimeOffset CreatedAt);
