using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.DeleteUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Queries.DownloadUnitMedia;
using BusinessSquare.Modules.Inventory.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class UnitMediaHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0], Pdf = "%PDF-1.7 plan"u8.ToArray(), Script = "<script></script>"u8.ToArray();
    private readonly IUnitMediaWriter _writer = Substitute.For<IUnitMediaWriter>();

    public static TheoryData<UnitMediaKind, byte[], string?> Files => new()
    {
        { UnitMediaKind.Image, Png, "image/png" },
        { UnitMediaKind.FloorPlan, Png, "image/png" },
        { UnitMediaKind.FloorPlan, Pdf, "application/pdf" },
        { UnitMediaKind.Image, Pdf, null },
        { UnitMediaKind.Image, Script, null },
        { UnitMediaKind.FloorPlan, Script, null }
    };

    [Theory, MemberData(nameof(Files))]
    public async Task UploadUnitMediaCommandHandler_judges_a_file_by_its_content(UnitMediaKind kind, byte[] bytes, string? contentType)
    {
        var command = new UploadUnitMediaCommand(Id, kind, "photo.png", new MemoryStream(bytes));
        var handler = new UploadUnitMediaCommandHandler(_writer);
        if (contentType is null)
        {
            Assert.Equal("unit.unsupported_file", (await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(command, Ct))).Code);
            return;
        }
        _writer.AddAsync(command, contentType, Ct).Returns(OtherId);
        Answer.IsCreated(OtherId, await handler.Handle(command, Ct));
    }

    [Fact]
    public async Task DownloadUnitMediaQueryHandler_opens_the_file()
    {
        var (reader, content) = (Substitute.For<IUnitMediaReader>(), new MediaContent(Stream.Null, "image/png", "photo.png"));
        reader.OpenAsync(Id, OtherId, Ct).Returns(content);
        Assert.Same(content, (await new DownloadUnitMediaQueryHandler(reader).Handle(new DownloadUnitMediaQuery(Id, OtherId), Ct)).Data);
    }

    [Fact]
    public async Task DeleteUnitMediaCommandHandler_deletes_the_file()
    {
        Answer.IsDone(await new DeleteUnitMediaCommandHandler(_writer).Handle(new DeleteUnitMediaCommand(Id, OtherId), Ct));
        await _writer.Received(1).DeleteAsync(Id, OtherId, Ct);
    }
}
