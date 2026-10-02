namespace Sitko.EditorJS.Blocks.Files;

public record FilesBlockOptions<TData> : ContentBlockOptions<FilesBlock<TData>, FilesBlockConfig> where TData : class, new()
{
    public override string ScriptUrl { get; set; } = "_content/Sitko.EditorJS.Blazor/js/files-block.js?v=1";
    public override string ClassName { get; set; } = "SitkoFiles";
}
