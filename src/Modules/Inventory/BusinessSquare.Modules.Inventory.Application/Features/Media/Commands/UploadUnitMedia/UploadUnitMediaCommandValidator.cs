using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;

internal sealed class UploadUnitMediaCommandValidator : AbstractValidator<UploadUnitMediaCommand>
{
    public const long MaxBytes = 10 * 1024 * 1024;

    public UploadUnitMediaCommandValidator()
    {
        RuleFor(x => x.Kind).IsInEnum();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content.Length).InclusiveBetween(1, MaxBytes).WithErrorCode(ValidationErrorCodes.FileSize).OverridePropertyName("File");
    }
}
