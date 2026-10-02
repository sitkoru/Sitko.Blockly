using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks.Twitch;

public record TwitchBlockData : ContentBlockData
{
    [JsonPropertyName("videoId")] public string? VideoId { get; set; }
    [JsonPropertyName("channelId")] public string? ChannelId { get; set; }
    [JsonPropertyName("collectionId")] public string? CollectionId { get; set; }
}
