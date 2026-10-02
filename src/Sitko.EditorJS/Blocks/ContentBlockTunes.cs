using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks;

public record ContentBlockTunes
{
    [JsonPropertyName("visibility")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public VisibilityTune? Visibility { get; set; }

    [JsonExtensionData] public Dictionary<string, JsonElement> Additional { get; set; } = [];
}

public record VisibilityTune
{
    [JsonPropertyName("visible")] public bool Visible { get; set; } = true;
}
