using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Demo;
using Sitko.Blockly.Demo.Client.Data;
using Sitko.Blockly.Demo.Client.Pages;
using Sitko.Blockly.Demo.Components;
using Sitko.Blockly.Demo.Data;
using Sitko.Blockly.Json;
using Sitko.Blockly.MudBlazorComponents;
using Sitko.Core.App.Localization;
using Sitko.Core.App.Web;
using Sitko.Core.Blazor.MudBlazor.Server;
using Sitko.Core.Blazor.Server;
using Sitko.Core.Db.Postgres;
using Sitko.Core.Repository.EntityFrameworkCore;
using Sitko.Core.Storage.FileSystem;
using Sitko.Core.Storage.Metadata.Postgres;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<IPostEditor, RepositoryPostEditor>();
builder.Services.AddScoped<IValidator<Post>, PostFormValidator>();
builder.Services.Configure<JsonOptions>(static options =>
    options.JsonSerializerOptions.Converters.Add(new ContentBlockJsonConverter()));

builder
    .AddSitkoCoreBlazorServer()
    .AddMudBlazorServer()
    .AddMudBlazorBlockly(static options => options.AddBlocks<MudBlazorBlocklyModule>())
    .AddInteractiveWebAssembly()
    .AddJsonLocalization()
    .AddPostgresDatabase<BlocklyContext>()
    .AddEFRepositories<BlocklyContext>();

builder
    .AddSitkoCoreBlazorServer()
    .AddFileSystemStorage<BlocklyStorageOptions>()
    .AddPostgresStorageMetadata<BlocklyStorageOptions>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.ConfigureLocalization("ru-RU");

app.MapStaticAssets();
app.MapSitkoCoreBlazor<App>(enableWasmDebug: app.Environment.IsDevelopment())
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(Add).Assembly);

app.Run();
