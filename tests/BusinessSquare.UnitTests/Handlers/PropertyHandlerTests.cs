using BusinessSquare.Modules.Properties.Application.Abstractions;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.DeleteProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Dtos;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.GetProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListPropertyNames;
using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class PropertyHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly IPropertyReader _reader = Substitute.For<IPropertyReader>();
    private readonly IPropertyWriter _writer = Substitute.For<IPropertyWriter>();

    [Fact]
    public async Task ListPropertiesQueryHandler_returns_the_page()
    {
        var query = new ListPropertiesQuery();
        var page = Samples.Page(new PropertyListItemDto(Id, "NC-90", "برج", "Tower", OtherId, "Cairo", "New Cairo", true, 1));
        _reader.ListAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListPropertiesQueryHandler(_reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task ListPropertyNamesQueryHandler_returns_the_page()
    {
        var (query, page) = (new ListPropertyNamesQuery(), Samples.Page(new PropertyNameDto(Id, "NC-90", "برج", "Tower", OtherId)));
        _reader.ListNamesAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListPropertyNamesQueryHandler(_reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task GetPropertyQueryHandler_adds_the_operators_name()
    {
        var organizations = Substitute.For<IOrganizationDirectory>();
        var name = new LocalizedName("شركة", "Company");
        _reader.GetAsync(Id, Ct).Returns(new PropertyDto(
            Id, "NC-90", "برج", "Tower", null, null, OtherId, null, "Cairo", "New Cairo", "أ", "A", null, null, true, [], default, null, 1));
        organizations.GetNamesAsync(Arg.Is<IReadOnlyCollection<Guid>>(x => x.Single() == OtherId), Ct).Returns(new Dictionary<Guid, LocalizedName> { [OtherId] = name });
        Assert.Equal(name, (await new GetPropertyQueryHandler(_reader, organizations).Handle(new GetPropertyQuery(Id), Ct)).Data!.OperatorName);
    }

    [Fact]
    public async Task CreatePropertyCommandHandler_answers_with_the_new_id()
    {
        var command = new CreatePropertyCommand(OtherId, "NC-90", Samples.Property);
        _writer.CreateAsync(command, Ct).Returns(Id);
        Answer.IsCreated(Id, await new CreatePropertyCommandHandler(_writer).Handle(command, Ct));
    }

    [Fact]
    public async Task UpdatePropertyCommandHandler_saves_the_changes()
    {
        var command = new UpdatePropertyCommand(Id, Samples.Property, true, 1);
        Answer.IsDone(await new UpdatePropertyCommandHandler(_writer).Handle(command, Ct));
        await _writer.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task DeletePropertyCommandHandler_deletes_the_property()
    {
        Answer.IsDone(await new DeletePropertyCommandHandler(_writer).Handle(new DeletePropertyCommand(Id), Ct));
        await _writer.Received(1).DeleteAsync(Id, Ct);
    }
}
