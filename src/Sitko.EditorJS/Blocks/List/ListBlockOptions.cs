namespace Sitko.EditorJS.Blocks.List;

public record ListBlockOptions : ContentBlockOptions<ListBlock, ListBlockConfig>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/list@2.0.9";
    public override string ClassName { get; set; } = "EditorjsList";
}
