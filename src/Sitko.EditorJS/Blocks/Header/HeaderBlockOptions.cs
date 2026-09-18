namespace Sitko.EditorJS.Blocks.Header;

public record HeaderBlockOptions : ContentBlockOptions<HeaderBlock, HeaderBlockConfig>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/header@2.8.9";
    public override string ClassName { get; set; } = "Header";
}
