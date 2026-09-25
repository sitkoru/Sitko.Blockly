using System.Text.Json;
using System.Text.Json.Serialization;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Blocks.Marker;
using Sitko.EditorJS.Data;

namespace Sitko.EditorJS.Tests;

[Collection("Json")]
public class EditorJSBuilderTests
{
    [Fact]
    public void AddInlineTool_DoesNotRegisterInContentBlocksRegistry()
    {
        ContentBlocksRegistry.Clear();
        var services = new ServiceCollection();

        services.AddEditorJS().AddInlineTool<MarkerBlock, MarkerBlockOptions>();

        ContentBlocksRegistry.TryGetKey(typeof(MarkerBlock), out _).Should().BeFalse();
        ContentBlocksRegistry.TryGetType("marker", out _).Should().BeFalse();
        services.Should().Contain(d => d.ServiceType == typeof(EditorJSTool));
    }

    [Fact]
    public void AddBlock_RegistersClientBlockAsEditorToolAndJsonType()
    {
        ContentBlocksRegistry.Clear();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddEditorJS().AddBlock<ClientCustomBlock, ClientCustomBlockOptions>((_, options) =>
            options.Config.Placeholder = "Write a note");

        using var provider = services.BuildServiceProvider();
        var tool = provider.GetServices<EditorJSTool>().Single();

        tool.Key.Should().Be("clientCustom");
        tool.ScriptUrl.Should().Be("https://example.test/client-custom.js");
        tool.ClassName.Should().Be("ClientCustomTool");
        tool.Config.Should().BeOfType<ClientCustomBlockConfig>().Which.Placeholder.Should().Be("Write a note");

        var json = """
                   {"time":1,"version":"test","blocks":[{"id":"custom1","type":"clientCustom","data":{"text":"from client"}}]}
                   """;
        var document = JsonSerializer.Deserialize<EditorJSData>(json)!;
        var block = document.Blocks.Should().ContainSingle().Which.Should().BeOfType<ClientCustomBlock>().Subject;
        block.Data.Text.Should().Be("from client");

        var roundTripped = JsonSerializer.Deserialize<EditorJSData>(JsonSerializer.Serialize(document))!;
        roundTripped.Blocks.Should().ContainSingle().Which.Should().BeOfType<ClientCustomBlock>()
            .Which.Data.Text.Should().Be("from client");
    }
}

[ContentBlock("clientCustom")]
public record ClientCustomBlock : ContentBlock<ClientCustomBlockData>;

public record ClientCustomBlockData : ContentBlockData
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = "";
}

public record ClientCustomBlockConfig : ContentBlockConfig
{
    public string Placeholder { get; set; } = "";
}

public record ClientCustomBlockOptions : ContentBlockOptions<ClientCustomBlock, ClientCustomBlockConfig>
{
    public override string ScriptUrl { get; set; } = "https://example.test/client-custom.js";
    public override string ClassName { get; set; } = "ClientCustomTool";
}
