using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;

internal sealed class ListOwnersQueryValidator : AbstractValidator<ListOwnersQuery>
{
    public ListOwnersQueryValidator() => Include(new PagedQueryValidator());
}
