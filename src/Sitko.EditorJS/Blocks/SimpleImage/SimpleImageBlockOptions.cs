namespace Sitko.EditorJS.Blocks.SimpleImage;

public record SimpleImageBlockOptions : ContentBlockOptions<SimpleImageBlock>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/simple-image@1.6.0";
    public override string ClassName { get; set; } = "SimpleImage";
}
