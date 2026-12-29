using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewings;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class ViewingsControllerTests : ControllerTests<ViewingsController>
{
    private static readonly DateTimeOffset Start = new(2027, 2, 1, 10, 0, 0, TimeSpan.FromHours(2));

    [Fact]
    public Task List() => Sends(new ListViewingsQuery(Samples.Day, Samples.Day), Permissions.Viewings.View, x => x.List(new ListViewingsQuery(Samples.Day, Samples.Day)));

    [Fact]
    public Task Get() => Sends(new GetViewingQuery(Id), Permissions.Viewings.View, x => x.Get(Id));

    [Fact]
    public Task Reschedule() => Sends(new RescheduleViewingCommand(Id, Start, OtherId, Version), Permissions.Viewings.Manage, x => x.Reschedule(Id, new RescheduleViewingRequest(Start, OtherId, Version)));

    [Fact]
    public Task Cancel() => Sends(new CancelViewingCommand(Id, Version), Permissions.Viewings.Manage, x => x.Cancel(Id, new CancelViewingRequest(Version)));

    [Fact]
    public Task RecordOutcome() => Sends(new RecordViewingOutcomeCommand(Id, ViewingOutcome.NotSuitable, Version), Permissions.Viewings.Manage, x => x.RecordOutcome(Id, new RecordViewingOutcomeRequest(ViewingOutcome.NotSuitable, Version)));
}
