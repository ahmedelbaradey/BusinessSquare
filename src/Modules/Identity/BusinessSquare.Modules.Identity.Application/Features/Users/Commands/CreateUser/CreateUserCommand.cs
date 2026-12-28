using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string FullName, string Email, string? PhoneNumber, string PreferredLanguage, string Password,
    IReadOnlyList<string> Roles, IReadOnlyList<Guid> OrganizationIds) : ICommand<BaseResponse<Guid>>;
