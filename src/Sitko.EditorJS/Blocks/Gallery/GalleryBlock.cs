namespace Sitko.EditorJS.Blocks.Gallery;

[ContentBlock("gallery")]
public record GalleryBlock<TData> : ContentBlock<GalleryBlockData<TData>> where TData : class, new();
