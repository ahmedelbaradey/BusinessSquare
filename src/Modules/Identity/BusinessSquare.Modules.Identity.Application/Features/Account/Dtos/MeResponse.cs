namespace BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

/// <param name="Roles">Only those that belong to no organization.</param>
/// <param name="Permissions">Everything the user may do somewhere.</param>
/// <param name="PermissionsEverywhere">What they may do in every organization. Only super admins have any.</param>
/// <param name="OrganizationPermissions">What they may do in some organizations.</param>
public sealed record MeResponse(
    Guid Id, string FullName, string Email, string PreferredLanguage, bool IsSuperAdmin,
    IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions,
    IReadOnlyList<string> PermissionsEverywhere, IReadOnlyList<OrganizationPermissionsDto> OrganizationPermissions);
