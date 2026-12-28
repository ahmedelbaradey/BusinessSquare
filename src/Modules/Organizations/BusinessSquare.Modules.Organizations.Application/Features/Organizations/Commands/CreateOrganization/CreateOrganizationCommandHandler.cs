using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Abstractions;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;

internal sealed class CreateOrganizationCommandHandler(IOrganizationWriter organizations) : ICommandHandler<CreateOrganizationCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreateOrganizationCommand request, CancellationToken ct) =>
        Response.Created(await organizations.CreateAsync(request, ct));
}
