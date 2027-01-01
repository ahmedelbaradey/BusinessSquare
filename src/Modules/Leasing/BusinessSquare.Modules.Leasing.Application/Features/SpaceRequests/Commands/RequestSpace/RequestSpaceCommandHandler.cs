using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;

internal sealed class RequestSpaceCommandHandler(ISpaceRequestIntake intake) : ICommandHandler<RequestSpaceCommand, BaseResponse<string>>
{
    public async Task<BaseResponse<string>> Handle(RequestSpaceCommand request, CancellationToken ct) =>
        Response.Created(await intake.SaveAsync(request, ct));
}
