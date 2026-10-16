using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Sitko.Core.App;
using Sitko.Core.App.Web;
using Sitko.Core.Storage;
using Sitko.EditorJS.Blocks.Image;
using Sitko.EditorJS.Data;

[assembly: InternalsVisibleTo("Sitko.EditorJS.Storage.Server.Tests")]

namespace Sitko.EditorJS.Storage.Server;

public class EditorJSStorageModule<TStorageOptions> : BaseApplicationModule<EditorJSStorageModuleOptions<TStorageOptions>>,
    IWebApplicationModule where TStorageOptions : StorageOptions
{
    public override string OptionsKey => "EditorJS:Storage";

    public void ConfigureEndpoints(IApplicationContext applicationContext, IApplicationBuilder appBuilder,
        IEndpointRouteBuilder endpoints)
    {
        var options = GetOptions(appBuilder.ApplicationServices);
        var route = endpoints.MapPost(options.UploadFileRoute,
            async (IFormFile image, IStorage<TStorageOptions> storage,
                ILogger<EditorJSStorageModule<TStorageOptions>> logger) =>
            {
                try
                {
                    if (!IsValidUpload(image.ContentType, image.Length, options.MaxFileSize))
                    {
                        return ImageUploadResult.Failed();
                    }

                    var item = await storage.SaveAsync(image.OpenReadStream(), Path.GetFileName(image.FileName),
                        options.UploadPath);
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
        options.ConfigureEndpoint?.Invoke(route);
        if (!string.IsNullOrWhiteSpace(options.UploadAttachmentRoute))
        {
            var attachmentRoute = endpoints.MapPost(options.UploadAttachmentRoute,
                async (IFormFile attachment, IStorage<TStorageOptions> storage,
                    ILogger<EditorJSStorageModule<TStorageOptions>> logger) =>
                {
                    try
                    {
                        if (attachment.Length <= 0 || attachment.Length > options.MaxAttachmentFileSize ||
                            !options.AllowedAttachmentMimeTypes.Contains(attachment.ContentType,
                                StringComparer.OrdinalIgnoreCase))
                        {
                            return ImageUploadResult.Failed();
                        }

                        var item = await storage.SaveAsync(attachment.OpenReadStream(), Path.GetFileName(attachment.FileName),
                            options.AttachmentUploadPath);
                        return ImageUploadResult.Ok(new ImageBlockDataFile<StorageItem>
                        {
                            Url = storage.PublicUri(item).ToString(), FileName = item.FileName, Data = item
                        });
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Failed to upload attachment {FileName}", attachment.FileName);
                        return ImageUploadResult.Failed();
                    }
                });
            options.ConfigureEndpoint?.Invoke(attachmentRoute);
        }
    }

    internal static bool IsValidUpload(string? contentType, long length, long maxFileSize) =>
        !string.IsNullOrEmpty(contentType) &&
        contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) &&
        length > 0 &&
        length <= maxFileSize;
}

public class EditorJSStorageModuleOptions<TStorageOptions> : BaseModuleOptions where TStorageOptions : StorageOptions
{
    public string UploadFileRoute { get; set; } = "/upload/file";
    public string UploadPath { get; set; } = "/";
    public long MaxFileSize { get; set; } = 10 * 1024 * 1024;
    public string? UploadAttachmentRoute { get; set; }
    public string AttachmentUploadPath { get; set; } = "/";
    public long MaxAttachmentFileSize { get; set; } = 10 * 1024 * 1024;
    public string[] AllowedAttachmentMimeTypes { get; set; } = [];

    public Action<RouteHandlerBuilder>? ConfigureEndpoint { get; set; }
}
