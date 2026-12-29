using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;

internal sealed class ListPropertyNamesQueryValidator : AbstractValidator<ListPropertyNamesQuery>
{
    public ListPropertyNamesQueryValidator() => Include(new PagedQueryValidator());
}
