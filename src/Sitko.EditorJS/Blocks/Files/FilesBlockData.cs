using System.Text.Json.Serialization;
using Sitko.EditorJS.Data;

namespace Sitko.EditorJS.Blocks.Files;

public record FilesBlockData<TData> : ContentBlockData where TData : class, new()
{
    [JsonPropertyName("files")] public ImageBlockDataFile<TData>[] Files { get; set; } = [];
}
