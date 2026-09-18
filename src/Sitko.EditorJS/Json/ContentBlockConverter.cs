using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Sitko.EditorJS.Blocks;

namespace Sitko.EditorJS.Json;

public class ContentBlockConverter : JsonConverter<ContentBlock>
{
    public override ContentBlock? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var node = JsonNode.Parse(ref reader)?.AsObject();
        if (node is null)
        {
            return null;
        }

        var key = node["type"]?.GetValue<string>();
        if (key is not null && ContentBlocksRegistry.TryGetType(key, out var blockType))
        {
            return (ContentBlock?)node.Deserialize(blockType, options);
        }

        return new UnknownBlock { Id = node["id"]?.GetValue<string>() ?? "", Raw = node };
    }

    public override void Write(Utf8JsonWriter writer, ContentBlock value, JsonSerializerOptions options)
    {
        if (value is UnknownBlock unknown)
        {
            unknown.Raw.WriteTo(writer, options);
            return;
        }

        var node = JsonSerializer.SerializeToNode(value, value.GetType(), options)!.AsObject();
        node["type"] = ContentBlocksRegistry.GetKey(value.GetType());
        node.WriteTo(writer, options);
    }
}
