using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;

namespace BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;

internal sealed class RequestViewingCommandHandler(ILeadIntake intake) : ICommandHandler<RequestViewingCommand, BaseResponse<string>>
{
    public async Task<BaseResponse<string>> Handle(RequestViewingCommand request, CancellationToken ct) =>
        Response.Created(await intake.SaveAsync(request, ct));
}
