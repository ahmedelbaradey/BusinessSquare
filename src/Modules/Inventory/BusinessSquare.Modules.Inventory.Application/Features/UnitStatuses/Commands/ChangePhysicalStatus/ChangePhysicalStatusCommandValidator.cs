using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangePhysicalStatus;

internal sealed class ChangePhysicalStatusCommandValidator : AbstractValidator<ChangePhysicalStatusCommand>
{
    public ChangePhysicalStatusCommandValidator() => RuleFor(x => x.Status).IsInEnum();
}
