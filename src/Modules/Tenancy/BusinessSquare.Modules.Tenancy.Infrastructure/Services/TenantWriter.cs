using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Application.Abstractions;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;
using BusinessSquare.Modules.Tenancy.Domain;
using BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Services;

internal sealed class TenantWriter(TenantRepository repository, IOrganizationDirectory organizations) : ITenantWriter
{
    public async Task<Guid> CreateAsync(CreateTenantCommand command, CancellationToken ct)
    {
        // The directory only knows organizations inside the caller's scope, so this is the access check too.
        if (!await organizations.IsActiveAsync(command.ServicingOrganizationId, ct)) throw new NotFoundException(OrganizationErrorCodes.NotFound);
        var tenant = Tenant.Create(command.ServicingOrganizationId, command.NameAr, command.NameEn, command.CommercialRegistrationNumber,
            command.TaxNumber, command.ContactEmail, command.ContactPhone);
        repository.Add(tenant);
        return tenant.Id;
    }

    public async Task UpdateAsync(UpdateTenantCommand command, CancellationToken ct)
    {
        var tenant = await repository.FindAsync(command.Id, ct) ?? throw new NotFoundException(TenantErrorCodes.NotFound);
        repository.ExpectVersion(tenant, command.Version);
        tenant.Update(command.NameAr, command.NameEn, command.CommercialRegistrationNumber, command.TaxNumber,
            command.ContactEmail, command.ContactPhone, command.Status);
    }
}
