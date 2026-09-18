using System.Text.Json.Nodes;

namespace Sitko.EditorJS.Blocks;

public record UnknownBlock : ContentBlock
{
    public required JsonObject Raw { get; init; }
}
