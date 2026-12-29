using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.PlanViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewings;
using BusinessSquare.Modules.Leasing.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class ViewingValidatorTests
{
    private static readonly Guid Id = Guid.NewGuid();
    private static readonly DateTimeOffset Start = new(2027, 2, 1, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ListViewingsQueryValidator_wants_a_period_of_at_most_a_month()
    {
        var (validator, first) = (new ListViewingsQueryValidator(), new DateOnly(2027, 1, 1));
        Check.Accepts(validator, new ListViewingsQuery(first, first));
        Check.Accepts(validator, new ListViewingsQuery(first, first.AddDays(30)));
        Check.Refuses(validator, new ListViewingsQuery(first, first.AddDays(31)), "To");
        Check.Refuses(validator, new ListViewingsQuery(first, first.AddDays(-1)), "To");
        Check.Refuses(validator, new ListViewingsQuery(DateOnly.MaxValue, DateOnly.MaxValue), "To");
        Check.Refuses(validator, new ListViewingsQuery(default, default), "From", "To");
    }

    [Fact]
    public void ListMyViewingsQueryValidator_wants_a_period_of_at_most_a_month()
    {
        var (validator, first) = (new ListMyViewingsQueryValidator(), new DateOnly(2027, 1, 1));
        Check.Accepts(validator, new ListMyViewingsQuery(first, first));
        Check.Accepts(validator, new ListMyViewingsQuery(first, first.AddDays(30)));
        Check.Refuses(validator, new ListMyViewingsQuery(first, first.AddDays(31)), "To");
        Check.Refuses(validator, new ListMyViewingsQuery(first, first.AddDays(-1)), "To");
        Check.Refuses(validator, new ListMyViewingsQuery(DateOnly.MaxValue, DateOnly.MaxValue), "To");
        Check.Refuses(validator, new ListMyViewingsQuery(default, default), "From", "To");
    }

    [Fact]
    public void PlanViewingCommandValidator_needs_a_time_and_an_employee()
    {
        Check.Accepts(new PlanViewingCommandValidator(), new PlanViewingCommand(Id, Start, Id));
        Check.Refuses(new PlanViewingCommandValidator(), new PlanViewingCommand(Id, default, Guid.Empty), "StartsAt", "EmployeeId");
    }

    [Fact]
    public void PlanMyViewingCommandValidator_needs_a_time()
    {
        Check.Accepts(new PlanMyViewingCommandValidator(), new PlanMyViewingCommand(Id, Start));
        Check.Refuses(new PlanMyViewingCommandValidator(), new PlanMyViewingCommand(Id, default), "StartsAt");
    }

    [Fact]
    public void RescheduleViewingCommandValidator_needs_a_time_and_an_employee()
    {
        Check.Accepts(new RescheduleViewingCommandValidator(), new RescheduleViewingCommand(Id, Start, Id, 1));
        Check.Refuses(new RescheduleViewingCommandValidator(), new RescheduleViewingCommand(Id, default, Guid.Empty, 1), "StartsAt", "EmployeeId");
    }

    [Fact]
    public void RescheduleMyViewingCommandValidator_needs_a_time()
    {
        Check.Accepts(new RescheduleMyViewingCommandValidator(), new RescheduleMyViewingCommand(Id, Start, 1));
        Check.Refuses(new RescheduleMyViewingCommandValidator(), new RescheduleMyViewingCommand(Id, default, 1), "StartsAt");
    }

    [Fact]
    public void RecordViewingOutcomeCommandValidator_needs_a_known_outcome()
    {
        Check.Accepts(new RecordViewingOutcomeCommandValidator(), new RecordViewingOutcomeCommand(Id, ViewingOutcome.Interested, 1));
        Check.Refuses(new RecordViewingOutcomeCommandValidator(), new RecordViewingOutcomeCommand(Id, (ViewingOutcome)9, 1), "Outcome");
    }

    [Fact]
    public void RecordMyViewingOutcomeCommandValidator_needs_a_known_outcome()
    {
        Check.Accepts(new RecordMyViewingOutcomeCommandValidator(), new RecordMyViewingOutcomeCommand(Id, ViewingOutcome.DidNotAttend, 1));
        Check.Refuses(new RecordMyViewingOutcomeCommandValidator(), new RecordMyViewingOutcomeCommand(Id, (ViewingOutcome)9, 1), "Outcome");
    }
}
