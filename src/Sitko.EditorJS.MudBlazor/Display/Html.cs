using Ganss.Xss;
using Microsoft.AspNetCore.Components;

namespace Sitko.EditorJS.MudBlazor.Display;

// Block data comes from EditorJS's own inline toolbar, but it's still untrusted input as far as this
// library is concerned - it doesn't know what wrote it. Only the tags/attributes that toolbar can
// actually produce are allowed; everything else gets stripped instead of rendered raw.
internal static class Html
{
    private static readonly HtmlSanitizer Sanitizer = new(new HtmlSanitizerOptions
    {
        AllowedTags = new HashSet<string> { "b", "i", "u", "s", "mark", "code", "br", "a" },
        AllowedAttributes = new HashSet<string> { "href" }
    });

    public static MarkupString Sanitize(string? value) => (MarkupString)Sanitizer.Sanitize(value ?? "");
}
