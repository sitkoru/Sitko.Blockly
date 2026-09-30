namespace Sitko.EditorJS.Blocks.Header;

public record HeaderBlockConfig : ContentBlockConfig
{
    public string? Placeholder { get; set; }
    public int[] Levels { get; set; } = [1, 2, 3, 4, 5, 6];
    public int DefaultLevel { get; set; } = 2;
}
