namespace Sitko.EditorJS.Validation;

// Keys into Resources/EditorJSResources.resx, shared between EditorJSDataValidator and the resx files
// so a typo shows up as a compile error instead of a silently untranslated message.
public static class ValidatorConst
{
    public const string TextIsRequired = nameof(TextIsRequired);
    public const string ChooseMorePicture = nameof(ChooseMorePicture);
    public const string ChoosePicture = nameof(ChoosePicture);
    public const string ContentIsRequired = nameof(ContentIsRequired);
}
