using Microsoft.AspNetCore.Identity;

namespace BusinessSquare.Modules.Identity.Domain;

/// <summary>A role that belongs to no organization: super admin and the portal roles. The others are an <see cref="OrganizationRole"/>.</summary>
public sealed class UserRole : IdentityUserRole<Guid>
{
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
