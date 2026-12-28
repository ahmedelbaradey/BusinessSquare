using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.ChangeAvailability;

internal sealed class ChangeAvailabilityCommandValidator : AbstractValidator<ChangeAvailabilityCommand>
{
    public ChangeAvailabilityCommandValidator() => RuleFor(x => x.Status).IsInEnum();
}
