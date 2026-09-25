using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Blocks.Marker;

namespace Sitko.EditorJS.Tests;

[Collection("Json")]
public class EditorJSBuilderTests
{
    [Fact]
    public void AddInlineTool_DoesNotRegisterInContentBlocksRegistry()
    {
        ContentBlocksRegistry.Clear();
        var services = new ServiceCollection();

        services.AddEditorJS().AddInlineTool<MarkerBlock, MarkerBlockOptions>();

        ContentBlocksRegistry.TryGetKey(typeof(MarkerBlock), out _).Should().BeFalse();
        ContentBlocksRegistry.TryGetType("marker", out _).Should().BeFalse();
        services.Should().Contain(d => d.ServiceType == typeof(EditorJSTool));
    }
}
