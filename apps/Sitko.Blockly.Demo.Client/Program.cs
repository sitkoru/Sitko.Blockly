using FluentValidation;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Demo.Client;
using Sitko.Blockly.Demo.Client.Data;
using Sitko.Blockly.Demo.Client.Pages;
using Sitko.Blockly.MudBlazorComponents;
using Sitko.Core.App.Localization;
using Sitko.Core.Blazor.MudBlazorComponents;
using Sitko.Core.Blazor.Wasm;
using Sitko.Core.Storage.Remote;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
var baseAddress = new Uri(builder.HostEnvironment.BaseAddress);
builder.Services.AddHttpClient<IPostEditor, HttpPostEditor>(httpClient => httpClient.BaseAddress = baseAddress);
builder.Services.AddScoped<IValidator<Post>, PostFormValidator>();

builder
    .AddSitkoCoreBlazorWasm()
    .AddMudBlazor()
    .AddMudBlazorBlockly(static options => options.AddBlocks<MudBlazorBlocklyModule>())
    .AddJsonLocalization(options => options.AddDefaultResource<Add>())
    .AddRemoteStorage<RemoteStorageOptions>();

builder.ConfigureLocalization("ru-RU");

await builder.RunApplicationAsync();
