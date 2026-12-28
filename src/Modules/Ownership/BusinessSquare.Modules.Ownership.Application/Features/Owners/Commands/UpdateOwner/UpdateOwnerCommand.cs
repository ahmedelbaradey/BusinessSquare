using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;

public sealed record UpdateOwnerCommand(Guid Id, OwnerDetails Details, uint Version) : ICommand<BaseResponse<bool>>;
