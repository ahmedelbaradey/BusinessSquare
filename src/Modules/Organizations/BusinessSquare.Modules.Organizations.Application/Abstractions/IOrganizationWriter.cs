using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;

namespace BusinessSquare.Modules.Organizations.Application.Abstractions;

public interface IOrganizationWriter
{
    Task<Guid> CreateAsync(CreateOrganizationCommand command, CancellationToken ct);
    Task UpdateAsync(UpdateOrganizationCommand command, CancellationToken ct);
}
