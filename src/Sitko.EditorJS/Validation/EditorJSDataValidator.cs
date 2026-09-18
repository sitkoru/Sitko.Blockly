using FluentValidation;
using Sitko.EditorJS.Blocks.Gallery;
using Sitko.EditorJS.Blocks.Header;
using Sitko.EditorJS.Blocks.Image;
using Sitko.EditorJS.Blocks.List;
using Sitko.EditorJS.Blocks.Paragraph;
using Sitko.EditorJS.Blocks.Quote;
using Sitko.EditorJS.Blocks.Table;
using Sitko.EditorJS.Data;

namespace Sitko.EditorJS.Validation;

// Validates the default block set. An app with its own blocks (or that wants to skip some of these
// rules) writes its own AbstractValidator<EditorJSData> instead of subclassing this one - a
// SetInheritanceValidator chain isn't meant to be extended piecemeal after construction.
public class EditorJSDataValidator<TImageData> : AbstractValidator<EditorJSData>
    where TImageData : class, new()
{
    public EditorJSDataValidator() =>
        RuleForEach(data => data.Blocks).SetInheritanceValidator(v => v
            .Add(new InlineValidator<ParagraphBlock>
            {
                i => i.RuleFor(b => b.Data.Text).NotEmpty().WithMessage(_ => T(ValidatorConst.TextIsRequired))
            })
            .Add(new InlineValidator<HeaderBlock>
            {
                i => i.RuleFor(b => b.Data.Text).NotEmpty().WithMessage(_ => T(ValidatorConst.TextIsRequired))
            })
            .Add(new InlineValidator<QuoteBlock>
            {
                i => i.RuleFor(b => b.Data.Text).NotEmpty().WithMessage(_ => T(ValidatorConst.TextIsRequired))
            })
            .Add(new InlineValidator<ListBlock>
            {
                i => i.RuleFor(b => b.Data.Items).NotEmpty().WithMessage(_ => T(ValidatorConst.ContentIsRequired))
            })
            .Add(new InlineValidator<TableBlock>
            {
                i => i.RuleFor(b => b.Data.Content).NotEmpty().WithMessage(_ => T(ValidatorConst.ContentIsRequired))
            })
            .Add(new InlineValidator<ImageBlock<TImageData>>
            {
                i => i.RuleFor(b => b.Data.File.Url).NotEmpty().WithMessage(_ => T(ValidatorConst.ChoosePicture))
            })
            .Add(new InlineValidator<GalleryBlock<TImageData>>
            {
                i => i.RuleFor(b => b.Data.Files).NotEmpty().WithMessage(_ => T(ValidatorConst.ChooseMorePicture))
            }));

    private static string T(string key) => EditorJSResources.T(key);
}
