using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;

internal sealed class CreateTenantCommandValidator : AbstractValidator<CreateTenantCommand>
{
    public CreateTenantCommandValidator()
    {
        Include(new TenantFieldsValidator());
        RuleFor(x => x.ServicingOrganizationId).NotEmpty();
    }
}
