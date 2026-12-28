using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;

internal sealed class UpdateTenantCommandValidator : AbstractValidator<UpdateTenantCommand>
{
    public UpdateTenantCommandValidator()
    {
        Include(new TenantFieldsValidator());
        RuleFor(x => x.Status).IsInEnum();
    }
}
