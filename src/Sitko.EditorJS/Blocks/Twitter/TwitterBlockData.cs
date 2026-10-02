using System.Text.Json.Serialization;

namespace Sitko.EditorJS.Blocks.Twitter;

public record TwitterBlockData : ContentBlockData
{
    [JsonPropertyName("tweetId")] public string TweetId { get; set; } = "";
    [JsonPropertyName("tweetAuthor")] public string TweetAuthor { get; set; } = "";
}
