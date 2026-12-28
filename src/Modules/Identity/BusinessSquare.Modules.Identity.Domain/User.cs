using BusinessSquare.BuildingBlocks.Domain;
using Microsoft.AspNetCore.Identity;

namespace BusinessSquare.Modules.Identity.Domain;

public sealed class User : IdentityUser<Guid>, IAuditable
{
    public User() => Id = Guid.CreateVersion7();

    public string FullName { get; set; } = "";

    /// <summary>"ar" or "en".</summary>
    public string PreferredLanguage { get; set; } = "ar";
    public AccountStatus AccountStatus { get; set; }
    public string? LastStatusReason { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
    public Guid? UpdatedBy { get; set; }

    public ICollection<UserRole> UserRoles { get; } = [];
    public ICollection<OrganizationMembership> Memberships { get; } = [];
}
