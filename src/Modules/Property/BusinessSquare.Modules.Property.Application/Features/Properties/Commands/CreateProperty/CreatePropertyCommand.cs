using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;

public sealed record CreatePropertyCommand(Guid OperatorOrganizationId, string Code, OperatingModel OperatingModel, PropertyDetails Details)
    : ICommand<BaseResponse<Guid>>;
