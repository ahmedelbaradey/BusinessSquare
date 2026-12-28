using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;

internal sealed class UpdatePropertyCommandHandler(IPropertyWriter properties) : ICommandHandler<UpdatePropertyCommand, BaseResponse<bool>>
{
    public async Task<BaseResponse<bool>> Handle(UpdatePropertyCommand request, CancellationToken ct)
    {
        await properties.UpdateAsync(request, ct);
        return Response.Success(true);
    }
}
