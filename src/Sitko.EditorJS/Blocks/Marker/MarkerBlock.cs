namespace Sitko.EditorJS.Blocks.Marker;

[ContentBlock("marker")]
public record MarkerBlock : ContentBlock;

public record MarkerBlockOptions : ContentBlockOptions<MarkerBlock>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/marker@1.4.0";
    public override string ClassName { get; set; } = "Marker";
}
