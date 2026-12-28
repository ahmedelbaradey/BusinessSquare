using BusinessSquare.BuildingBlocks.Application;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserMemberships;

public sealed record SetUserMembershipsCommand(Guid Id, IReadOnlyList<Guid> OrganizationIds) : ICommand<BaseResponse<bool>>;
