namespace BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

/// <param name="Roles">Only those that belong to no organization.</param>
/// <param name="Permissions">Everything the user may do somewhere.</param>
/// <param name="OrganizationPermissions">Where they may do it. Empty for super admins, who may do everything everywhere.</param>
public sealed record MeResponse(
    Guid Id, string FullName, string Email, string PreferredLanguage, bool IsSuperAdmin,
    IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions, IReadOnlyList<OrganizationPermissionsDto> OrganizationPermissions);
