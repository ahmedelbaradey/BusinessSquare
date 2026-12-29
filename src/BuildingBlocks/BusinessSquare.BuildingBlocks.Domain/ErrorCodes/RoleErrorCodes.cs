namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: role. Each code is also the key of its message in SharedResources.</summary>
public static class RoleErrorCodes
{
    public const string NotFound = "role.not_found";
    public const string DuplicateName = "role.duplicate_name";
    public const string SuperAdminIsFixed = "role.super_admin_is_fixed";
    public const string SystemRole = "role.system_role";
    public const string InUse = "role.in_use";
    public const string NeedsOrganization = "role.needs_organization";
    public const string BelongsToNoOrganization = "role.belongs_to_no_organization";
}
