using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Sitko.EditorJS.Blocks;

namespace Sitko.EditorJS.Configuration;

internal class EditorJSBuilder : IEditorJSBuilder
{
    private readonly IServiceCollection serviceCollection;

    public EditorJSBuilder(IServiceCollection serviceCollection)
    {
        this.serviceCollection = serviceCollection;
        serviceCollection.AddOptions<EditorJSOptions>();
    }

    public IEditorJSBuilder AddBlock<TBlock, TBlockOptions>(Action<IConfiguration, TBlockOptions>? configure = null)
        where TBlock : ContentBlock where TBlockOptions : class, IContentBlockOptions<TBlock>
    {
        serviceCollection.AddOptions<TBlockOptions>().PostConfigure<IConfiguration>((options,
            configuration) =>
        {
            configure?.Invoke(configuration, options);
        });
        serviceCollection.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<TBlockOptions>>().Value;
            return new EditorJSTool(ContentBlocksRegistry.GetKey<TBlock>(), options.ScriptUrl, options.ClassName,
                options.Config);
        });
        ContentBlocksRegistry.Register<TBlock, TBlockOptions>();
        return this;
    }

    public IEditorJSBuilder AddInlineTool<TTool, TToolOptions>(Action<IConfiguration, TToolOptions>? configure = null)
        where TTool : ContentBlock where TToolOptions : class, IContentBlockOptions<TTool>
    {
        var key = ContentBlocksRegistry.GetAttributeKey<TTool>();
        serviceCollection.AddOptions<TToolOptions>().PostConfigure<IConfiguration>((options,
            configuration) =>
        {
            configure?.Invoke(configuration, options);
        });
        serviceCollection.AddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<TToolOptions>>().Value;
            return new EditorJSTool(key, options.ScriptUrl, options.ClassName, options.Config);
        });
        return this;
    }
}
