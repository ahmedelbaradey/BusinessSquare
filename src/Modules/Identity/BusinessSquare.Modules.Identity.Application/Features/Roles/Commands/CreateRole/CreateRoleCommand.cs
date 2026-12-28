using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(string Name, IReadOnlyList<string> Permissions) : ICommand<BaseResponse<Guid>>;
