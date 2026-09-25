using System.Text.Json.Serialization;
using Sitko.EditorJS.Blocks;

namespace Sitko.Blockly.Demo.Client.EditorJS;

[ContentBlock("demoCustom")]
public record DemoCustomBlock : ContentBlock<DemoCustomBlockData>;

public record DemoCustomBlockData : ContentBlockData
{
    [JsonPropertyName("text")] public string Text { get; set; } = "";
}

public record DemoCustomBlockConfig : ContentBlockConfig
{
    public string Placeholder { get; set; } = "Enter custom block text";
}

public record DemoCustomBlockOptions : ContentBlockOptions<DemoCustomBlock, DemoCustomBlockConfig>
{
    public override string ScriptUrl { get; set; } = "/js/demo-custom-block.js";
    public override string ClassName { get; set; } = "DemoCustomBlockTool";
}
