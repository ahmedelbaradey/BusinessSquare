using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>A visit to the unit a request is about: when, and who shows it. Another unit is another request, with a deal of its own.</summary>
public sealed class Viewing : AuditedEntity
{
    private Viewing() { }

    public Guid LeadId { get; private init; }

    /// <summary>Of the request. Decides who may see the viewing.</summary>
    public Guid OrganizationId { get; private init; }

    public DateTimeOffset StartsAt { get; private set; }
    public Guid EmployeeId { get; private set; }
    public ViewingStatus Status { get; private set; } = ViewingStatus.Confirmed;
    public ViewingOutcome? Outcome { get; private set; }

    public static Viewing Plan(Lead lead, DateTimeOffset startsAt, Guid employeeId, DateTimeOffset now)
    {
        if (lead.UnitId is null) throw new BusinessRuleException(ViewingErrorCodes.UnitNeeded);
        return new() { LeadId = lead.Id, OrganizationId = lead.OrganizationId, StartsAt = InTheFuture(startsAt, now), EmployeeId = employeeId };
    }

    public void Reschedule(DateTimeOffset startsAt, Guid employeeId, DateTimeOffset now)
    {
        MustBeOpen();
        (StartsAt, EmployeeId) = (InTheFuture(startsAt, now), employeeId);
    }

    /// <summary>The request went to someone else, and the visitor with it.</summary>
    public void HandOver(Guid employeeId)
    {
        MustBeOpen();
        EmployeeId = employeeId;
    }

    public void Cancel()
    {
        MustBeOpen();
        Status = ViewingStatus.Cancelled;
    }

    public void RecordOutcome(ViewingOutcome outcome, DateTimeOffset now)
    {
        MustBeOpen();
        if (StartsAt > now) throw new BusinessRuleException(ViewingErrorCodes.NotStarted);
        (Status, Outcome) = (ViewingStatus.Done, outcome);
    }

    private void MustBeOpen()
    {
        if (Status != ViewingStatus.Confirmed) throw new BusinessRuleException(ViewingErrorCodes.Closed);
    }

    private static DateTimeOffset InTheFuture(DateTimeOffset startsAt, DateTimeOffset now) =>
        startsAt > now ? startsAt.ToUniversalTime() : throw new BusinessRuleException(ViewingErrorCodes.NotInTheFuture);
}
