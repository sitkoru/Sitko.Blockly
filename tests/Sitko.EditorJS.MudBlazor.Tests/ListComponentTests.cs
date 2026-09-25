using FluentAssertions;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.MudBlazor.Display.Components;

namespace Sitko.EditorJS.MudBlazor.Tests;

public class ListComponentTests
{
    [Fact]
    public void NestedMeta_ResetsStart_ButKeepsCounterType()
    {
        var component = new ListComponent { Meta = new ListBlockMetaData { Start = 5, CounterType = "upper-alpha" } };

        component.NestedMeta.Start.Should().Be(1);
        component.NestedMeta.CounterType.Should().Be("upper-alpha");
    }
}
