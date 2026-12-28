using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;

internal sealed class ListUsersQueryValidator : AbstractValidator<ListUsersQuery>
{
    public ListUsersQueryValidator() => Include(new PagedQueryValidator());
}
