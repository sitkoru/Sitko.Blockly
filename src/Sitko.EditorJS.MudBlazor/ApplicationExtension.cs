using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;
using Sitko.EditorJS.Blazor;
using Sitko.EditorJS.Blazor.Display;
using Sitko.EditorJS.Blocks.Gallery;
using Sitko.EditorJS.Blocks.Header;
using Sitko.EditorJS.Blocks.Image;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.Blocks.Cut;
using Sitko.EditorJS.Blocks.Files;
using Sitko.EditorJS.Blocks.Iframe;
using Sitko.EditorJS.Blocks.Youtube;
using Sitko.EditorJS.Blocks.Twitter;
using Sitko.EditorJS.Blocks.Twitch;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.Blocks.SimpleImage;
using Sitko.EditorJS.Blocks.Table;
using Sitko.EditorJS.Configuration;
using Sitko.EditorJS.MudBlazor.Display.Blocks;

[assembly: InternalsVisibleTo("Sitko.EditorJS.MudBlazor.Tests")]

namespace Sitko.EditorJS.MudBlazor;

public static class ApplicationExtension
{
    public static IEditorJSBuilder AddEditorJSMudBlazor<TImageData>(this IServiceCollection serviceCollection)
        where TImageData : class, new()
    {
        serviceCollection.AddEditorJSBlazor();
        serviceCollection.Configure<EditorJSDisplayOptions>(options =>
        {
            options.Components[typeof(HeaderBlock)] = typeof(MudHeaderBlockComponent);
            options.Components[typeof(ParagraphBlock)] = typeof(MudParagraphBlockComponent);
            options.Components[typeof(QuoteBlock)] = typeof(MudQuoteBlockComponent);
            options.Components[typeof(ListBlock)] = typeof(MudListBlockComponent);
            options.Components[typeof(TableBlock)] = typeof(MudTableBlockComponent);
            options.Components[typeof(SimpleImageBlock)] = typeof(MudSimpleImageBlockComponent);
            options.Components[typeof(ImageBlock<TImageData>)] = typeof(MudImageBlockComponent<TImageData>);
            options.Components[typeof(GalleryBlock<TImageData>)] = typeof(MudGalleryBlockComponent<TImageData>);
            options.Components[typeof(CutBlock)] = typeof(MudCutBlockComponent);
            options.Components[typeof(FilesBlock<TImageData>)] = typeof(MudFilesBlockComponent<TImageData>);
            options.Components[typeof(IframeBlock)] = typeof(MudIframeBlockComponent);
            options.Components[typeof(YoutubeBlock)] = typeof(MudYoutubeBlockComponent);
            options.Components[typeof(TwitterBlock)] = typeof(MudTwitterBlockComponent);
            options.Components[typeof(TwitchBlock)] = typeof(MudTwitchBlockComponent);
        });
        return serviceCollection.AddEditorJS().AddDefaultBlocks<TImageData>();
    }
}
