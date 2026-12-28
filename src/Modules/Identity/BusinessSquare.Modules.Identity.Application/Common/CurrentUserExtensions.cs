using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Identity.Application.Common;

internal static class CurrentUserExtensions
{
    public static Guid RequireUserId(this ICurrentUserService user) => user.UserId ?? throw new ForbiddenException(AuthErrorCodes.Required);
    public static Guid RequireSessionId(this ICurrentUserService user) => user.SessionId ?? throw new ForbiddenException(AuthErrorCodes.Required);
}
