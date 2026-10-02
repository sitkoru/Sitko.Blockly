using System.Text.Json;
using FluentAssertions;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.SimpleImage;
using Sitko.EditorJS.Data;

namespace Sitko.EditorJS.Tests;

[CollectionDefinition("Json", DisableParallelization = true)]
public class JsonCollection;

[Collection("Json")]
public class JsonTests
{
    [Fact]
    public void Deserialize()
    {
        ContentBlocksRegistry.Clear();
        var json = """
                   {
                     "time": 1712168519971,
                     "blocks": [
                       {
                         "id": "oJJ-PIRzzz",
                         "type": "paragraph",
                         "data": {
                           "text": "Вау, тут можно писать<br>"
                         }
                       },
                       {
                         "id": "zuU72THimY",
                         "type": "simpleImage",
                         "data": {
                           "url": "https://example.com/image.jpg",
                           "caption": "И КАРТИНКИ<br>",
                           "withBorder": false,
                           "withBackground": false,
                           "stretched": true
                         }
                       },
                       {
                         "id": "Hgq37g4Gh_",
                         "type": "paragraph",
                         "data": {
                           "text": "OMG"
                         },
                         "tunes": {
                           "alignment": {
                             "alignment": "center"
                           }
                         }
                       },
                       {
                         "id": "unknown1",
                         "type": "someFutureBlock",
                         "data": {
                           "anything": "goes here"
                         }
                       }
                     ],
                     "version": "2.29.1"
                   }
                   """;

        ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();
        ContentBlocksRegistry.Register<SimpleImageBlock, SimpleImageBlockOptions>();
        var data = JsonSerializer.Deserialize<EditorJSData>(json);
        data.Should().NotBeNull();
        data!.Time.Should().Be(1712168519971);
        data.Version.Should().Be("2.29.1");
        data.Blocks.Should().HaveCount(4);

        var textBlock = data.Blocks.OfType<ParagraphBlock>().FirstOrDefault(b => b.Id == "oJJ-PIRzzz");
        textBlock.Should().NotBeNull();
        textBlock!.Data.Text.Should().Be("Вау, тут можно писать<br>");

        var imageBlock = data.Blocks.OfType<SimpleImageBlock>().FirstOrDefault(b => b.Id == "zuU72THimY");
        imageBlock.Should().NotBeNull();
        imageBlock!.Data.Stretched.Should().BeTrue();

        var tunedBlock = data.Blocks.OfType<ParagraphBlock>().FirstOrDefault(b => b.Id == "Hgq37g4Gh_");
        tunedBlock.Should().NotBeNull();
        tunedBlock!.Tunes.Should().NotBeNull();
        tunedBlock.Tunes!.Additional["alignment"].GetProperty("alignment").GetString().Should().Be("center");

        var unknownBlock = data.Blocks.OfType<UnknownBlock>().FirstOrDefault(b => b.Id == "unknown1");
        unknownBlock.Should().NotBeNull();
        unknownBlock!.Raw["type"]!.GetValue<string>().Should().Be("someFutureBlock");

        var roundTripped = JsonSerializer.Deserialize<EditorJSData>(JsonSerializer.Serialize(data));
        var roundTrippedUnknown = roundTripped!.Blocks.OfType<UnknownBlock>().First();
        roundTrippedUnknown.Raw.ToJsonString().Should().Be(unknownBlock.Raw.ToJsonString());
    }

    [Fact]
    public void Serialize()
    {
        ContentBlocksRegistry.Clear();
        ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();
        ContentBlocksRegistry.Register<SimpleImageBlock, SimpleImageBlockOptions>();
        var data = new EditorJSData
        {
            Time = 1,
            Version = "something",
            Blocks =
            [
                new ParagraphBlock { Id = "foo", Data = new ParagraphBlockData { Text = "some text" } },
                new SimpleImageBlock { Id = "bar", Data = new SimpleImageBlockData { Url = "some url" } }
            ]
        };

        var json = JsonSerializer.Serialize(data);
        json.Should().Contain("\"type\":\"paragraph\"").And.Contain("\"type\":\"simpleImage\"");
        var data2 = JsonSerializer.Deserialize<EditorJSData>(json);
        data2.Should().BeEquivalentTo(data);
    }

    [Fact]
    public void Tunes_RoundTripPreservesVisibilityAndOtherPlugins()
    {
        ContentBlocksRegistry.Clear();
        ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();
        const string json = """
                            {"time":1,"version":"1","blocks":[{"id":"one","type":"paragraph","data":{"text":"test"},"tunes":{"visibility":{"visible":false},"alignment":{"alignment":"center"}}}]}
                            """;

        var document = JsonSerializer.Deserialize<EditorJSData>(json)!;
        var block = Assert.IsType<ParagraphBlock>(document.Blocks.Single());
        Assert.False(block.Tunes!.Visibility!.Visible);
        Assert.Equal("center", block.Tunes.Additional["alignment"].GetProperty("alignment").GetString());

        var saved = JsonSerializer.Deserialize<EditorJSData>(JsonSerializer.Serialize(document))!;
        var savedBlock = Assert.IsType<ParagraphBlock>(saved.Blocks.Single());
        Assert.False(savedBlock.Tunes!.Visibility!.Visible);
        Assert.Equal("center", savedBlock.Tunes.Additional["alignment"].GetProperty("alignment").GetString());
    }

    [Fact]
    public void ListBlock_RoundTrip_PreservesMeta()
    {
        ContentBlocksRegistry.Clear();
        ContentBlocksRegistry.Register<ListBlock, ListBlockOptions>();
        var json = """
                   {
                     "time": 1,
                     "version": "1",
                     "blocks": [
                       {
                         "id": "list1",
                         "type": "list",
                         "data": {
                           "style": "ordered",
                           "meta": { "start": 5, "counterType": "upper-roman" },
                           "items": [ { "content": "one", "meta": {}, "items": [] } ]
                         }
                       }
                     ]
                   }
                   """;

        var data = JsonSerializer.Deserialize<EditorJSData>(json);
        var listBlock = data!.Blocks.OfType<ListBlock>().Single();
        listBlock.Data.Meta.Start.Should().Be(5);
        listBlock.Data.Meta.CounterType.Should().Be("upper-roman");

        var roundTripped = JsonSerializer.Deserialize<EditorJSData>(JsonSerializer.Serialize(data));
        var roundTrippedList = roundTripped!.Blocks.OfType<ListBlock>().Single();
        roundTrippedList.Data.Meta.Should().Be(listBlock.Data.Meta);
    }

    [Theory]
    [InlineData("""{"id": "1", "type": 42, "data": {}}""")]
    [InlineData("""{"id": "1", "type": {"nested": true}, "data": {}}""")]
    [InlineData("""{"id": "1", "data": {}}""")]
    public void Deserialize_NonStringOrMissingType_ReturnsUnknownBlockInsteadOfThrowing(string blockJson)
    {
        ContentBlocksRegistry.Clear();
        var json = $$"""{"time": 1, "version": "1", "blocks": [{{blockJson}}]}""";

        var deserialize = () => JsonSerializer.Deserialize<EditorJSData>(json);

        deserialize.Should().NotThrow();
        deserialize().Should().NotBeNull();
        deserialize()!.Blocks.Should().ContainSingle().Which.Should().BeOfType<UnknownBlock>();
    }
}
