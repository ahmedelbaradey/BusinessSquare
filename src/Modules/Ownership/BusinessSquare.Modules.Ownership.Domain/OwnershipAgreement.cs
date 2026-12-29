using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Ownership.Domain;

/// <summary>
/// The basis on which an owner lets the operator run a property or a part of it. Records the parties, type, place, period and state
/// only; fees, rent, shares and commissions belong to the finance phase.
/// </summary>
public sealed class OwnershipAgreement : AuditedEntity
{
    private static readonly StateMachine<AgreementStatus> Transitions = new(AgreementErrorCodes.InvalidTransition, new Dictionary<AgreementStatus, AgreementStatus[]>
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
    public AgreementCoverage Coverage { get; private init; }
    /// <summary>The covered property, building, floor or unit. The property itself is always in <see cref="PropertyId"/> too.</summary>
    public Guid PlaceId { get; private init; }
    public string ReferenceNumber { get; private init; } = "";
    public DateOnly StartDate { get; private init; }
    public DateOnly? EndDate { get; private init; }
    public AgreementStatus Status { get; private set; } = AgreementStatus.Draft;

    /// <param name="ownerships">
    /// Every ownership of the property. Shares are recorded for whole properties, so they say nothing about who owns one part of it.
    /// </param>
    public static OwnershipAgreement Draft(
        Guid propertyId, Guid operatorOrganizationId, AgreementTerms terms, IReadOnlyCollection<PropertyOwnership> ownerships)
    {
        if (terms.EndDate < terms.StartDate) throw new BusinessRuleException(AgreementErrorCodes.InvalidPeriod);
        if (terms.Coverage == AgreementCoverage.Property && !ownerships.Any(x => x.OwnerId == terms.OwnerId && x.Covers(terms.StartDate)))
            throw new BusinessRuleException(AgreementErrorCodes.PartyIsNotOwner);
        return new OwnershipAgreement
        {
            PropertyId = propertyId, OperatorOrganizationId = operatorOrganizationId, OwnerId = terms.OwnerId, Type = terms.Type,
            Coverage = terms.Coverage, PlaceId = terms.PlaceId, ReferenceNumber = terms.ReferenceNumber, StartDate = terms.StartDate, EndDate = terms.EndDate
        };
    }

    public void MoveTo(AgreementStatus next)
    {
        Transitions.EnsureCanMove(Status, next);
        Status = next;
    }
}
