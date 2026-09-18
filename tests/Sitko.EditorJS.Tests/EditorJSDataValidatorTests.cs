using FluentAssertions;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Blocks.Gallery;
using Sitko.EditorJS.Blocks.Header;
using Sitko.EditorJS.Blocks.Image;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.Blocks.Table;
using Sitko.EditorJS.Data;
using Sitko.EditorJS.Validation;

namespace Sitko.EditorJS.Tests;

public record TestImageData;

public class EditorJSDataValidatorTests
{
    private static bool IsValid(ContentBlock block) =>
        new EditorJSDataValidator<TestImageData>().Validate(new EditorJSData { Blocks = [block] }).IsValid;

    [Theory]
    [InlineData("", false)]
    [InlineData("some text", true)]
    public void Paragraph_RequiresText(string text, bool expected) =>
        IsValid(new ParagraphBlock { Id = "1", Data = new ParagraphBlockData { Text = text } }).Should()
            .Be(expected);

    [Theory]
    [InlineData("", false)]
    [InlineData("some text", true)]
    public void Header_RequiresText(string text, bool expected) =>
        IsValid(new HeaderBlock { Id = "1", Data = new HeaderBlockData { Text = text } }).Should().Be(expected);

    [Theory]
    [InlineData("", false)]
    [InlineData("some text", true)]
    public void Quote_RequiresText(string text, bool expected) =>
        IsValid(new QuoteBlock { Id = "1", Data = new QuoteBlockData { Text = text, Caption = "" } }).Should()
            .Be(expected);

    [Fact]
    public void Quote_CaptionIsOptional() =>
        IsValid(new QuoteBlock { Id = "1", Data = new QuoteBlockData { Text = "text", Caption = "" } })
            .Should().BeTrue();

    [Fact]
    public void List_RequiresItems()
    {
        IsValid(new ListBlock { Id = "1", Data = new ListBlockData { Items = [] } }).Should().BeFalse();
        IsValid(new ListBlock
        {
            Id = "1", Data = new ListBlockData { Items = [new ListBlockItemData { Content = "item" }] }
        }).Should().BeTrue();
    }

    [Fact]
    public void Table_RequiresContent()
    {
        IsValid(new TableBlock { Id = "1", Data = new TableBlockData { Content = null } }).Should().BeFalse();
        IsValid(new TableBlock { Id = "1", Data = new TableBlockData { Content = [["a"]] } }).Should().BeTrue();
    }

    [Fact]
    public void Image_RequiresFileUrl()
    {
        IsValid(new ImageBlock<TestImageData>
        {
            Id = "1", Data = new ImageBlockData<TestImageData> { File = new ImageBlockDataFile<TestImageData>() }
        }).Should().BeFalse();
        IsValid(new ImageBlock<TestImageData>
        {
            Id = "1",
            Data = new ImageBlockData<TestImageData>
            {
                File = new ImageBlockDataFile<TestImageData> { Url = "https://example.com/image.jpg" }
            }
        }).Should().BeTrue();
    }

    [Fact]
    public void Gallery_RequiresAtLeastOneFile()
    {
        IsValid(new GalleryBlock<TestImageData>
        {
            Id = "1", Data = new GalleryBlockData<TestImageData> { Files = [] }
        }).Should().BeFalse();
        IsValid(new GalleryBlock<TestImageData>
        {
            Id = "1",
            Data = new GalleryBlockData<TestImageData>
            {
                Files = [new ImageBlockDataFile<TestImageData> { Url = "https://example.com/image.jpg" }]
            }
        }).Should().BeTrue();
    }

    [Fact]
    public void UnknownBlock_IsNotValidatedAndDoesNotThrow()
    {
        var block = new UnknownBlock { Id = "1", Raw = new System.Text.Json.Nodes.JsonObject() };

        IsValid(block).Should().BeTrue();
    }
}
