using FluentValidation;
using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Validation;
using Sitko.Core.App.Json;
using Sitko.Core.Blazor.Forms;
using Sitko.Core.Blazor.MudBlazorComponents;
using Sitko.Core.Repository;
using Sitko.Core.Storage;
using Sitko.EditorJS.Validation;

namespace Sitko.Blockly.Demo.Client.Pages;

public class PostForm : BaseMudRepositoryForm<Post, Guid, IRepository<Post, Guid>>
{
    protected override Task<FormChange[]> DetectChangesAsync(Post entity)
    {
        if (IsNew || EntitySnapshot is null)
        {
            return Task.FromResult<FormChange[]>([]);
        }

        var original = JsonHelper.SerializeWithMetadata(EntitySnapshot);
        var current = JsonHelper.SerializeWithMetadata(CreateEntitySnapshot(entity)!);
        return Task.FromResult<FormChange[]>(original == current
            ? []
            : [new FormChange(nameof(Post), EntitySnapshot, entity, "Saved", "Modified")]);
    }
}

public class PostFormValidator : AbstractBlocklyFormValidator<Post>
{
    public PostFormValidator(IEnumerable<IBlockDescriptor> blockDescriptors,
        IEnumerable<IBlockValidator> validators) : base(blockDescriptors, validators)
    {
        RuleFor(f => f.Title).NotEmpty();
        RuleFor(f => f.EditorJSBlocks).SetValidator(new EditorJSDataValidator<StorageItem>());
    }
}
