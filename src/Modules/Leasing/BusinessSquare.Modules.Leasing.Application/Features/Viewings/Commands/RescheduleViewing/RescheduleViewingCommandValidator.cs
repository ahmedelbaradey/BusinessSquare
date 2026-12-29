using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;

internal sealed class RescheduleViewingCommandValidator : AbstractValidator<RescheduleViewingCommand>
{
    public RescheduleViewingCommandValidator()
    {
        RuleFor(x => x.StartsAt).NotEmpty();
        RuleFor(x => x.EmployeeId).NotEmpty();
    }
}
