using System.Text.Json.Nodes;

namespace Sitko.EditorJS.Blocks;

// A block whose "type" isn't registered in this process (disabled here, or added by a newer version
// of the app/package). Keeps the raw JSON so saving the document back doesn't silently drop it.
public record UnknownBlock : ContentBlock
{
    public required JsonObject Raw { get; init; }
}
