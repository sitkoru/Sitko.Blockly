using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Demo.Client.Data;
using Sitko.Core.Blazor.Forms;
using Sitko.Core.Repository;

namespace Sitko.Blockly.Demo.Data;

internal sealed class RepositoryPostEditor(IServiceScopeFactory scopeFactory) : IPostEditor
{
    public async Task<Post?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var scope = scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Post, Guid>>();
        return await repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<FormSaveResult> AddAsync(Post post, CancellationToken cancellationToken = default)
    {
        using var scope = scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Post, Guid>>();
        var result = await repository.AddExternalAsync(post, cancellationToken);
        return new FormSaveResult(result.IsSuccess, result.ErrorsString);
    }

    public async Task<FormSaveResult> UpdateAsync(Post post, CancellationToken cancellationToken = default)
    {
        using var scope = scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IRepository<Post, Guid>>();
        var original = await repository.GetByIdAsync(post.Id, query => query.AsNoTracking(), cancellationToken);
        if (original is null)
        {
            return new FormSaveResult(false, $"Post {post.Id} not found.");
        }

        var updated = original with
        {
            Title = post.Title,
            Blocks = post.Blocks,
            SecondaryBlocks = post.SecondaryBlocks
        };
        var result = await repository.UpdateAsync(updated, original, cancellationToken);
        return new FormSaveResult(result.IsSuccess, result.ErrorsString);
    }
}
