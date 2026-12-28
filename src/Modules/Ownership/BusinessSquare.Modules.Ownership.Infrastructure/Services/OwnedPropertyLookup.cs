using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Services;

/// <summary>Finds the property a request is about. The directory only knows properties the caller may access.</summary>
internal sealed class OwnedPropertyLookup(IPropertyDirectory properties)
{
    public async Task<PropertySummary> FindAsync(Guid id, CancellationToken ct) =>
        await properties.FindPropertyAsync(id, ct) ?? throw new NotFoundException(PropertyErrorCodes.NotFound);
}
