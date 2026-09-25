using Microsoft.AspNetCore.Components;
using Sitko.EditorJS.Blocks.List;

namespace Sitko.EditorJS.MudBlazor.Display.Components;

public partial class ListComponent
{
    [Parameter] public ListBlockItemData[] Items { get; set; } = [];
    [Parameter] public string Style { get; set; } = "";
    [Parameter] public ListBlockMetaData Meta { get; set; } = new();

    // Start only applies to the top-level list - EditorJS always numbers a nested list from 1.
    internal ListBlockMetaData NestedMeta => new() { CounterType = Meta.CounterType };
}
