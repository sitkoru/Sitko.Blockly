using Sitko.EditorJS.Blocks;

namespace Sitko.EditorJS.Blazor.Display;

// Maps a block's CLR type to the component that renders it. Replaces the old descriptor hierarchy
// (IBlockDescriptor/IBlazorBlockDescriptor/BlazorBlockDescriptor/IEditorJS<T>) - all it ever did was
// this lookup. An app adds its own blocks, or swaps a built-in component, with
// services.Configure<EditorJSDisplayOptions>(o => o.Components[typeof(MyBlock)] = typeof(MyComponent)).
// A block with no entry (including UnknownBlock) is simply not rendered.
public class EditorJSDisplayOptions
{
    public Dictionary<Type, Type> Components { get; } = new();
}
