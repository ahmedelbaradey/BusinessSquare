using BusinessSquare.BuildingBlocks.Application;
using Microsoft.AspNetCore.Http;

namespace BusinessSquare.BuildingBlocks.Infrastructure;

public sealed class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public Guid? UserId => Read(TokenClaims.UserId);
    public Guid? SessionId => Read(TokenClaims.SessionId);
    public bool IsInRole(string role) => accessor.HttpContext?.User.IsInRole(role) ?? false;

    private Guid? Read(string claim) =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirst(claim)?.Value, out var id) ? id : null;
}
