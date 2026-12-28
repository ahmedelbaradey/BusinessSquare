using Microsoft.AspNetCore.Identity;

namespace BusinessSquare.Modules.Identity.Domain;

public sealed class UserRole : IdentityUserRole<Guid>
{
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
