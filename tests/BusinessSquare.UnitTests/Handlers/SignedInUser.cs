using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.UnitTests.Handlers;

/// <summary>A caller with a known user and session.</summary>
internal sealed class SignedInUser : ICurrentUserService
{
    public static readonly Guid User = Guid.NewGuid(), Session = Guid.NewGuid();
    public Guid? UserId => User;
    public Guid? SessionId => Session;
    public bool IsInRole(string role) => false;
}
