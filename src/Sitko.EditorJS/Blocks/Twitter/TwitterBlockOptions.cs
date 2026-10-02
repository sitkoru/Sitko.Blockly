namespace Sitko.EditorJS.Blocks.Twitter;

public record TwitterBlockOptions : ContentBlockOptions<TwitterBlock>
{
    public override string ScriptUrl { get; set; } = "_content/Sitko.EditorJS.Blazor/js/twitter-block.js?v=1";
    public override string ClassName { get; set; } = "SitkoTwitter";
}
