namespace BusinessSquare.IntegrationTests;

/// <summary>Puts a role where it belongs in a request: held in organizations, or in none.</summary>
public static class RoleChoice
{
    private static readonly string[] WithoutOrganization = ["SuperAdmin", "Owner", "TenantAdministrator", "TenantEmployee"];

    public static bool NeedsOrganization(string role) => !WithoutOrganization.Contains(role);

    public static string[] InNone(string role) => NeedsOrganization(role) ? [] : [role];

    public static object[] In(string role, params Guid[] organizations) => NeedsOrganization(role) ? [.. organizations.Select(x => In(x, role))] : [];

    public static object In(Guid organization, params string[] roles) => new { organizationId = organization, roles };

    /// <summary>The body that replaces somebody's roles.</summary>
    public static object Only(string role, params Guid[] organizations) => new { roles = InNone(role), organizationRoles = In(role, organizations) };

    public static object Only(params object[] organizationRoles) => new { roles = Array.Empty<string>(), organizationRoles };
}
