using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Domain;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;

public sealed record CreateOwnerCommand(Guid OrganizationId, OwnerDetails Details) : ICommand<BaseResponse<Guid>>;
