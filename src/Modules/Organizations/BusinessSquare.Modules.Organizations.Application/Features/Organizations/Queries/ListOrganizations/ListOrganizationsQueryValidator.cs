using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;

internal sealed class ListOrganizationsQueryValidator : AbstractValidator<ListOrganizationsQuery>
{
    public ListOrganizationsQueryValidator() => Include(new PagedQueryValidator());
}
