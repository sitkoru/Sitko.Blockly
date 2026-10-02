namespace Sitko.EditorJS.Blocks.Files;

[ContentBlock("files")]
public record FilesBlock<TData> : ContentBlock<FilesBlockData<TData>> where TData : class, new();
