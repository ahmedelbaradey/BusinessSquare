using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;

internal sealed class ListPropertiesQueryValidator : AbstractValidator<ListPropertiesQuery>
{
    public ListPropertiesQueryValidator() => Include(new PagedQueryValidator());
}
