namespace Sitko.EditorJS.Blocks.Twitch;

public record TwitchBlockOptions : ContentBlockOptions<TwitchBlock>
{
    public override string ScriptUrl { get; set; } = "_content/Sitko.EditorJS.Blazor/js/twitch-block.js?v=1";
    public override string ClassName { get; set; } = "SitkoTwitch";
}
