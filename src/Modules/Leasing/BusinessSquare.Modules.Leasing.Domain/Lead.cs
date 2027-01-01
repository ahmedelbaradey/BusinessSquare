using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>
/// A visitor's request: to see a unit, or for a space that suits them (R55). Kept here before anything is sent to the CRM, so an outage there never loses one (R06).
/// Whom it is assigned to counts once the CRM has confirmed it (R37); until then it is only proposed.
/// </summary>
public sealed class Lead : AuditedEntity
{
    private Lead() { }

    private Lead(Guid submissionId, string reference, Guid organizationId, Visitor visitor, ViewingWishes wishes, LeadOrigin origin)
    {
        (SubmissionId, Reference, OrganizationId) = (submissionId, reference, organizationId);
        (Name, Phone, Email, Company) = (visitor.Name, visitor.Phone, visitor.Email, visitor.Company);
        (ContactBy, TeamSize, MoveInDate, Notes) = (wishes.ContactBy, wishes.TeamSize, wishes.MoveInDate, wishes.Notes);
        Source = origin.UtmCampaign is null ? LeadSource.Website : LeadSource.Campaign;
        (Language, Page, UtmSource, UtmMedium, UtmCampaign) = (origin.Language, origin.Page, origin.UtmSource, origin.UtmMedium, origin.UtmCampaign);
    }

    /// <summary>Of the unit, or the company itself when there is none. Decides who may see the request.</summary>
    public Guid OrganizationId { get; private init; }

    /// <summary>Chosen by the form, so that sending the same form twice makes one request.</summary>
    public Guid SubmissionId { get; private init; }

    /// <summary>What the visitor is told, to mention when they call.</summary>
    public string Reference { get; private init; } = "";

    public string Name { get; private init; } = "";
    public string Phone { get; private init; } = "";
    public string? Email { get; private init; }
    public string? Company { get; private init; }

    /// <summary>Null, like its code and property, when the visitor asks for no unit in particular.</summary>
    public Guid? UnitId { get; private init; }
    public string? UnitCode { get; private init; }
    public Guid? PropertyId { get; private init; }

    public string? City { get; private init; }
    public decimal? AreaSqm { get; private init; }
    public DeliveryLevel? DeliveryLevel { get; private init; }

    public ContactMethod ContactBy { get; private init; }
    public int? TeamSize { get; private init; }
    public DateOnly? MoveInDate { get; private init; }
    public string? Notes { get; private init; }

    public LeadSource Source { get; private init; }
    public string Language { get; private init; } = "";
    public string? Page { get; private init; }
    public string? UtmSource { get; private init; }
    public string? UtmMedium { get; private init; }
    public string? UtmCampaign { get; private init; }

    public Guid? EmployeeId { get; private set; }
    public Guid? ProposedEmployeeId { get; private set; }

    public static Lead ForUnit(Guid submissionId, string reference, RequestedUnit unit, Visitor visitor, ViewingWishes wishes, LeadOrigin origin) =>
        new(submissionId, reference, unit.OrganizationId, visitor, wishes, origin) { UnitId = unit.UnitId, UnitCode = unit.Code, PropertyId = unit.PropertyId };

    public static Lead ForSpace(Guid submissionId, string reference, Guid companyId, SpaceWishes space, Visitor visitor, ViewingWishes wishes, LeadOrigin origin) =>
        new(submissionId, reference, companyId, visitor, wishes, origin) { City = space.City, AreaSqm = space.AreaSqm, DeliveryLevel = space.DeliveryLevel };

    public void ProposeEmployee(Guid employeeId) => ProposedEmployeeId = employeeId;

    /// <summary>The CRM has the employee on the deal. A newer proposal stays open.</summary>
    public void ConfirmEmployee(Guid employeeId)
    {
        EmployeeId = employeeId;
        if (ProposedEmployeeId == employeeId) ProposedEmployeeId = null;
    }
}
