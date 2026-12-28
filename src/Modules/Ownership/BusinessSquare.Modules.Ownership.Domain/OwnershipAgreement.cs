using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Ownership.Domain;

/// <summary>
/// The basis on which an owner lets the operator run a property. Records the parties, type, period and state only;
/// fees, rent and revenue shares belong to the finance phase.
/// </summary>
public sealed class OwnershipAgreement : AuditedEntity
{
    private static readonly StateMachine<AgreementStatus> Transitions = new("agreement.invalid_transition", new Dictionary<AgreementStatus, AgreementStatus[]>
    {
        [AgreementStatus.Draft] = [AgreementStatus.Active, AgreementStatus.Terminated],
        [AgreementStatus.Active] = [AgreementStatus.Terminated]
    });

    private OwnershipAgreement() { }

    public Guid PropertyId { get; private init; }
    public Guid OperatorOrganizationId { get; private init; }
    public Guid OwnerId { get; private init; }
    public Owner Owner { get; private init; } = null!;
    public AgreementType Type { get; private init; }
    public string ReferenceNumber { get; private init; } = "";
    public DateOnly StartDate { get; private init; }
    public DateOnly? EndDate { get; private init; }
    public AgreementStatus Status { get; private set; } = AgreementStatus.Draft;

    /// <param name="operatingModel">How the property is operated; the agreement must be of the matching type.</param>
    /// <param name="ownerships">Every ownership of the property.</param>
    public static OwnershipAgreement Draft(
        Guid propertyId, Guid operatorOrganizationId, Guid ownerId, AgreementType type, string referenceNumber, DateOnly start, DateOnly? end,
        string operatingModel, IReadOnlyCollection<PropertyOwnership> ownerships)
    {
        if (end < start) throw new BusinessRuleException("agreement.invalid_period");
        if (type.ToString() != operatingModel) throw new BusinessRuleException("agreement.type_does_not_match_property");
        if (!ownerships.Any(x => x.OwnerId == ownerId && x.Covers(start))) throw new BusinessRuleException("agreement.party_is_not_owner");
        return new OwnershipAgreement
        {
            PropertyId = propertyId, OperatorOrganizationId = operatorOrganizationId, OwnerId = ownerId, Type = type,
            ReferenceNumber = referenceNumber, StartDate = start, EndDate = end
        };
    }

    public void MoveTo(AgreementStatus next)
    {
        Transitions.EnsureCanMove(Status, next);
        Status = next;
    }
}
