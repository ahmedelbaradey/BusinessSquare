using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;

public sealed record UpdateUserCommand(Guid Id, string FullName, string? PhoneNumber, string PreferredLanguage) : ICommand<BaseResponse<bool>>;
