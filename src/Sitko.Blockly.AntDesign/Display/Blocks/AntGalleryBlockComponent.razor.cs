using Microsoft.AspNetCore.Components;

namespace Sitko.Blockly.AntDesignComponents.Display.Blocks;

public partial class AntGalleryBlockComponent
{
    [Parameter]
    public TimeSpan Autoplay { get; set; } = TimeSpan.Zero;
}
