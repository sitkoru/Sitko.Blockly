using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks.Cut;

public record CutBlockData : ContentBlockData
{
    [JsonPropertyName("buttonText")] public string ButtonText { get; set; } = "Read more...";
}
