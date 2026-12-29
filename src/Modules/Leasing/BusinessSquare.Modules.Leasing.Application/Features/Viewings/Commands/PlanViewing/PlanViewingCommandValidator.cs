using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;

internal sealed class PlanViewingCommandValidator : AbstractValidator<PlanViewingCommand>
{
    public PlanViewingCommandValidator()
    {
        RuleFor(x => x.StartsAt).NotEmpty();
        RuleFor(x => x.EmployeeId).NotEmpty();
    }
}
