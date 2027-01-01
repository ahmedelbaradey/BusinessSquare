using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Crm;
using Xunit;

namespace BusinessSquare.UnitTests.Domain;

public class LeadRuleTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 3, 9, 0, 0, TimeSpan.Zero);
    private static readonly Guid Omar = Guid.NewGuid(), Mona = Guid.NewGuid();

    [Fact]
    public void A_request_from_a_campaign_says_so() =>
        Assert.Equal((LeadSource.Website, LeadSource.Campaign), (Samples.Lead().Source, Samples.Lead("autumn").Source));

    [Fact]
    public void A_request_without_a_unit_keeps_the_space_that_is_wanted()
    {
        var lead = Samples.LeadWithoutUnit();
        Assert.Equal((null, null, null), (lead.UnitId, lead.UnitCode, lead.PropertyId));
        Assert.Equal(("New Cairo", 1200m, DeliveryLevel.CoreAndShell, 150), (lead.City, lead.AreaSqm, lead.DeliveryLevel, lead.TeamSize));
    }

    [Fact]
    public void An_employee_counts_once_the_CRM_confirms()
    {
        var lead = Samples.Lead();
        lead.ProposeEmployee(Omar);
        Assert.Equal((null, Omar), (lead.EmployeeId, lead.ProposedEmployeeId));
        lead.ConfirmEmployee(Omar);
        Assert.Equal((Omar, null), (lead.EmployeeId, lead.ProposedEmployeeId));
    }

    [Fact]
    public void A_newer_choice_survives_the_answer_to_an_older_one()
    {
        var lead = Samples.Lead();
        lead.ProposeEmployee(Mona);
        lead.ConfirmEmployee(Omar);
        Assert.Equal((Omar, Mona), (lead.EmployeeId, lead.ProposedEmployeeId));
    }

    [Fact]
    public void A_failed_delivery_waits_and_a_new_reason_to_send_starts_over()
    {
        var delivery = new LeadDelivery(Guid.NewGuid(), Now);
        delivery.Postpone(DeliveryProblem.Unavailable, Now.AddMinutes(1));
        delivery.Postpone(DeliveryProblem.NotConnected, Now.AddMinutes(5));
        Assert.Equal((2, DeliveryProblem.NotConnected, Now.AddMinutes(5)), (delivery.Attempts, delivery.Problem, delivery.NextTryAt));
        delivery.Wake(Now);
        Assert.Equal((0, Now), (delivery.Attempts, delivery.NextTryAt));
        delivery.Deliver("c", "d");
        delivery.Rest();
        Assert.Equal((DeliveryStatus.Delivered, null, null), (delivery.Status, delivery.Problem, delivery.NextTryAt));
    }

    [Fact]
    public void Only_a_person_can_end_the_wait_for_a_contact()
    {
        var delivery = new LeadDelivery(Guid.NewGuid(), Now);
        Refuses(LeadErrorCodes.NoContactToChoose, () => delivery.ChooseContact("by-phone", Now));
        delivery.AskForContact("by-phone", "by-email");
        delivery.Wake(Now);
        Assert.Null(delivery.NextTryAt);
        Refuses(LeadErrorCodes.NotOneOfTheContacts, () => delivery.ChooseContact("somebody", Now));
        delivery.ChooseContact("by-email", Now);
        Assert.Equal((DeliveryStatus.Waiting, "by-email", Now), (delivery.Status, delivery.ContactId, delivery.NextTryAt));
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 30)]
    [InlineData(2, 60)]
    [InlineData(50, 60)]
    public void Tries_are_spaced_out_up_to_the_last_setting(int failures, int seconds) =>
        Assert.Equal(TimeSpan.FromSeconds(seconds), new CrmOptions { RetryAfterSeconds = [10, 30, 60] }.WaitAfter(failures));

    private static void Refuses(string code, Action act) => Assert.Equal(code, Assert.Throws<BusinessRuleException>(act).Code);
}
