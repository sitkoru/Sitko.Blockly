using System.Globalization;
using System.Resources;

namespace Sitko.EditorJS;

internal static class EditorJSResources
{
    private static readonly ResourceManager ResourceManager =
        new("Sitko.EditorJS.Resources.EditorJSResources", typeof(EditorJSResources).Assembly);

    public static string T(string key) => ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
