namespace Sitko.EditorJS.Blocks.Gallery;

public record GalleryBlockOptions<TData> : ContentBlockOptions<GalleryBlock<TData>, GalleryBlockConfig>
    where TData : class, new()
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/editorjs-gallery@1.0.12";
    public override string ClassName { get; set; } = "ImageGallery";
}
