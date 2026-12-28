using BusinessSquare.Modules.Organizations.Application.Abstractions;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Dtos;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.GetOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;
using BusinessSquare.Modules.Organizations.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class OrganizationHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly OrganizationDto Organization = new(Id, "BS", "شركة", "Company", default, null, null, null, true, 1);
    private readonly IOrganizationReader _reader = Substitute.For<IOrganizationReader>();
    private readonly IOrganizationWriter _writer = Substitute.For<IOrganizationWriter>();

    [Fact]
    public async Task ListOrganizationsQueryHandler_returns_the_page()
    {
        var (query, page) = (new ListOrganizationsQuery(), Samples.Page(Organization));
        _reader.ListAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListOrganizationsQueryHandler(_reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task GetOrganizationQueryHandler_returns_the_organization()
    {
        _reader.GetAsync(Id, Ct).Returns(Organization);
        Assert.Same(Organization, (await new GetOrganizationQueryHandler(_reader).Handle(new GetOrganizationQuery(Id), Ct)).Data);
    }

    [Fact]
    public async Task CreateOrganizationCommandHandler_answers_with_the_new_id()
    {
        var command = new CreateOrganizationCommand("BS", "شركة", "Company", null, null, null);
        _writer.CreateAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new CreateOrganizationCommandHandler(_writer).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdateOrganizationCommandHandler_saves_the_changes()
    {
        var command = new UpdateOrganizationCommand(Id, "شركة", "Company", null, null, true, 1);
        Answer.IsDone(await new UpdateOrganizationCommandHandler(_writer).Handle(command, Ct));
        await _writer.Received(1).UpdateAsync(command, Ct);
    }
}
