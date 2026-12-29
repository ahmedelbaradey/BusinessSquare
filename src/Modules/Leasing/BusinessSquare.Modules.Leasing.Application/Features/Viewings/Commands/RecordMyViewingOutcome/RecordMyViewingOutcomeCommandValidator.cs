using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;

internal sealed class RecordMyViewingOutcomeCommandValidator : AbstractValidator<RecordMyViewingOutcomeCommand>
{
    public RecordMyViewingOutcomeCommandValidator()
    {
        RuleFor(x => x.Outcome).IsInEnum();
    }
}
