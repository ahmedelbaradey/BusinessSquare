using BusinessSquare.Modules.Inventory.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.UnitStatuses.Commands.BlockUnit;

internal sealed class BlockUnitCommandValidator : AbstractValidator<BlockUnitCommand>
{
    public BlockUnitCommandValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(Unit.MaxBlockReason);
        RuleFor(x => x.Until).NotEmpty();
    }
}
