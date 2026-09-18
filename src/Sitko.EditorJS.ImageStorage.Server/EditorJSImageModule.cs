using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Sitko.Core.App;
using Sitko.Core.App.Web;
using Sitko.Core.Storage;
using Sitko.EditorJS.Blocks.Image;
using Sitko.EditorJS.Data;

namespace Sitko.EditorJS.Image;

public class EditorJSImageModule<TStorageOptions> : BaseApplicationModule<EditorJSImageModuleOptions<TStorageOptions>>,
    IWebApplicationModule where TStorageOptions : StorageOptions
{
    public override string OptionsKey => "EditorJS:Image";

    public void ConfigureEndpoints(IApplicationContext applicationContext, IApplicationBuilder appBuilder,
        IEndpointRouteBuilder endpoints)
    {
        var options = GetOptions(appBuilder.ApplicationServices);
        endpoints.MapPost(options.UploadFileRoute,
            async (IFormFile image, IStorage<TStorageOptions> storage,
                ILogger<EditorJSImageModule<TStorageOptions>> logger) =>
            {
                // ponytail: ContentType is client-supplied and can be spoofed. Good enough to reject
                // obviously-wrong uploads without adding a magic-byte sniffing dependency; add one if
                // this endpoint ever needs to resist a deliberately malicious client.
                if (string.IsNullOrEmpty(image.ContentType) ||
                    !image.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                {
                    return ImageUploadResult.Failed();
                }

                if (image.Length > options.MaxFileSize)
                {
                    return ImageUploadResult.Failed();
                }

                try
                {
                    var item = await storage.SaveAsync(image.OpenReadStream(), image.FileName, options.UploadPath);
                    return ImageUploadResult.Ok(
                        new ImageBlockDataFile<StorageItem>
                        {
                            Url = storage.PublicUri(item).ToString(), FileName = item.FileName, Data = item
                        });
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Failed to upload image {FileName}", image.FileName);
                    return ImageUploadResult.Failed();
                }
            });
    }
}

public class EditorJSImageModuleOptions<TStorageOptions> : BaseModuleOptions where TStorageOptions : StorageOptions
{
    public string UploadFileRoute { get; set; } = "/upload/file";
    public string UploadPath { get; set; } = "/";
    public long MaxFileSize { get; set; } = 10 * 1024 * 1024;
}
