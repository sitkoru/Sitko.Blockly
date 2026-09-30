using FluentAssertions;
using Sitko.EditorJS.MudBlazor.Display;

namespace Sitko.EditorJS.MudBlazor.Tests;

public class HtmlTests
{
    [Theory]
    [InlineData("plain text", "plain text")]
    [InlineData("<b>bold</b>", "<b>bold</b>")]
    [InlineData("line<br>break", "line<br>break")]
    public void Sanitize_AllowedTags_ArePreserved(string input, string expected) =>
        Html.Sanitize(input).Value.Should().Be(expected);

    [Theory]
    [InlineData("<script>alert(1)</script>", "")]
    [InlineData("<img src=x onerror=alert(1)>", "")]
    [InlineData("<b onclick=\"alert(1)\">bold</b>", "<b>bold</b>")]
    public void Sanitize_DisallowedTagsAndAttributes_AreStripped(string input, string expected) =>
        Html.Sanitize(input).Value.Should().Be(expected);

    [Fact]
    public void Sanitize_Link_OpensInNewTabWithSafeRel() =>
        Html.Sanitize("<a href=\"https://example.com\">link</a>").Value.Should()
            .Be("<a href=\"https://example.com\" target=\"_blank\" rel=\"noopener noreferrer\">link</a>");

    [Fact]
    public void Sanitize_Null_ReturnsEmpty() =>
        Html.Sanitize(null).Value.Should().BeEmpty();
}
