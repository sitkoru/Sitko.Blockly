# Sitko.EditorJS.BlocklyConverter

Converts already deserialized Sitko.Blockly blocks to an EditorJS document. The package does not access a database or storage service.

```csharp
using Sitko.EditorJS.BlocklyConverter;

var editorData = BlocklyToEditorJSConverter.Convert(
    post.Blocks,
    item => storage.PublicUri(item));
```

The converter preserves block order, IDs, content and disabled state. `Position` is intentionally omitted because the EditorJS block order is authoritative. Disabled blocks receive `tunes.visibility.visible = false`; a missing visibility tune means visible. Unknown source block types, duplicate IDs and invalid file URLs throw instead of silently losing content.

Register the destination types wherever the document is deserialized, including both server and WebAssembly hosts:

```csharp
builder.Services.AddEditorJSMudBlazor<StorageItem>();
```

For a host without MudBlazor, call `AddEditorJS().AddDefaultBlocks<StorageItem>()` and register display components separately. A custom Blockly block needs an explicit mapper before it can be converted.

File editing uses the optional attachment endpoint from `Sitko.EditorJS.Storage.Server`. Configure `UploadAttachmentRoute`, `AllowedAttachmentMimeTypes`, size, and `ConfigureEndpoint` authorization in the server host. Set `FilesBlockOptions<StorageItem>.Config.UploadUrl` and `QuoteBlockOptions.Config.UploadUrl` to the host's routes in both server and WebAssembly DI. The converter itself does not upload files.
