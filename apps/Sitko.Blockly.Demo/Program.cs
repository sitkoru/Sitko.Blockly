using Sitko.Blockly.Demo;
using Sitko.Blockly.Demo.Client.Pages;
using Sitko.Blockly.Demo.Client.EditorJS;
using Sitko.Blockly.Demo.Components;
using Sitko.Blockly.Demo.Data;
using Sitko.Blockly.Data.Entities;
using FluentValidation;
using Sitko.Core.App.Localization;
using Sitko.Core.App.Web;
using Sitko.Core.Blazor.MudBlazor.Server;
using Sitko.Core.Blazor.Server;
using Sitko.Core.Db.Postgres;
using Sitko.Core.Repository.EntityFrameworkCore;
using Sitko.Core.Storage;
using Sitko.Core.Storage.FileSystem;
using Sitko.Core.Storage.Metadata.Postgres;
using Sitko.EditorJS.Storage.Server;
using Sitko.EditorJS.Blocks.Files;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.MudBlazor;
using Sitko.EditorJS.Blazor.Display;

var builder = WebApplication.CreateBuilder(args);
builder
    .AddSitkoCoreBlazorServer()
    .AddMudBlazorServer()
    // .AddMudBlazorBlockly(options =>
    // {
    //     options.AddBlocks<MudBlazorBlocklyModule>();
    // })
    .AddInteractiveWebAssembly()
    .AddJsonLocalization()
    .AddPostgresDatabase<BlocklyContext>()
    .AddEFRepositories<BlocklyContext>();

builder
    .AddSitkoCoreBlazorServer()
    .AddFileSystemStorage<BlocklyStorageOptions>()
    .AddPostgresStorageMetadata<BlocklyStorageOptions>();

builder.Services.AddEditorJSMudBlazor<StorageItem>()
    .AddBlock<DemoCustomBlock, DemoCustomBlockOptions>();
builder.Services.Configure<FilesBlockOptions<StorageItem>>(options => options.Config.UploadUrl = "/upload/attachment");
builder.Services.Configure<QuoteBlockOptions>(options => options.Config.UploadUrl = "/upload/file");
builder.Services.Configure<EditorJSDisplayOptions>(options =>
    options.Components[typeof(DemoCustomBlock)] = typeof(DemoCustomBlockComponent));
builder.Services.AddScoped<IValidator<Post>, PostFormValidator>();
builder.AddEditorJSStorage<BlocklyStorageOptions>(options =>
{
    options.UploadAttachmentRoute = "/upload/attachment";
    options.AllowedAttachmentMimeTypes =
        ["application/pdf", "text/plain", "application/zip", "application/vnd.openxmlformats-officedocument.wordprocessingml.document"];
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.ConfigureLocalization("ru-RU");

if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}

app.Use((context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    return next();
});

app.MapSitkoCoreBlazor<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Add).Assembly);

app.Run();
