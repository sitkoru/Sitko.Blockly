using FluentAssertions;
using AngleSharp.Html.Parser;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.MudBlazor.Display.Components;

namespace Sitko.EditorJS.MudBlazor.Tests;

public class ListComponentTests
{
    [Theory]
    [InlineData("ordered", "ol")]
    [InlineData("unordered", "ul")]
    public async Task NestedListRendersInsideParentItem(string style, string tag)
    {
        var services = new ServiceCollection().BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, NullLoggerFactory.Instance);
        var html = await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var component = await renderer.RenderComponentAsync<ListComponent>(ParameterView.FromDictionary(
                new Dictionary<string, object?>
                {
                    [nameof(ListComponent.Style)] = style,
                    [nameof(ListComponent.Items)] = new[]
                    {
                        new ListBlockItemData
                        {
                            Content = "parent",
                            Items = [new ListBlockItemData { Content = "child" }]
                        }
                    }
                }));
            return component.ToHtmlString();
        });

        var document = await new HtmlParser().ParseDocumentAsync(html);
        document.QuerySelector($"{tag} > li > div > {tag} > li")!.TextContent.Should().Be("child");
    }

    [Fact]
    public void NestedMeta_ResetsStart_ButKeepsCounterType()
    {
        var component = new ListComponent { Meta = new ListBlockMetaData { Start = 5, CounterType = "upper-alpha" } };

        component.NestedMeta.Start.Should().Be(1);
        component.NestedMeta.CounterType.Should().Be("upper-alpha");
    }
}
