using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Organizations.Application.Abstractions;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;

internal sealed class UpdateOrganizationCommandHandler(IOrganizationWriter organizations) : ICommandHandler<UpdateOrganizationCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateOrganizationCommand request, CancellationToken ct)
    {
        await organizations.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
