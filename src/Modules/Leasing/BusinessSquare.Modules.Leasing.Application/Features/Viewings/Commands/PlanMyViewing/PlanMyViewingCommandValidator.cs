using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;

internal sealed class PlanMyViewingCommandValidator : AbstractValidator<PlanMyViewingCommand>
{
    public PlanMyViewingCommandValidator()
    {
        RuleFor(x => x.StartsAt).NotEmpty();
    }
}
