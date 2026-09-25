using Microsoft.Extensions.DependencyInjection;
using Sitko.Blazor.ScriptInjector;

namespace Sitko.EditorJS.Blazor;

public static class ApplicationExtension
{
    public static IServiceCollection AddEditorJSBlazor(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScriptInjector();
        return serviceCollection;
    }
}
