using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Common;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;

internal sealed class UploadUnitMediaCommandHandler(IUnitMediaWriter media) : ICommandHandler<UploadUnitMediaCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(UploadUnitMediaCommand request, CancellationToken ct)
    {
        var contentType = await FileSignature.DetectAsync(request.Content, ct);
        var allowed = contentType is not null && (request.Kind == UnitMediaKind.FloorPlan || contentType != FileSignature.Pdf);
        if (!allowed) throw new BusinessRuleException(UnitErrorCodes.UnsupportedFile);
        return Response.Created(await media.AddAsync(request, contentType!, ct));
    }
}
