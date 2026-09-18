namespace Sitko.EditorJS.Blocks;

public static class ContentBlocksRegistry
{
    private static readonly Dictionary<string, Type> TypesByKey = new();
    private static readonly Dictionary<Type, string> KeysByType = new();

    public static void Register<TBlock, TBlockOptions>() where TBlock : ContentBlock
        where TBlockOptions : IContentBlockOptions<TBlock>
    {
        var attribute = typeof(TBlock).GetCustomAttributes(typeof(ContentBlockAttribute), false)
                            .OfType<ContentBlockAttribute>().FirstOrDefault() ??
                        throw new InvalidOperationException(
                            $"Class {typeof(TBlock)} should have {typeof(ContentBlockAttribute)} attribute");

        // ponytail: re-registering the same (key, type) pair is a no-op, so a process that calls
        // AddEditorJS() more than once (multiple hosts, tests) doesn't blow up. Upgrade to per-host
        // registries if that process ever needs two different block sets side by side.
        if (KeysByType.TryGetValue(typeof(TBlock), out var existingKeyForType))
        {
            if (existingKeyForType != attribute.Key)
            {
                throw new InvalidOperationException(
                    $"Block {typeof(TBlock)} already registered with key '{existingKeyForType}'");
            }

            return;
        }

        if (TypesByKey.TryGetValue(attribute.Key, out var existingType))
        {
            throw new InvalidOperationException(
                $"Block with key '{attribute.Key}' already registered: {existingType}");
        }

        TypesByKey[attribute.Key] = typeof(TBlock);
        KeysByType[typeof(TBlock)] = attribute.Key;
    }

    public static bool TryGetType(string key, out Type type) => TypesByKey.TryGetValue(key, out type!);

    public static string GetKey(Type blockType) => KeysByType[blockType];
    public static string GetKey<TBlock>() where TBlock : ContentBlock => GetKey(typeof(TBlock));

    internal static void Clear()
    {
        TypesByKey.Clear();
        KeysByType.Clear();
    }
}
