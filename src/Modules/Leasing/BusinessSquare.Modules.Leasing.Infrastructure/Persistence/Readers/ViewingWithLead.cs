using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Readers;

internal sealed class ViewingWithLead
{
    public required Viewing Viewing { get; init; }
    public required Lead Lead { get; init; }
}
