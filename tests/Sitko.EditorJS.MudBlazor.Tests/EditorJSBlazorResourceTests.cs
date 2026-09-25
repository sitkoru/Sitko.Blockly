using FluentAssertions;

namespace Sitko.EditorJS.MudBlazor.Tests;

public class EditorJSBlazorResourceTests
{
    [Fact]
    public void RuI18nResource_IsEmbeddedInMainAssembly_NotSatellite()
    {
        // GetI18n() reads this via typeof(EditorJS).Assembly.GetManifestResourceStream - if MSBuild
        // ever treats "i18n.ru.json" as culture-suffixed again, it ends up in the ru satellite
        // assembly instead and this lookup silently returns null.
        typeof(global::Sitko.EditorJS.Blazor.EditorJS).Assembly.GetManifestResourceNames()
            .Should().Contain("Sitko.EditorJS.Blazor.Resources.i18n.ru.json");
    }
}
