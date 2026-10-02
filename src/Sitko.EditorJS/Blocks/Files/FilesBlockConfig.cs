namespace Sitko.EditorJS.Blocks.Files;

public record FilesBlockConfig : ContentBlockConfig
{
    public string? UploadUrl { get; set; }
}
