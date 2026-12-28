using Microsoft.AspNetCore.Identity;

namespace BusinessSquare.Modules.Identity.Domain;

public sealed class Role : IdentityRole<Guid>
{
    public Role() => Id = Guid.CreateVersion7();

    /// <summary>System roles are seeded and cannot be renamed or deleted; their permissions can be changed.</summary>
    public bool IsSystem { get; set; }
}
