using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface ILeadIntake
{
    /// <summary>Saves the request and returns its reference. The same submission again gets the same reference.</summary>
    Task<string> SaveAsync(RequestViewingCommand command, CancellationToken ct);
}
