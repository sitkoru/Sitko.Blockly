namespace Sitko.EditorJS.Blocks.Cut;

public record CutBlockOptions : ContentBlockOptions<CutBlock>
{
    public override string ScriptUrl { get; set; } = "_content/Sitko.EditorJS.Blazor/js/cut-block.js?v=1";
    public override string ClassName { get; set; } = "SitkoCut";
}
