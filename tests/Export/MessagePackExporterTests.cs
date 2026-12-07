using ArturRios.Data.Export.Configuration;
using ArturRios.Data.Export.Exporters;
using ArturRios.Data.Tests.Export.TestSupport;
using MessagePack;

namespace ArturRios.Data.Tests.Export;

[Trait("Category", "Unit")]
public class MessagePackExporterTests
{
    [Fact]
    public async Task GivenRecords_WhenWritingMessagePack_ThenTheCollectionRoundTrips()
    {
        var input = new[] { new Widget { Id = 1, Name = "a", Price = 2.5m }, new Widget { Id = 2, Name = "b", Price = 3m } };
        var options = new MessagePackOptions();
        using var stream = new MemoryStream();

        var result = await new MessagePackExporter<Widget>(options).WriteAsync(input, stream, TestContext.Current.CancellationToken);
        Assert.True(result.Success);

        stream.Position = 0;
        var output = await MessagePackSerializer.DeserializeAsync<Widget[]>(stream, options.Effective, TestContext.Current.CancellationToken);
        Assert.Equal(input, output);
    }

    [Fact]
    public async Task GivenNoRecords_WhenWritingMessagePack_ThenAnEmptyCollectionRoundTrips()
    {
        var options = new MessagePackOptions();
        using var stream = new MemoryStream();
        await new MessagePackExporter<Widget>(options).WriteAsync([], stream, TestContext.Current.CancellationToken);

        stream.Position = 0;
        var output = await MessagePackSerializer.DeserializeAsync<Widget[]>(stream, options.Effective, TestContext.Current.CancellationToken);
        Assert.Empty(output);
    }
    [Fact]
    public async Task GivenRecordsThatAreNotAnArray_WhenWritingMessagePack_ThenTheCollectionRoundTrips()
    {
        var input = new List<Widget> { new() { Id = 1, Name = "a", Price = 2m } };
        using var stream = new MemoryStream();

        var result = await new MessagePackExporter<Widget>(new MessagePackOptions())
            .WriteAsync(input.Where(_ => true), stream, TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        var output = MessagePackSerializer.Deserialize<Widget[]>(stream.ToArray(), new MessagePackOptions().Effective,
            TestContext.Current.CancellationToken);
        Assert.Equal(input, output);
    }

    // The bytes MessagePack 3's contractless resolver wrote: a map of member names per record. Pinned so that a
    // MessagePack upgrade cannot change what existing exports look like, or what their readers have to accept.
    private const string ContractlessFormatRowBytes =
        "91DE0012A24964D0D6A44C6F6E67CF0000010000000000A44E616D65A668C3A96C6C6FA74D697373696E67C0A5507269" +
        "6365A9313233342E35363738A5526174696FCB400A000000000000A6416374697665C3A9437265617465644174D6FF6B" +
        "16B89DA955706461746564417492D6FF6B16B89DD1FF4CA3446179CE000B4A74A84475726174696F6ECF0000000C92A6" +
        "9C00A34B6579D92430663866616435622D643963622D343639662D613136352D373038363737323839353065A7576565" +
        "6B64617901A85175616E7469747907A75061796C6F6164C403010203A45461677392A161A162A6436F756E747381A178" +
        "01A657696467657483A2496401A44E616D65A161A55072696365A3322E35";

    [Fact]
    public async Task GivenEveryKindOfMember_WhenWritingMessagePackWithTheDefaultOptions_ThenTheBytesAreTheContractlessMapFormat()
    {
        using var stream = new MemoryStream();

        var result = await new MessagePackExporter<MessagePackFormatRow>(new MessagePackOptions())
            .WriteAsync([new MessagePackFormatRow()], stream, TestContext.Current.CancellationToken);

        Assert.True(result.Success);
        Assert.Equal(ContractlessFormatRowBytes, Convert.ToHexString(stream.ToArray()));
    }
}
