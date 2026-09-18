namespace Sitko.EditorJS.Blocks;

public static class ContentBlocksRegistry
{
    private static readonly Dictionary<string, Type> TypesByKey = new();
    private static readonly Dictionary<Type, string> KeysByType = new();

    public static void Register<TBlock, TBlockOptions>() where TBlock : ContentBlock
        where TBlockOptions : IContentBlockOptions<TBlock>
    {
        if (KeysByType.ContainsKey(typeof(TBlock)))
        {
            return;
        }

        var attribute = typeof(TBlock).GetCustomAttributes(typeof(ContentBlockAttribute), false)
                            .OfType<ContentBlockAttribute>().FirstOrDefault() ??
                        throw new InvalidOperationException(
                            $"Class {typeof(TBlock)} should have {typeof(ContentBlockAttribute)} attribute");

        if (TypesByKey.TryGetValue(attribute.Key, out var existingType))
        {
            throw new InvalidOperationException(
                $"Block with key '{attribute.Key}' already registered: {existingType}");
        }

        TypesByKey[attribute.Key] = typeof(TBlock);
        KeysByType[typeof(TBlock)] = attribute.Key;
    }

    public static bool TryGetType(string key, out Type type) => TypesByKey.TryGetValue(key, out type!);
    public static bool TryGetKey(Type blockType, out string key) => KeysByType.TryGetValue(blockType, out key!);

    public static string GetKey(Type blockType) => KeysByType[blockType];
    public static string GetKey<TBlock>() where TBlock : ContentBlock => GetKey(typeof(TBlock));

    internal static void Clear()
    {
        TypesByKey.Clear();
        KeysByType.Clear();
    }
}
