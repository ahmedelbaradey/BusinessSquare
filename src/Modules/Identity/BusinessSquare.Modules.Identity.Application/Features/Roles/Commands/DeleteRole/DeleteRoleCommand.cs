using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.DeleteRole;

public sealed record DeleteRoleCommand(Guid Id) : ICommand<BaseResponse<bool>>;
