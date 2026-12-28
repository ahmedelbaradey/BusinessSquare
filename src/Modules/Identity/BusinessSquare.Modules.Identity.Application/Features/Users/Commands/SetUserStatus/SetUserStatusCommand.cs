using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Domain;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;

public sealed record SetUserStatusCommand(Guid Id, AccountStatus Status, string? Reason) : ICommand<BaseResponse<bool>>;
