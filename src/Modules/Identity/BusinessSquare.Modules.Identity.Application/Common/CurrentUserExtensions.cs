using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Identity.Application.Common;

internal static class CurrentUserExtensions
{
    public static Guid RequireUserId(this ICurrentUserService user) => user.UserId ?? throw new ForbiddenException("auth.required");
    public static Guid RequireSessionId(this ICurrentUserService user) => user.SessionId ?? throw new ForbiddenException("auth.required");
}
