using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Sitko.Blockly.Demo.Client;
using Sitko.Blockly.Demo.Client.Data.Repositories;
using Sitko.Blockly.Demo.Client.EditorJS;
using Sitko.Core.App.Localization;
using Sitko.Core.Blazor.MudBlazorComponents;
using Sitko.Core.Blazor.Wasm;
using Sitko.Core.Repository.Remote;
using Sitko.Core.Repository.Remote.Wasm;
using Sitko.Core.Storage;
using Sitko.Core.Storage.Remote;
using Sitko.EditorJS.MudBlazor;
using Sitko.EditorJS.Blazor.Display;
using Sitko.EditorJS.Blocks.Files;
using Sitko.EditorJS.Blocks.Quote;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder
    .AddSitkoCoreBlazorWasm()
    .AddMudBlazor()
    // .AddMudBlazorBlockly(options =>
    // {
    //     options.AddBlocks<MudBlazorBlocklyModule>();
    // })
    .AddJsonLocalization(options => options.AddDefaultResource<Index>())
    .AddRemoteStorage<RemoteStorageOptions>((context, options) =>
    {
        context.Configuration.Bind("Storage:Remote:DigitClubRemoteStorageOptions");
    })
    .AddRemoteRepositories(options =>
    {
        options.AddRepository<PostRemoteRepository>();
    })
    .AddWasmHttpRepositoryTransport((context, options) =>
    {
        context.Configuration.Bind(context.IsDevelopment() ? "HttpRoutes:Development" : "HttpRoutes:Production");
    });

builder.Services.AddEditorJSMudBlazor<StorageItem>()
    .AddBlock<DemoCustomBlock, DemoCustomBlockOptions>();
builder.Services.Configure<FilesBlockOptions<StorageItem>>(options => options.Config.UploadUrl = "/upload/attachment");
builder.Services.Configure<QuoteBlockOptions>(options => options.Config.UploadUrl = "/upload/file");
builder.Services.Configure<EditorJSDisplayOptions>(options =>
    options.Components[typeof(DemoCustomBlock)] = typeof(DemoCustomBlockComponent));
// builder.Services.AddEditorJSBlocks();

builder.ConfigureLocalization("ru-RU");

await builder.RunApplicationAsync();
