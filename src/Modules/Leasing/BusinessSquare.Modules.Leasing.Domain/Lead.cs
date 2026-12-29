using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>
/// A visitor's request to see a unit. Kept here before anything is sent to the CRM, so an outage there never loses one (R06).
/// Whom it is assigned to counts once the CRM has confirmed it (R37); until then it is only proposed.
/// </summary>
public sealed class Lead : AuditedEntity
{
    private Lead() { }

    /// <summary>Of the unit. Decides who may see the request.</summary>
    public Guid OrganizationId { get; private init; }

    /// <summary>Chosen by the form, so that sending the same form twice makes one request.</summary>
    public Guid SubmissionId { get; private init; }

    /// <summary>What the visitor is told, to mention when they call.</summary>
    public string Reference { get; private init; } = "";

    public string Name { get; private init; } = "";
    public string Phone { get; private init; } = "";
    public string? Email { get; private init; }
    public string? Company { get; private init; }

    public Guid UnitId { get; private init; }
    public string UnitCode { get; private init; } = "";
    public Guid PropertyId { get; private init; }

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

    public static Lead Create(Guid submissionId, string reference, RequestedUnit unit, Visitor visitor, ViewingWishes wishes, LeadOrigin origin) => new()
    {
        SubmissionId = submissionId, Reference = reference,
        UnitId = unit.UnitId, UnitCode = unit.Code, PropertyId = unit.PropertyId, OrganizationId = unit.OrganizationId,
        Name = visitor.Name, Phone = visitor.Phone, Email = visitor.Email, Company = visitor.Company,
        ContactBy = wishes.ContactBy, TeamSize = wishes.TeamSize, MoveInDate = wishes.MoveInDate, Notes = wishes.Notes,
        Source = origin.UtmCampaign is null ? LeadSource.Website : LeadSource.Campaign,
        Language = origin.Language, Page = origin.Page, UtmSource = origin.UtmSource, UtmMedium = origin.UtmMedium, UtmCampaign = origin.UtmCampaign
    };

    public void ProposeEmployee(Guid employeeId) => ProposedEmployeeId = employeeId;

    /// <summary>The CRM has the employee on the deal. A newer proposal stays open.</summary>
    public void ConfirmEmployee(Guid employeeId)
    {
        EmployeeId = employeeId;
        if (ProposedEmployeeId == employeeId) ProposedEmployeeId = null;
    }
}
