using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Sitko.EditorJS.Json;

namespace Sitko.EditorJS.Blocks;

[JsonConverter(typeof(ContentBlockConverter))]
public abstract record ContentBlock
{
    [JsonPropertyName("id")] public required string Id { get; init; } = "";

    [JsonPropertyName("tunes")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public JsonObject? Tunes { get; init; }
}

public record ContentBlock<TData>
    : ContentBlock where TData : ContentBlockData, new()
{
    [JsonPropertyName("data")] public required TData Data { get; init; }
}
