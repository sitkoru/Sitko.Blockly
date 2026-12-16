using System.Text.Json;
using FluentValidation;
using KellermanSoftware.CompareNetObjects;
using Sitko.Blockly.Blazor.Extensions;
using Sitko.Blockly.Data.Entities;
using Sitko.Blockly.Json;
using Sitko.Blockly.Validation;
using Sitko.Core.Blazor.MudBlazorComponents;

namespace Sitko.Blockly.Demo.Client.Pages;

public class PostForm : BaseMudForm<Post>
{
    protected override Post? CreateEntitySnapshot(Post? entity) =>
        JsonSerializer.Deserialize<Post>(
            JsonSerializer.SerializeToUtf8Bytes(entity, BlocklyJsonExtensions.BlocklyJsonOptions),
            BlocklyJsonExtensions.BlocklyJsonOptions);

    protected override void ConfigureComparer(ComparisonConfig comparisonConfig)
    {
        base.ConfigureComparer(comparisonConfig);
        comparisonConfig.AddBlocklyCollectionMapping();
    }
}

public class PostFormValidator : AbstractBlocklyFormValidator<Post>
{
    public PostFormValidator(IEnumerable<IBlockDescriptor> blockDescriptors,
        IEnumerable<IBlockValidator> validators) : base(blockDescriptors, validators) =>
        RuleFor(f => f.Title).NotEmpty();
}
