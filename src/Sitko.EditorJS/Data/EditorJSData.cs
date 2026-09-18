using System.Text.Json.Serialization;
using Sitko.EditorJS.Blocks;

namespace Sitko.EditorJS.Data;

public record EditorJSData
{
    [JsonPropertyName("time")] public long Time { get; set; }
    [JsonPropertyName("version")] public string Version { get; set; } = "unknown";
    [JsonPropertyName("blocks")] public List<ContentBlock> Blocks { get; set; } = [];
}
