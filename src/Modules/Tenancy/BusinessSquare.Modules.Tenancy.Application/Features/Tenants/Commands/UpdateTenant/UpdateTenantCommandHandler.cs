using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

internal sealed class UpdateTenantCommandHandler(ITenantWriter tenants) : ICommandHandler<UpdateTenantCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdateTenantCommand request, CancellationToken ct)
    {
        await tenants.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
