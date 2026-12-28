using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;

internal sealed class SetUserStatusCommandValidator : AbstractValidator<SetUserStatusCommand>
{
    public SetUserStatusCommandValidator()
    {
        RuleFor(x => x.Status).IsInEnum();
        RuleFor(x => x.Reason).MaximumLength(500);
        RuleFor(x => x.Reason).NotEmpty().WithErrorCode(ValidationErrorCodes.SuspensionReasonRequired).When(x => x.Status == AccountStatus.Suspended);
    }
}
