using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;

internal sealed class RecordViewingOutcomeCommandValidator : AbstractValidator<RecordViewingOutcomeCommand>
{
    public RecordViewingOutcomeCommandValidator()
    {
        RuleFor(x => x.Outcome).IsInEnum();
    }
}
