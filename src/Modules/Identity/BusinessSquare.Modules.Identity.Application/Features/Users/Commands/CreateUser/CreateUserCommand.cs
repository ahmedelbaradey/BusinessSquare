using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    string FullName, string Email, string? PhoneNumber, string PreferredLanguage, string Password,
    IReadOnlyList<string> Roles, IReadOnlyList<RolesInOrganization> OrganizationRoles) : IRoleSelection, ICommand<BaseResponse<Guid>>;
