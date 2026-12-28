using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Ownership.Domain;

/// <summary>One owner's share of one property over a period. Several may overlap, up to 100% on any day.</summary>
public sealed class PropertyOwnership : AuditedEntity
{
    private PropertyOwnership() { }

    public Guid PropertyId { get; private init; }

    /// <summary>Copied from the property, to isolate rows without leaving the module.</summary>
    public Guid OperatorOrganizationId { get; private init; }
    public Guid OwnerId { get; private init; }
    public Owner Owner { get; private init; } = null!;
    public decimal SharePercentage { get; private init; }
    public DateOnly EffectiveFrom { get; private init; }

    /// <summary>Last day of ownership; null while it continues.</summary>
    public DateOnly? EffectiveTo { get; private set; }

    /// <param name="existing">Every other ownership of the same property.</param>
    public static PropertyOwnership Assign(
        Guid propertyId, Guid operatorOrganizationId, Guid ownerId, decimal share, DateOnly from, DateOnly? to, IReadOnlyCollection<PropertyOwnership> existing)
    {
        if (share is <= 0 or > 100) throw new BusinessRuleException(OwnershipErrorCodes.InvalidShare);
        if (to < from) throw new BusinessRuleException(OwnershipErrorCodes.InvalidPeriod);

        var ownership = new PropertyOwnership
        {
            PropertyId = propertyId, OperatorOrganizationId = operatorOrganizationId, OwnerId = ownerId,
            SharePercentage = share, EffectiveFrom = from, EffectiveTo = to
        };
        var overlapping = existing.Where(ownership.Overlaps).ToList();
        if (overlapping.Any(x => x.OwnerId == ownerId)) throw new BusinessRuleException(OwnershipErrorCodes.OwnerAlreadyAssigned);

        // The total can only peak on a day when some share begins.
        var peak = overlapping.Select(x => x.EffectiveFrom).Append(from)
            .Where(ownership.Covers)
            .Max(day => overlapping.Where(x => x.Covers(day)).Sum(x => x.SharePercentage));
        if (peak + share > 100) throw new BusinessRuleException(OwnershipErrorCodes.Exceeds100, 100 - peak);
        return ownership;
    }

    public void End(DateOnly lastDay)
    {
        if (lastDay < EffectiveFrom || lastDay > EffectiveTo) throw new BusinessRuleException(OwnershipErrorCodes.InvalidPeriod);
        EffectiveTo = lastDay;
    }

    public bool Covers(DateOnly day) => EffectiveFrom <= day && (EffectiveTo is null || day <= EffectiveTo);

    private bool Overlaps(PropertyOwnership other) =>
        (other.EffectiveTo is null || EffectiveFrom <= other.EffectiveTo) && (EffectiveTo is null || other.EffectiveFrom <= EffectiveTo);
}
