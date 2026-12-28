using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;

/// <param name="Content">A seekable stream of the uploaded file.</param>
public sealed record UploadUnitMediaCommand(Guid UnitId, UnitMediaKind Kind, string FileName, Stream Content) : ICommand<BaseResponse<Guid>>;
