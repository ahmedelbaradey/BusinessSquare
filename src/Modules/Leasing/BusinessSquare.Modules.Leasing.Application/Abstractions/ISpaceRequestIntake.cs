using BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface ISpaceRequestIntake
{
    /// <summary>Saves the request and returns its reference. The same submission again gets the same reference.</summary>
    Task<string> SaveAsync(RequestSpaceCommand command, CancellationToken ct);
}
