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
    private EditorJSData? lastSentData;
    private bool initialized;
    private static readonly JsonSerializerOptions SaveOptions = new(JsonSerializerDefaults.Web);

    [Inject] protected AntiforgeryStateProvider AntiForgery { get; set; } = null!;
    [Inject] protected IScriptInjector ScriptInjector { get; set; } = null!;
    [Inject] protected IEnumerable<EditorJSTool> Tools { get; set; } = null!;
    [Inject] protected IOptions<EditorJSOptions> EditorJSOptions { get; set; } = null!;
    [Inject] protected IJSRuntime JsRuntime { get; set; } = null!;

    public Guid Id { get; } = Guid.NewGuid();

    public Task FlushAsync() => initialized
        ? JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.flush", Id.ToString()).AsTask()
        : Task.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        GC.SuppressFinalize(this);
        ((IDisposable)this).Dispose();
        if (instance is null)
        {
            return;
        }

        instance.Dispose();
        try
        {
            await JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.destroy", Id.ToString());
        }
        catch (JSDisconnectedException)
        {
        }
        catch (InvalidOperationException)
        {
        }
    }

    protected override async Task OnParametersSetAsync()
    {
        await base.OnParametersSetAsync();
        if (initialized && !ReferenceEquals(CurrentValue, lastSentData))
        {
            lastSentData = CurrentValue;
            await JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.render", Id.ToString(),
                CurrentValue ?? new EditorJSData());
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
                ScriptInjectRequest.FromUrl("SitkoEditorJS", "_content/Sitko.EditorJS.Blazor/EditorJS.razor.js?v=blocks-3",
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
            CurrentValue ?? new EditorJSData(), toolsPayload, GetI18n(), AntiForgery.GetAntiforgeryToken()?.Value);
        initialized = true;

        if (!ReferenceEquals(CurrentValue, lastSentData))
        {
            lastSentData = CurrentValue;
            await JsRuntime.InvokeVoidAsync("window.SitkoEditorJS.render", Id.ToString(),
                CurrentValue ?? new EditorJSData());
        }
    }

    private static JsonElement? GetI18n()
    {
        var culture = CultureInfo.CurrentUICulture;
        using var stream = GetI18nStream(culture.Name) ?? GetI18nStream(culture.TwoLetterISOLanguageName);
        return stream is null ? null : JsonSerializer.Deserialize<JsonElement>(stream);
    }

    private static Stream? GetI18nStream(string cultureName) =>
        typeof(EditorJS).Assembly.GetManifestResourceStream($"Sitko.EditorJS.Blazor.Resources.i18n.{cultureName}.json");

    [JSInvokable]
    public async Task OnSave(IJSStreamReference dataStream)
    {
        await using var reference = dataStream;
        await using var stream = await dataStream.OpenReadStreamAsync(maxAllowedSize: 4 * 1024 * 1024);
        var data = await JsonSerializer.DeserializeAsync<EditorJSData>(stream, SaveOptions);
        if (data is null)
        {
            return;
        }

        lastSentData = data;
        if (!ReferenceEquals(Value, data))
        {
            Value = data;
            await ValueChanged.InvokeAsync(data);
            EditContext?.NotifyFieldChanged(FieldIdentifier);
        }
        StateHasChanged();
    }

    protected override bool TryParseValueFromString(string? value, out EditorJSData result,
        out string validationErrorMessage)
    {
        result = default!;
        validationErrorMessage = "";
        return false;
    }
}
