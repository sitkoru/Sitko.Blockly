using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks.Iframe;

public record IframeBlockData : ContentBlockData
{
    [JsonPropertyName("src")] public string Src { get; set; } = "";
}
