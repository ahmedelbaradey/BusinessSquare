using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;

public sealed record UpdatePropertyCommand(Guid Id, PropertyDetails Details, bool IsActive, uint Version) : ICommand<BaseResponse<bool>>;
