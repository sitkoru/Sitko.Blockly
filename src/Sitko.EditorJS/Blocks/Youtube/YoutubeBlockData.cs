using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks.Youtube;

public record YoutubeBlockData : ContentBlockData
{
    [JsonPropertyName("youtubeId")] public string YoutubeId { get; set; } = "";
}
