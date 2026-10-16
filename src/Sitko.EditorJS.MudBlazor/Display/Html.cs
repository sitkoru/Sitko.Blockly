using AngleSharp.Dom;
using Ganss.Xss;
using Microsoft.AspNetCore.Components;

namespace Sitko.EditorJS.MudBlazor.Display;

internal static class Html
{
    private static readonly HtmlSanitizer Sanitizer = CreateSanitizer();

    public static MarkupString Sanitize(string? value) => (MarkupString)Sanitizer.Sanitize(value ?? "");

    private static HtmlSanitizer CreateSanitizer()
    {
        var sanitizer = new HtmlSanitizer(new HtmlSanitizerOptions
        {
            AllowedTags = new HashSet<string> { "b", "i", "u", "s", "mark", "code", "br", "a", "p", "div", "span", "strong", "em", "ul", "ol", "li", "blockquote" },
            AllowedAttributes = new HashSet<string> { "href" }
        });
        sanitizer.PostProcessNode += (_, e) =>
        {
            if (e.Node is IElement { TagName: "A" } link)
            {
                link.SetAttribute("target", "_blank");
                link.SetAttribute("rel", "noopener noreferrer");
            }
        };
        return sanitizer;
    }
}
