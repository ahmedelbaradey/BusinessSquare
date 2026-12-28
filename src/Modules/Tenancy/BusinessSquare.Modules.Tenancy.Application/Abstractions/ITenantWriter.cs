using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

namespace BusinessSquare.Modules.Tenancy.Application.Abstractions;

public interface ITenantWriter
{
    Task<Guid> CreateAsync(CreateTenantCommand command, CancellationToken ct);
    Task UpdateAsync(UpdateTenantCommand command, CancellationToken ct);
}
