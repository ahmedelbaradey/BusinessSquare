using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>Fills in the names other modules keep: of the property and of the employee.</summary>
public interface IViewingNames
{
    Task<IReadOnlyList<ViewingDto>> AddToAsync(IReadOnlyList<ViewingDto> viewings, CancellationToken ct);
}
