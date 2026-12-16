using System.Net;
using System.Net.Http.Json;
using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Json;
using Sitko.Core.Blazor.Forms;

namespace Sitko.Blockly.Demo.Client.Data;

internal sealed class HttpPostEditor(HttpClient httpClient) : IPostEditor
{
    private const string PostsPath = "api/Post";

    public async Task<Post?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync($"{PostsPath}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        _ = response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Post>(BlocklyJsonExtensions.BlocklyJsonOptions,
            cancellationToken);
    }

    public async Task<FormSaveResult> AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(PostsPath, post, BlocklyJsonExtensions.BlocklyJsonOptions,
            cancellationToken);
        return await ReadSaveResultAsync(response, cancellationToken);
    }

    public async Task<FormSaveResult> UpdateAsync(Post post, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"{PostsPath}/{post.Id}", post,
            BlocklyJsonExtensions.BlocklyJsonOptions, cancellationToken);
        return await ReadSaveResultAsync(response, cancellationToken);
    }

    private static async Task<FormSaveResult> ReadSaveResultAsync(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        _ = response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<FormSaveResult>(cancellationToken) ??
               throw new InvalidOperationException("The posts API returned an empty save result.");
    }
}
