using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignOut;

public sealed record SignOutCommand : ICommand<BaseResponse<bool>>;
