using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Sitko.EditorJS.Json;

namespace Sitko.EditorJS.Blocks;

[JsonConverter(typeof(ContentBlockConverter))]
public record ContentBlock
{
    [JsonPropertyName("id")] public required string Id { get; init; } = "";

    // EditorJS block tunes (e.g. alignment). Kept as raw JSON since this library doesn't model any
    // tune itself - this only has to survive a read/write round-trip without losing data.
    [JsonPropertyName("tunes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonObject? Tunes { get; init; }
}

public record ContentBlock<TData>
    : ContentBlock where TData : ContentBlockData, new()
{
    [JsonPropertyName("data")] public required TData Data { get; init; }
}
