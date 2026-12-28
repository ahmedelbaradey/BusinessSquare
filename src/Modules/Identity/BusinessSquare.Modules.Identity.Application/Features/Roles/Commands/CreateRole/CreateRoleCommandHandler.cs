using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;

internal sealed class CreateRoleCommandHandler(IRoleWriter roles) : ICommandHandler<CreateRoleCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreateRoleCommand request, CancellationToken ct) =>
        Response.Created(await roles.CreateAsync(request.Name.Trim(), request.Permissions, ct));
}
