using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;

public sealed record SetRolePermissionsCommand(Guid Id, IReadOnlyList<string> Permissions) : ICommand<BaseResponse<bool>>;
