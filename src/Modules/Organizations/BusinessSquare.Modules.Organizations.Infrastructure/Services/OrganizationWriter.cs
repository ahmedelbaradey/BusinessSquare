using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Application.Abstractions;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;
using BusinessSquare.Modules.Organizations.Domain;
using BusinessSquare.Modules.Organizations.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Services;

internal sealed class OrganizationWriter(OrganizationRepository repository, IAccessScope scope) : IOrganizationWriter
{
    public async Task<Guid> CreateAsync(CreateOrganizationCommand command, CancellationToken ct)
    {
        Organization organization;
        if (command.ParentOrganizationId is { } parentId)
        {
            var parent = await repository.FindAsync(parentId, ct) ?? throw new NotFoundException(OrganizationErrorCodes.NotFound);
            organization = Organization.CreateBranch(parent, command.Code, command.NameAr, command.NameEn);
        }
        else
        {
            if (!scope.IsUnrestricted) throw new ForbiddenException(OrganizationErrorCodes.OnlySuperAdminCreatesCompanies);
            organization = Organization.CreateCompany(command.Code, command.NameAr, command.NameEn, command.CommercialRegistrationNumber, command.TaxNumber);
        }
        repository.Add(organization);
        return organization.Id;
    }

    public async Task UpdateAsync(UpdateOrganizationCommand command, CancellationToken ct)
    {
        var organization = await repository.FindAsync(command.Id, ct) ?? throw new NotFoundException(OrganizationErrorCodes.NotFound);
        repository.ExpectVersion(organization, command.Version);
        organization.Update(command.NameAr, command.NameEn, command.CommercialRegistrationNumber, command.TaxNumber, command.IsActive);
    }
}
