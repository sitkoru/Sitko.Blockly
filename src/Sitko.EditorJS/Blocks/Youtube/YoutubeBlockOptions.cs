namespace Sitko.EditorJS.Blocks.Youtube;

public record YoutubeBlockOptions : ContentBlockOptions<YoutubeBlock>
{
    public override string ScriptUrl { get; set; } = "_content/Sitko.EditorJS.Blazor/js/youtube-block.js?v=1";
    public override string ClassName { get; set; } = "SitkoYoutube";
}
