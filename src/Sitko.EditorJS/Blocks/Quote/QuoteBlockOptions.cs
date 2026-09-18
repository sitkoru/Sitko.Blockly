namespace Sitko.EditorJS.Blocks.Quote;

public record QuoteBlockOptions : ContentBlockOptions<QuoteBlock, QuoteBlockConfig>
{
    public override string ScriptUrl { get; set; } = "https://cdn.jsdelivr.net/npm/@editorjs/quote@2.7.6";
    public override string ClassName { get; set; } = "Quote";
}
