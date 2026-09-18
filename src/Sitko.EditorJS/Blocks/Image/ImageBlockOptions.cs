namespace Sitko.EditorJS.Blocks.Image;

public record ImageBlockOptions<TData> : ContentBlockOptions<ImageBlock<TData>, ImageBlockConfig>
    where TData : class, new()
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/image@2.10.3";
    public override string ClassName { get; set; } = "ImageTool";
}
