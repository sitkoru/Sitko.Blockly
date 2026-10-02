namespace Sitko.EditorJS.Blocks.Iframe;

public record IframeBlockOptions : ContentBlockOptions<IframeBlock>
{
    public override string ScriptUrl { get; set; } = "_content/Sitko.EditorJS.Blazor/js/iframe-block.js?v=1";
    public override string ClassName { get; set; } = "SitkoIframe";
}
