using System.Globalization;
using System.Resources;

namespace Sitko.EditorJS;

// Not IStringLocalizer: validation messages must resolve the same way regardless of which
// localization stack (or none) the consuming app has configured. Satellite resource assemblies
// (e.g. Sitko.EditorJS.resources.dll for "ru") ship in the NuGet package; the consuming app just
// needs to not trim them out via <SatelliteResourceLanguages>.
internal static class EditorJSResources
{
    private static readonly ResourceManager ResourceManager =
        new("Sitko.EditorJS.Resources.EditorJSResources", typeof(EditorJSResources).Assembly);

    public static string T(string key) => ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
