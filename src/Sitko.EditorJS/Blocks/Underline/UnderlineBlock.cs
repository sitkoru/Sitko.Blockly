namespace Sitko.EditorJS.Blocks.Underline;

[ContentBlock("underline")]
public record UnderlineBlock : ContentBlock;

public record UnderlineBlockOptions : ContentBlockOptions<UnderlineBlock>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/underline@1.2.1";
    public override string ClassName { get; set; } = "Underline";
}
