using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;

public sealed record SetUserRolesCommand(Guid Id, IReadOnlyList<string> Roles) : ICommand<BaseResponse<bool>>;
