using BusinessSquare.Modules.Leasing.Api.Controllers;
using BusinessSquare.Modules.Leasing.Api.Requests;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.CancelMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RecordMyViewingOutcome;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Commands.RescheduleMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.GetMyViewing;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Controllers;

public class MyViewingsControllerTests : ControllerTests<MyViewingsController>
{
    private static readonly DateTimeOffset Start = new(2027, 2, 1, 10, 0, 0, TimeSpan.FromHours(2));

    [Fact]
    public Task List() => Sends(new ListMyViewingsQuery(Samples.Day, Samples.Day), Permissions.Viewings.ManageOwn, x => x.List(new ListMyViewingsQuery(Samples.Day, Samples.Day)));

    [Fact]
    public Task Get() => Sends(new GetMyViewingQuery(Id), Permissions.Viewings.ManageOwn, x => x.Get(Id));

    [Fact]
    public Task Reschedule() => Sends(new RescheduleMyViewingCommand(Id, Start, Version), Permissions.Viewings.ManageOwn, x => x.Reschedule(Id, new RescheduleMyViewingRequest(Start, Version)));

    [Fact]
    public Task Cancel() => Sends(new CancelMyViewingCommand(Id, Version), Permissions.Viewings.ManageOwn, x => x.Cancel(Id, new CancelViewingRequest(Version)));

    [Fact]
    public Task RecordOutcome() => Sends(new RecordMyViewingOutcomeCommand(Id, ViewingOutcome.Interested, Version), Permissions.Viewings.ManageOwn, x => x.RecordOutcome(Id, new RecordViewingOutcomeRequest(ViewingOutcome.Interested, Version)));
}
