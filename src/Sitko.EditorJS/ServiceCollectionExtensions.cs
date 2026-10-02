using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Sitko.EditorJS.Blocks.Header;
using Sitko.EditorJS.Blocks.Image;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.Blocks.Cut;
using Sitko.EditorJS.Blocks.Files;
using Sitko.EditorJS.Blocks.Iframe;
using Sitko.EditorJS.Blocks.Youtube;
using Sitko.EditorJS.Blocks.Twitter;
using Sitko.EditorJS.Blocks.Twitch;
using Sitko.EditorJS.Blocks.Marker;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.Blocks.SimpleImage;
using Sitko.EditorJS.Blocks.Strikethrough;
using Sitko.EditorJS.Blocks.Table;
using Sitko.EditorJS.Blocks.Underline;
using Sitko.EditorJS.Configuration;

[assembly: InternalsVisibleTo("Sitko.EditorJS.Tests")]
namespace Sitko.EditorJS;

public static class ServiceCollectionExtensions
{
    public static IEditorJSBuilder AddEditorJS(this IServiceCollection serviceCollection)
    {
        var builder = new EditorJSBuilder(serviceCollection);
        return builder;
    }

    public static IEditorJSBuilder AddDefaultBlocks<TImageData>(this IEditorJSBuilder builder)
        where TImageData : class, new() =>
         builder.AddInlineTool<StrikethroughBlock, StrikethroughBlockOptions>()
            .AddInlineTool<MarkerBlock, MarkerBlockOptions>()
            .AddInlineTool<UnderlineBlock, UnderlineBlockOptions>()
            .AddBlock<QuoteBlock, QuoteBlockOptions>()
            .AddBlock<TableBlock, TableBlockOptions>()
            .AddBlock<ListBlock, ListBlockOptions>()
            .AddBlock<ParagraphBlock, ParagraphBlockOptions>()
            .AddBlock<HeaderBlock, HeaderBlockOptions>()
            .AddBlock<SimpleImageBlock, SimpleImageBlockOptions>()
            .AddGalleryBlock<TImageData>()
            .AddImageBlock<TImageData>()
            .AddBlock<CutBlock, CutBlockOptions>()
            .AddBlock<FilesBlock<TImageData>, FilesBlockOptions<TImageData>>()
            .AddBlock<IframeBlock, IframeBlockOptions>()
            .AddBlock<YoutubeBlock, YoutubeBlockOptions>()
            .AddBlock<TwitterBlock, TwitterBlockOptions>()
            .AddBlock<TwitchBlock, TwitchBlockOptions>();

}
