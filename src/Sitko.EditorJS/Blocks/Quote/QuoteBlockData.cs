using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks.Quote;

public record QuoteBlockData : ContentBlockData
{
    [JsonPropertyName("text")] public string Text { get; set; } = "";
    [JsonPropertyName("caption")] public string? Caption { get; set; } = "";
    [JsonPropertyName("alignment")] public string Alignment { get; set; } = "";
    [JsonPropertyName("link")] public string? Link { get; set; }
    [JsonPropertyName("picture")] public QuotePicture? Picture { get; set; }
}

public record QuotePicture
{
    [JsonPropertyName("url")] public string Url { get; set; } = "";
    [JsonPropertyName("filename")] public string FileName { get; set; } = "";
    [JsonPropertyName("data")] public JsonElement? Data { get; set; }
}
