using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Sessions.Commands.SignOutOtherSessions;

public sealed record SignOutOtherSessionsCommand : ICommand<BaseResponse<bool>>;
