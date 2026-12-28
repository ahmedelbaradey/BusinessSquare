using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserMemberships;

internal sealed class SetUserMembershipsCommandValidator : AbstractValidator<SetUserMembershipsCommand>
{
    public SetUserMembershipsCommandValidator() => RuleFor(x => x.OrganizationIds).NotNull();
}
