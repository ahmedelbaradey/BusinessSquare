using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;

internal sealed class CreateTenantCommandHandler(ITenantWriter tenants) : ICommandHandler<CreateTenantCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreateTenantCommand request, CancellationToken ct) =>
        Response.Created(await tenants.CreateAsync(request, ct));
}
