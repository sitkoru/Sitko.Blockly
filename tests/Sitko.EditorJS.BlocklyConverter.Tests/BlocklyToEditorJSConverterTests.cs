using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Sitko.Core.Storage;
using Sitko.EditorJS.Blocks.Cut;
using Sitko.EditorJS.Blocks.Files;
using Sitko.EditorJS.Blocks.Gallery;
using Sitko.EditorJS.Blocks.Iframe;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.Blocks.Twitch;
using Sitko.EditorJS.Blocks.Twitter;
using Sitko.EditorJS.Blocks.Youtube;
using Sitko.EditorJS.Data;
using Source = Sitko.Blockly.Blocks;
using SourceBlock = Sitko.Blockly.ContentBlock;

namespace Sitko.EditorJS.BlocklyConverter.Tests;

public class BlocklyToEditorJSConverterTests
{
    private static readonly Func<StorageItem, Uri> PublicUri = item =>
        new($"https://example.com/files/{Uri.EscapeDataString(item.FileName)}");

    [Fact]
    public void ConvertsEveryBuiltInBlockInInputOrder()
    {
        var image = new StorageItem { FileName = "image.png" };
        var file = new StorageItem { FileName = "document.pdf" };
        var first = new Source.TextBlock { Text = "<b>Hello</b>", Enabled = false, Position = 99 };
        SourceBlock[] input =
        [
            first,
            new Source.GalleryBlock { Pictures = [image] },
            new Source.QuoteBlock { Text = "quote", Author = "author", Link = "https://example.com", Picture = image },
            new Source.CutBlock { ButtonText = "Continue" },
            new Source.FilesBlock { Files = [file] },
            new Source.IframeBlock { Src = "https://example.com/embed" },
            new Source.YoutubeBlock { YoutubeId = "youtube-id" },
            new Source.TwitterBlock { TweetId = "tweet-id", TweetAuthor = "author" },
            new Source.TwitchBlock { VideoId = "video", ChannelId = "channel", CollectionId = "collection" }
        ];

        var output = BlocklyToEditorJSConverter.Convert(input, PublicUri);

        Assert.Equal(input.Select(block => block.Id.ToString()), output.Blocks.Select(block => block.Id));
        Assert.Equal(9, output.Blocks.Count);
        Assert.Equal("2.31.7", output.Version);
        Assert.True(output.Time > 0);
        Assert.Equal("<b>Hello</b>", Assert.IsType<ParagraphBlock>(output.Blocks[0]).Data.Text);
        Assert.False(output.Blocks[0].Tunes!.Visibility!.Visible);
        Assert.Null(output.Blocks[1].Tunes);
        var gallery = Assert.IsType<GalleryBlock<StorageItem>>(output.Blocks[1]);
        Assert.Equal("fit", gallery.Data.Style);
        Assert.Equal("https://example.com/files/image.png", gallery.Data.Files.Single().Url);
        Assert.Same(image, gallery.Data.Files.Single().Data);
        var quote = Assert.IsType<QuoteBlock>(output.Blocks[2]);
        Assert.Equal("author", quote.Data.Caption);
        Assert.Equal("https://example.com", quote.Data.Link);
        Assert.Equal("image.png", quote.Data.Picture!.Data!.Value.GetProperty("FileName").GetString());
        Assert.Equal("Continue", Assert.IsType<CutBlock>(output.Blocks[3]).Data.ButtonText);
        Assert.Same(file, Assert.IsType<FilesBlock<StorageItem>>(output.Blocks[4]).Data.Files.Single().Data);
        Assert.Equal("https://example.com/embed", Assert.IsType<IframeBlock>(output.Blocks[5]).Data.Src);
        Assert.Equal("youtube-id", Assert.IsType<YoutubeBlock>(output.Blocks[6]).Data.YoutubeId);
        Assert.Equal("author", Assert.IsType<TwitterBlock>(output.Blocks[7]).Data.TweetAuthor);
        var twitch = Assert.IsType<TwitchBlock>(output.Blocks[8]);
        Assert.Equal(("video", "channel", "collection"), (twitch.Data.VideoId, twitch.Data.ChannelId, twitch.Data.CollectionId));
    }

    [Fact]
    public void MultiplePicturesUseSliderAndKeepUrls()
    {
        var gallery = new Source.GalleryBlock
        {
            Pictures = [new StorageItem { FileName = "one.png" }, new StorageItem { FileName = "two.png" }]
        };

        var output = BlocklyToEditorJSConverter.Convert([gallery], PublicUri);

        var data = Assert.IsType<GalleryBlock<StorageItem>>(output.Blocks.Single()).Data;
        Assert.Equal("slider", data.Style);
        Assert.Equal(["https://example.com/files/one.png", "https://example.com/files/two.png"],
            data.Files.Select(file => file.Url));
    }

    [Fact]
    public void Convert_ResultRoundTripsThroughEditorJSJson()
    {
        new ServiceCollection().AddEditorJS().AddDefaultBlocks<StorageItem>();
        SourceBlock[] input =
        [
            new Source.TextBlock { Text = "text", Enabled = false },
            new Source.FilesBlock { Files = [new StorageItem { FileName = "document.pdf" }] }
        ];

        var output = BlocklyToEditorJSConverter.Convert(input, PublicUri);
        var restored = JsonSerializer.Deserialize<EditorJSData>(JsonSerializer.Serialize(output))!;

        Assert.Equal("text", Assert.IsType<ParagraphBlock>(restored.Blocks[0]).Data.Text);
        Assert.False(restored.Blocks[0].Tunes!.Visibility!.Visible);
        Assert.Equal("document.pdf", Assert.IsType<FilesBlock<StorageItem>>(restored.Blocks[1]).Data.Files.Single().Data.FileName);
    }

    [Fact]
    public void Convert_RejectsDuplicateIds()
    {
        var id = Guid.NewGuid();
        Assert.Throws<ArgumentException>(() => BlocklyToEditorJSConverter.Convert(
            [new Source.TextBlock { Id = id }, new Source.CutBlock { Id = id }], PublicUri));
    }

    [Fact]
    public void Convert_RejectsUnknownTypes()
    {
        Assert.Throws<NotSupportedException>(() => BlocklyToEditorJSConverter.Convert([new UnknownBlock()], PublicUri));
    }

    [Theory]
    [InlineData("/relative/file")]
    [InlineData("file:///local/file")]
    [InlineData("javascript:alert(1)")]
    public void Convert_RejectsNonHttpFileUrls(string url)
    {
        var files = new Source.FilesBlock { Files = [new StorageItem { FileName = "file" }] };
        Assert.Throws<ArgumentException>(() => BlocklyToEditorJSConverter.Convert([files], _ => new Uri(url, UriKind.RelativeOrAbsolute)));
    }

    private record UnknownBlock : SourceBlock;
}
