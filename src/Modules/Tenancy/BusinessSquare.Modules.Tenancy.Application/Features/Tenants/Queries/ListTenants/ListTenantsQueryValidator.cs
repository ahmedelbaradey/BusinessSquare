using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;

internal sealed class ListTenantsQueryValidator : AbstractValidator<ListTenantsQuery>
{
    public ListTenantsQueryValidator() => Include(new PagedQueryValidator());
}
