# Sitko.EditorJS

Structured content model for [EditorJS](https://editorjs.io/) documents, independent of Sitko.Core.

Packages:

- **Sitko.EditorJS** - block model, JSON (de)serialization, FluentValidation validators. No UI dependency.
- **Sitko.EditorJS.Blazor** - the `<EditorJS>` input component and `<BlocksList>` display component.
- **Sitko.EditorJS.MudBlazor** - MudBlazor display components for the default block set.
- **Sitko.EditorJS.Storage.Server** - `Sitko.Core.Storage`-backed image and attachment upload endpoints.
- **Sitko.EditorJS.BlocklyConverter** - one-way conversion of typed Blockly blocks to EditorJS documents.

## Getting started (MudBlazor)

```csharp
// server or WASM Program.cs
builder.Services.AddEditorJSMudBlazor<StorageItem>();
```

Cut, Files, Iframe, YouTube, Twitter, and Twitch are part of the default block set. See the
`Sitko.EditorJS.BlocklyConverter` README for conversion and attachment upload setup.

Using the `<EditorJS>` input component without the MudBlazor display package? Call
`builder.Services.AddEditorJSBlazor()` yourself first - it registers the `IScriptInjector` the component
depends on, which `AddEditorJSMudBlazor` otherwise pulls in for you.

`AddDefaultBlocks<TImageData>()` (called internally by `AddEditorJSMudBlazor`) must run in **every**
process that reads `EditorJSData` from storage - not just the one rendering the editor. A block type
whose `[ContentBlock("key")]` was never registered deserializes as `UnknownBlock` instead of its real
type, and any process that reads such data without knowing about it (an API, a background job, a
migration script) needs `AddEditorJS().AddDefaultBlocks<TImageData>()` (or the individual
`.AddBlock<...>()` calls it needs) too, or it'll just see `UnknownBlock`s where it expected typed data.

## Block type keys are a wire format, don't rename them

The string in `[ContentBlock("key")]` is both the EditorJS tool name (`tools: { key: {...} }`) and the
`"type"` field stored in every saved document. Renaming one after you have real data means either a
migration or documents deserializing to `UnknownBlock`. Same goes for `[JsonPropertyName]` on the
`*BlockData` records.

An unrecognized `"type"` (a block your app doesn't register, or one added by a newer version of an app
sharing this database) doesn't fail deserialization - the block comes back as `UnknownBlock` with its
raw JSON, and saving the document again writes it back unchanged.

## Overriding how a block renders

`Sitko.EditorJS.Blazor.Display.EditorJSDisplayOptions` maps a block's CLR type to the component that
renders it. Add your own block, or replace a built-in component, with:

```csharp
services.Configure<EditorJSDisplayOptions>(o =>
{
    o.Components[typeof(MyBlock)] = typeof(MyBlockComponent);
    o.Components[typeof(HeaderBlock)] = typeof(MyCustomHeaderComponent); // replace a default one
});
```

A block type with no entry (including `UnknownBlock`) is silently skipped by `<BlocksList>`.

## Validation

`EditorJSDataValidator<TImageData>` validates the default block set. Apps with their own blocks, or
that want to drop/change a rule, write their own `AbstractValidator<EditorJSData>` instead of
subclassing it:

```csharp
RuleFor(post => post.EditorJSBlocks).SetValidator(new EditorJSDataValidator<StorageItem>());
```

## Image uploads

`AddEditorJSStorage<TStorageOptions>` maps an anonymous upload endpoint - it has no built-in
authorization, so add your own before exposing it:

```csharp
builder.AddEditorJSStorage<MyStorageOptions>(options =>
{
    options.ConfigureEndpoint = route => route.RequireAuthorization();
});
```

## Localization

Validation messages (`Sitko.EditorJS`) come from an embedded `.resx` read directly via
`ResourceManager`, independent of whatever localization stack the host app has configured. The editor's
own UI strings (toolbar, tune labels, ...) come from an embedded `Resources/i18n.<culture>.json`
(`Sitko.EditorJS.Blazor`) matched against `CultureInfo.CurrentUICulture`; today that's `ru` plus
EditorJS's built-in English.

Both ship as **satellite resource assemblies**. If the app trims satellite resources to a specific set
of cultures (`<SatelliteResourceLanguages>`), make sure the cultures you need are in that list - the
default is "keep everything", but many apps narrow it.

## CDN script versions

Every EditorJS plugin script URL is pinned to a specific version instead of floating on `@latest`, so a
plugin release doesn't silently change the data format under an app that's already storing documents.
Bump them deliberately (`AddBlock<TBlock, TBlockOptions>(configure)` lets an app override
`options.ScriptUrl` per block without waiting on a new package version).
