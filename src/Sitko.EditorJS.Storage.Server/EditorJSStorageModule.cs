using System.Runtime.CompilerServices;
using System.IO.Compression;
using System.Text;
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
                    if (!IsValidUpload(image.ContentType, image.Length, options.MaxFileSize) ||
                        !await HasValidContentAsync(image))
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
                                StringComparer.OrdinalIgnoreCase) ||
                            !await HasValidContentAsync(attachment))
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

    private static async Task<bool> HasValidContentAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName);
        var contentType = file.ContentType.ToLowerInvariant();
        if (!((contentType, extension.ToLowerInvariant()) switch
            {
                ("image/png", ".png") or ("image/jpeg", ".jpg" or ".jpeg") or
                    ("image/gif", ".gif") or ("image/webp", ".webp") or
                    ("application/pdf", ".pdf") or ("application/zip", ".zip") or
                    ("application/vnd.openxmlformats-officedocument.wordprocessingml.document", ".docx") or
                    ("text/plain", ".txt") => true,
                _ => false
            }))
        {
            return false;
        }

        await using var stream = file.OpenReadStream();
        if (contentType == "text/plain")
        {
            try
            {
                using var reader = new StreamReader(stream, new UTF8Encoding(false, true), false, leaveOpen: true);
                var buffer = new char[4096];
                int read;
                while ((read = await reader.ReadAsync(buffer)) > 0)
                {
                    for (var i = 0; i < read; i++)
                    {
                        if (char.IsControl(buffer[i]) && buffer[i] is not ('\t' or '\r' or '\n'))
                        {
                            return false;
                        }
                    }
                }

                return true;
            }
            catch (DecoderFallbackException)
            {
                return false;
            }
        }

        var header = new byte[12];
        var count = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
        var bytes = header.AsSpan(0, count);
        if (contentType is "application/zip" or
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
        {
            if (!bytes.StartsWith(new byte[] { 0x50, 0x4b, 0x03, 0x04 }))
            {
                return false;
            }

            try
            {
                using var archive = new ZipArchive(file.OpenReadStream(), ZipArchiveMode.Read);
                return contentType == "application/zip" ||
                    archive.GetEntry("[Content_Types].xml") is not null &&
                    archive.GetEntry("word/document.xml") is not null;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        return contentType switch
        {
            "image/png" => bytes.StartsWith(new byte[] { 0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a }),
            "image/jpeg" => bytes.StartsWith(new byte[] { 0xff, 0xd8, 0xff }),
            "image/gif" => bytes.StartsWith("GIF87a"u8) || bytes.StartsWith("GIF89a"u8),
            "image/webp" => bytes.StartsWith("RIFF"u8) && count >= 12 && bytes[8..].StartsWith("WEBP"u8),
            "application/pdf" => bytes.StartsWith("%PDF-"u8),
            _ => false
        };
    }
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
