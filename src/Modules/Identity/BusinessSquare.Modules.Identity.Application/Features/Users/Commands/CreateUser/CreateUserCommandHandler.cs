using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;

internal sealed class CreateUserCommandHandler(IUserCreator users, IOrganizationDirectory organizations) : ICommandHandler<CreateUserCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreateUserCommand request, CancellationToken ct)
    {
        await organizations.EnsureActiveAsync(request.OrganizationRoles.Select(x => x.OrganizationId), ct);
        return Response.Created(await users.CreateAsync(request, ct));
    }
}
