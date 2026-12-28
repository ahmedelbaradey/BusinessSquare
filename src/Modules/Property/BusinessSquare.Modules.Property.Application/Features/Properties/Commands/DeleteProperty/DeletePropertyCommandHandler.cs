using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.DeleteProperty;

internal sealed class DeletePropertyCommandHandler(IPropertyWriter properties) : ICommandHandler<DeletePropertyCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(DeletePropertyCommand request, CancellationToken ct)
    {
        await properties.DeleteAsync(request.Id, ct);
        return Response.Success(true);
    }
}
