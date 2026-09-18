namespace Sitko.EditorJS.Blocks.Table;

public record TableBlockOptions : ContentBlockOptions<TableBlock, TableBlockConfig>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/table@2.4.6";
    public override string ClassName { get; set; } = "Table";
}
