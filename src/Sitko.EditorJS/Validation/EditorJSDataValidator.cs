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

public class EditorJSDataValidator<TImageData> : AbstractValidator<EditorJSData>
    where TImageData : class, new()
{
    public EditorJSDataValidator() =>
        RuleForEach(data => data.Blocks).SetInheritanceValidator(v => v
            .Add(new InlineValidator<ParagraphBlock>
            {
                i => i.RuleFor(b => b.Data.Text)
                    .NotEmpty().WithMessage(_ => T("ParagraphTextIsRequired"))
            })
            .Add(new InlineValidator<HeaderBlock>
            {
                i => i.RuleFor(b => b.Data.Text)
                    .NotEmpty().WithMessage(_ => T("HeaderTextIsRequired"))
            })
            .Add(new InlineValidator<QuoteBlock>
            {
                i => i.RuleFor(b => b.Data.Text)
                    .NotEmpty().WithMessage(_ => T("QuoteTextIsRequired"))
            })
            .Add(new InlineValidator<ListBlock>
            {
                i => i.RuleFor(b => b.Data.Items)
                    .NotEmpty().WithMessage(_ => T("ListItemsAreRequired"))
            })
            .Add(new InlineValidator<TableBlock>
            {
                i => i.RuleFor(b => b.Data.Content)
                    .NotEmpty().WithMessage(_ => T("TableRowsAreRequired"))
            })
            .Add(new InlineValidator<ImageBlock<TImageData>>
            {
                i => i.RuleFor(b => b.Data.File.Url)
                    .NotEmpty().WithMessage(_ => T("ImageIsRequired"))
            })
            .Add(new InlineValidator<GalleryBlock<TImageData>>
            {
                i => i.RuleFor(b => b.Data.Files)
                    .NotEmpty().WithMessage(_ => T("GalleryImageIsRequired"))
            }));

    private static string T(string key) => EditorJSResources.T(key);
}
