using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

public class ViewingRuleTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 3, 9, 0, 0, TimeSpan.Zero), Later = Now.AddDays(1);
    private static readonly Guid Omar = Guid.NewGuid(), Mona = Guid.NewGuid();

    [Fact]
    public void A_viewing_is_confirmed_and_belongs_where_its_request_does()
    {
        var lead = Samples.Lead();
        var viewing = Viewing.Plan(lead, new DateTimeOffset(2027, 1, 4, 10, 0, 0, TimeSpan.FromHours(2)), Omar, Now);
        Assert.Equal((lead.Id, lead.OrganizationId, Omar, ViewingStatus.Confirmed, null), (viewing.LeadId, viewing.OrganizationId, viewing.EmployeeId, viewing.Status, viewing.Outcome));
        Assert.Equal((8, TimeSpan.Zero), (viewing.StartsAt.Hour, viewing.StartsAt.Offset));
    }

    [Fact]
    public void Nobody_can_be_invited_to_the_past()
    {
        Refuses(ViewingErrorCodes.NotInTheFuture, () => Viewing.Plan(Samples.Lead(), Now, Omar, Now));
        Refuses(ViewingErrorCodes.NotInTheFuture, () => Planned().Reschedule(Now.AddMinutes(-1), Omar, Now));
    }

    [Fact]
    public void There_is_nothing_to_view_without_a_unit() =>
        Refuses(ViewingErrorCodes.UnitNeeded, () => Viewing.Plan(Samples.LeadWithoutUnit(), Later, Omar, Now));

    [Fact]
    public void The_time_and_the_person_can_change()
    {
        var viewing = Planned();
        viewing.Reschedule(Later.AddHours(2), Mona, Now);
        Assert.Equal((Later.AddHours(2), Mona), (viewing.StartsAt, viewing.EmployeeId));
        viewing.HandOver(Omar);
        Assert.Equal((Later.AddHours(2), Omar), (viewing.StartsAt, viewing.EmployeeId));
    }

    [Fact]
    public void A_missed_viewing_can_get_a_new_time()
    {
        var viewing = Planned();
        viewing.Reschedule(Later.AddDays(7), Omar, Later.AddDays(1));
        Assert.Equal((Later.AddDays(7), ViewingStatus.Confirmed), (viewing.StartsAt, viewing.Status));
    }

    [Fact]
    public void There_is_an_outcome_only_once_it_has_begun()
    {
        var viewing = Planned();
        Refuses(ViewingErrorCodes.NotStarted, () => viewing.RecordOutcome(ViewingOutcome.Interested, Later.AddSeconds(-1)));
        viewing.RecordOutcome(ViewingOutcome.DidNotAttend, Later);
        Assert.Equal((ViewingStatus.Done, ViewingOutcome.DidNotAttend), (viewing.Status, viewing.Outcome));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void What_is_over_stays_as_it_is(bool cancelled)
    {
        var viewing = Planned();
        if (cancelled) viewing.Cancel();
        else viewing.RecordOutcome(ViewingOutcome.Interested, Later);
        Refuses(ViewingErrorCodes.Closed, viewing.Cancel);
        Refuses(ViewingErrorCodes.Closed, () => viewing.HandOver(Mona));
        Refuses(ViewingErrorCodes.Closed, () => viewing.Reschedule(Later, Mona, Now));
        Refuses(ViewingErrorCodes.Closed, () => viewing.RecordOutcome(ViewingOutcome.NotSuitable, Later));
    }

    [Fact]
    public void A_report_waits_until_everything_was_sent()
    {
        var delivery = new LeadDelivery(Guid.NewGuid(), Now);
        delivery.Rest();
        delivery.ReportViewings(Now);
        Assert.Equal((true, Now), (delivery.HasViewingsToReport, delivery.NextTryAt));
        delivery.Postpone(DeliveryProblem.Unavailable, Later);
        Assert.True(delivery.HasViewingsToReport);
        delivery.Rest();
        Assert.Equal((false, null), (delivery.HasViewingsToReport, delivery.NextTryAt));
    }

    private static Viewing Planned() => Viewing.Plan(Samples.Lead(), Later, Omar, Now);
    private static void Refuses(string code, Action act) => Assert.Equal(code, Assert.Throws<BusinessRuleException>(act).Code);
}
