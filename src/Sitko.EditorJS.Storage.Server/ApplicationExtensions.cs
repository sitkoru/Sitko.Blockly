using JetBrains.Annotations;
using Microsoft.Extensions.Hosting;
using Sitko.Core.App;
using Sitko.Core.Storage;

namespace Sitko.EditorJS.Storage.Server;

[PublicAPI]
public static class ApplicationExtensions
{
    public static IHostApplicationBuilder AddEditorJSStorage<TStorageOptions>(
        this IHostApplicationBuilder hostApplicationBuilder,
        Action<IApplicationContext, EditorJSStorageModuleOptions<TStorageOptions>> configure, string? optionsKey = null)
        where TStorageOptions : StorageOptions
    {
        hostApplicationBuilder.GetSitkoCore<ISitkoCoreApplicationBuilder>()
            .AddEditorJSStorage(configure, optionsKey);
        return hostApplicationBuilder;
    }

    public static IHostApplicationBuilder AddEditorJSStorage<TStorageOptions>(
        this IHostApplicationBuilder hostApplicationBuilder,
        Action<EditorJSStorageModuleOptions<TStorageOptions>>? configure = null, string? optionsKey = null)
        where TStorageOptions : StorageOptions
    {
        hostApplicationBuilder.GetSitkoCore<ISitkoCoreApplicationBuilder>()
            .AddEditorJSStorage(configure, optionsKey);
        return hostApplicationBuilder;
    }

    public static ISitkoCoreApplicationBuilder AddEditorJSStorage<TStorageOptions>(
        this ISitkoCoreApplicationBuilder applicationBuilder,
        Action<IApplicationContext, EditorJSStorageModuleOptions<TStorageOptions>> configure,
        string? configKey = null) where TStorageOptions : StorageOptions
    {
        applicationBuilder
            .AddModule<EditorJSStorageModule<TStorageOptions>, EditorJSStorageModuleOptions<TStorageOptions>>(configure,
                configKey);
        return applicationBuilder;
    }

    public static ISitkoCoreApplicationBuilder AddEditorJSStorage<TStorageOptions>(
        this ISitkoCoreApplicationBuilder applicationBuilder,
        Action<EditorJSStorageModuleOptions<TStorageOptions>>? configure = null, string? configKey = null)
        where TStorageOptions : StorageOptions
    {
        applicationBuilder
            .AddModule<EditorJSStorageModule<TStorageOptions>, EditorJSStorageModuleOptions<TStorageOptions>>(configure,
                configKey);
        return applicationBuilder;
    }
}
