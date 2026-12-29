using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Readers;

internal sealed class LeadWithDelivery
{
    public required Lead Lead { get; init; }
    public required LeadDelivery Delivery { get; init; }
}
