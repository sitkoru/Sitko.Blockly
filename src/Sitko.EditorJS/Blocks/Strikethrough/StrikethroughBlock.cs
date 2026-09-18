namespace Sitko.EditorJS.Blocks.Strikethrough;

[ContentBlock("strikethrough")]
public record StrikethroughBlock : ContentBlock;

public record StrikethroughBlockOptions : ContentBlockOptions<StrikethroughBlock>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@sotaproject/strikethrough@1.0.1";
    public override string ClassName { get; set; } = "Strikethrough";
}
