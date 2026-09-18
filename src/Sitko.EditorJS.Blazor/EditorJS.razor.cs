using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;
using Sitko.Blazor.ScriptInjector;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Configuration;
using Sitko.EditorJS.Data;

namespace Sitko.EditorJS.Blazor;

public partial class EditorJS : InputBase<EditorJSData>, IAsyncDisposable
{
    private DotNetObjectReference<EditorJS>? instance;

    // What the client currently has - lets OnParametersSetAsync tell "value changed under us
    // externally (e.g. a form Reset)" apart from "value changed because the editor itself saved it".
    private EditorJSData? lastSentData;

    [Inject] protected AntiforgeryStateProvider AntiForgery { get; set; } = null!;
    [Inject] protected IScriptInjector ScriptInjector { get; set; } = null!;
    [Inject] protected IEnumerable<EditorJSTool> Tools { get; set; } = null!;
    [Inject] protected IOptions<EditorJSOptions> EditorJSOptions { get; set; } = null!;
    [Inject] protected IJSRuntime JsRuntime { get; set; } = null!;

    public Guid Id { get; } = Guid.NewGuid();

    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        instance?.Dispose();
        try
        {
            await JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.destroy", Id.ToString());
        }
        catch (JSDisconnectedException)
        {
            // circuit is already gone - nothing left to clean up client-side
        }
    }

    protected override async Task OnParametersSetAsync()
    {
        await base.OnParametersSetAsync();
        if (instance is not null && !ReferenceEquals(CurrentValue, lastSentData))
        {
            lastSentData = CurrentValue;
            await JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.render", Id.ToString(), CurrentValue);
        }
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (firstRender)
        {
            instance = DotNetObjectReference.Create(this);

            var injectRequests = new List<InjectRequest>
            {
                ScriptInjectRequest.FromUrl("SitkoEditorJS", "_content/Sitko.EditorJS.Blazor/EditorJS.razor.js",
                    InjectScope.Scoped),
                ScriptInjectRequest.FromUrl("editorjs", EditorJSOptions.Value.EditorJSScriptUrl, InjectScope.Scoped)
            };
            foreach (var tool in Tools)
            {
                injectRequests.Add(ScriptInjectRequest.FromUrl($"editorjs-{tool.Key}", tool.ScriptUrl,
                    InjectScope.Scoped));
            }

            await ScriptInjector.InjectAsync(injectRequests, InitializeEditorAsync);
        }
    }

    private async Task InitializeEditorAsync(CancellationToken cancellationToken)
    {
        lastSentData = CurrentValue;
        var toolsPayload = Tools.Select(tool => new { tool.Key, tool.ClassName, tool.Config });
        await JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.init", cancellationToken, Id.ToString(), instance,
            CurrentValue, toolsPayload, GetI18n(), AntiForgery.GetAntiforgeryToken()?.Value);
    }

    // Looks for an embedded Resources/i18n.<culture>.json (e.g. i18n.ru.json) matching the current
    // UI culture. No match (including English, EditorJS's own default) means no i18n override.
    private static JsonElement? GetI18n()
    {
        var culture = CultureInfo.CurrentUICulture;
        using var stream = GetI18nStream(culture.Name) ?? GetI18nStream(culture.TwoLetterISOLanguageName);
        return stream is null ? null : JsonSerializer.Deserialize<JsonElement>(stream);
    }

    private static Stream? GetI18nStream(string cultureName) =>
        typeof(EditorJS).Assembly.GetManifestResourceStream($"Sitko.EditorJS.Blazor.Resources.i18n.{cultureName}.json");

    [JSInvokable]
    public Task OnSave(EditorJSData data)
    {
        lastSentData = data;
        CurrentValue = data;
        StateHasChanged();
        return Task.CompletedTask;
    }

    protected override bool TryParseValueFromString(string? value, out EditorJSData result,
        out string validationErrorMessage)
    {
        result = default!;
        validationErrorMessage = "";
        return false;
    }
}
