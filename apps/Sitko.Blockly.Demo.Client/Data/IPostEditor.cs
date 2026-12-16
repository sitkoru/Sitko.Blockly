using Sitko.Blockly.Data.Entities;
using Sitko.Core.Blazor.Forms;

namespace Sitko.Blockly.Demo.Client.Data;

public interface IPostEditor
{
    public Task<Post?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    public Task<FormSaveResult> AddAsync(Post post, CancellationToken cancellationToken = default);
    public Task<FormSaveResult> UpdateAsync(Post post, CancellationToken cancellationToken = default);
}
