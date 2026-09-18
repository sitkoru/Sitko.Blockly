namespace Sitko.EditorJS.Blocks.Image;

public record ImageBlockConfig : ContentBlockConfig
{
    public string Types { get; set; } = "image/*";
    public string? CaptionPlaceholder { get; set; }
    public string? ButtonContent { get; set; }
    public ImageBlockEndpoints Endpoints { get; set; } = new();
}

public record ImageBlockEndpoints
{
    public string ByFile { get; set; } = "/upload/file";
}
