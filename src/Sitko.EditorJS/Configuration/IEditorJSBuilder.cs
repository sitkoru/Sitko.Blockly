using Microsoft.Extensions.Configuration;
using Sitko.EditorJS.Blocks;

namespace Sitko.EditorJS.Configuration;

public interface IEditorJSBuilder
{
    IEditorJSBuilder AddBlock<TBlock, TBlockOptions>(Action<IConfiguration, TBlockOptions>? configure = null)
        where TBlock : ContentBlock where TBlockOptions : class, IContentBlockOptions<TBlock>;

    // Inline formatting tools (marker, underline, strikethrough, ...) never appear as a top-level
    // block, so they get a script/config entry without occupying a key in ContentBlocksRegistry.
    IEditorJSBuilder AddInlineTool<TTool, TToolOptions>(Action<IConfiguration, TToolOptions>? configure = null)
        where TTool : ContentBlock where TToolOptions : class, IContentBlockOptions<TTool>;
}
