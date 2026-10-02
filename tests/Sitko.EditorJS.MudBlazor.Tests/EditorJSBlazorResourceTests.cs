using FluentAssertions;

namespace Sitko.EditorJS.MudBlazor.Tests;

public class EditorJSBlazorResourceTests
{
    [Fact]
    public void RuI18nResource_IsEmbeddedInMainAssembly_NotSatellite()
    {
        typeof(global::Sitko.EditorJS.Blazor.EditorJS).Assembly.GetManifestResourceNames()
            .Should().Contain("Sitko.EditorJS.Blazor.Resources.i18n.ru.json");
    }
}
