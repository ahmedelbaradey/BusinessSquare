using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;

internal sealed class RescheduleMyViewingCommandValidator : AbstractValidator<RescheduleMyViewingCommand>
{
    public RescheduleMyViewingCommandValidator()
    {
        RuleFor(x => x.StartsAt).NotEmpty();
    }
}
