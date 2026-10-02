using System.Text.Json;
using Sitko.Core.Storage;
using Sitko.EditorJS.Blocks.Gallery;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Blocks.Cut;
using Sitko.EditorJS.Blocks.Files;
using Sitko.EditorJS.Blocks.Iframe;
using Sitko.EditorJS.Blocks.Youtube;
using Sitko.EditorJS.Blocks.Twitter;
using Sitko.EditorJS.Blocks.Twitch;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.Data;
using Source = Sitko.Blockly.Blocks;
using SourceBlock = Sitko.Blockly.ContentBlock;
using TargetBlock = Sitko.EditorJS.Blocks.ContentBlock;

namespace Sitko.EditorJS.BlocklyConverter;

public static class BlocklyToEditorJSConverter
{
    private static readonly HashSet<Type> SupportedTypes =
    [
        typeof(Source.TextBlock), typeof(Source.GalleryBlock), typeof(Source.QuoteBlock),
        typeof(Source.CutBlock), typeof(Source.FilesBlock), typeof(Source.IframeBlock),
        typeof(Source.YoutubeBlock), typeof(Source.TwitterBlock), typeof(Source.TwitchBlock)
    ];

    public static EditorJSData Convert(IEnumerable<SourceBlock> blocks, Func<StorageItem, Uri> publicUri)
    {
        ArgumentNullException.ThrowIfNull(blocks);
        ArgumentNullException.ThrowIfNull(publicUri);

        var result = new EditorJSData { Time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), Version = "2.31.7" };
        var ids = new HashSet<Guid>();
        foreach (var source in blocks)
        {
            if (source is null)
            {
                throw new ArgumentException("The source contains a null block.", nameof(blocks));
            }

            if (!SupportedTypes.Contains(source.GetType()))
            {
                throw new NotSupportedException($"Blockly block type {source.GetType().FullName} is not supported.");
            }

            if (!ids.Add(source.Id))
            {
                throw new ArgumentException($"Duplicate Blockly block ID {source.Id}.", nameof(blocks));
            }

            var id = source.Id.ToString();
            var tunes = source.Enabled ? null : new ContentBlockTunes
            {
                Visibility = new VisibilityTune { Visible = false }
            };
            TargetBlock target = source switch
            {
                Source.TextBlock text => new ParagraphBlock
                {
                    Id = id, Tunes = tunes, Data = new ParagraphBlockData { Text = text.Text }
                },
                Source.GalleryBlock gallery => new GalleryBlock<StorageItem>
                {
                    Id = id, Tunes = tunes, Data = new GalleryBlockData<StorageItem>
                    {
                        Files = gallery.Pictures.Select(item => File(item, publicUri)).ToArray(),
                        Style = gallery.Pictures.Count > 1 ? "slider" : "fit"
                    }
                },
                Source.QuoteBlock quote => new QuoteBlock
                {
                    Id = id, Tunes = tunes, Data = new QuoteBlockData
                    {
                        Text = quote.Text, Caption = quote.Author, Link = quote.Link,
                        Picture = quote.Picture is null ? null : Picture(quote.Picture, publicUri)
                    }
                },
                Source.CutBlock cut => new CutBlock
                {
                    Id = id, Tunes = tunes, Data = new CutBlockData { ButtonText = cut.ButtonText }
                },
                Source.FilesBlock files => new FilesBlock<StorageItem>
                {
                    Id = id, Tunes = tunes, Data = new FilesBlockData<StorageItem>
                    {
                        Files = files.Files.Select(item => File(item, publicUri)).ToArray()
                    }
                },
                Source.IframeBlock iframe => new IframeBlock
                {
                    Id = id, Tunes = tunes, Data = new IframeBlockData { Src = iframe.Src }
                },
                Source.YoutubeBlock youtube => new YoutubeBlock
                {
                    Id = id, Tunes = tunes, Data = new YoutubeBlockData { YoutubeId = youtube.YoutubeId }
                },
                Source.TwitterBlock twitter => new TwitterBlock
                {
                    Id = id, Tunes = tunes, Data = new TwitterBlockData
                    {
                        TweetId = twitter.TweetId, TweetAuthor = twitter.TweetAuthor
                    }
                },
                Source.TwitchBlock twitch => new TwitchBlock
                {
                    Id = id, Tunes = tunes, Data = new TwitchBlockData
                    {
                        VideoId = twitch.VideoId, ChannelId = twitch.ChannelId,
                        CollectionId = twitch.CollectionId
                    }
                },
                _ => throw new NotSupportedException($"Blockly block type {source.GetType().FullName} is not supported.")
            };
            result.Blocks.Add(target);
        }
        return result;
    }

    private static ImageBlockDataFile<StorageItem> File(StorageItem item, Func<StorageItem, Uri> publicUri) => new()
    {
        Url = ValidUrl(item, publicUri), FileName = item.FileName, Data = item
    };

    private static QuotePicture Picture(StorageItem item, Func<StorageItem, Uri> publicUri) => new()
    {
        Url = ValidUrl(item, publicUri), FileName = item.FileName,
        Data = JsonSerializer.SerializeToElement(item)
    };

    private static string ValidUrl(StorageItem item, Func<StorageItem, Uri> publicUri)
    {
        var uri = publicUri(item);
        if (uri is null || !uri.IsAbsoluteUri || uri.Scheme is not ("http" or "https"))
            throw new ArgumentException($"No absolute HTTP(S) URL for file {item.FileName}.", nameof(publicUri));
        return uri.ToString();
    }
}
