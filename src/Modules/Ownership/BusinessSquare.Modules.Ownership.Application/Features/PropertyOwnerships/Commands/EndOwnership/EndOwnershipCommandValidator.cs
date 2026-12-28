using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;

internal sealed class EndOwnershipCommandValidator : AbstractValidator<EndOwnershipCommand>
{
    public EndOwnershipCommandValidator() => RuleFor(x => x.LastDay).NotEmpty();
}
