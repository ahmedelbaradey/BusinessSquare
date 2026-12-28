using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeCommercialStatus;

internal sealed class ChangeCommercialStatusCommandValidator : AbstractValidator<ChangeCommercialStatusCommand>
{
    public ChangeCommercialStatusCommandValidator() => RuleFor(x => x.Status).IsInEnum();
}
