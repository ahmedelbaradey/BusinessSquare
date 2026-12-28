using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;

internal sealed class ChangeAgreementStatusCommandValidator : AbstractValidator<ChangeAgreementStatusCommand>
{
    public ChangeAgreementStatusCommandValidator() => RuleFor(x => x.Status).IsInEnum();
}
