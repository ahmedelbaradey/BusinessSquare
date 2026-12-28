using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Application.Abstractions;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;

internal sealed class CreatePropertyCommandHandler(IPropertyWriter properties) : ICommandHandler<CreatePropertyCommand, BaseResponse<Guid>>
{
    public async Task<BaseResponse<Guid>> Handle(CreatePropertyCommand request, CancellationToken ct) =>
        Response.Created(await properties.CreateAsync(request, ct));
}
