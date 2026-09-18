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

        if (node["type"] is JsonValue typeValue && typeValue.TryGetValue<string>(out var key) &&
            ContentBlocksRegistry.TryGetType(key, out var blockType))
        {
            return (ContentBlock?)node.Deserialize(blockType, options);
        }

        var id = node["id"] is JsonValue idValue && idValue.TryGetValue<string>(out var idString) ? idString : "";
        return new UnknownBlock { Id = id, Raw = node };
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
