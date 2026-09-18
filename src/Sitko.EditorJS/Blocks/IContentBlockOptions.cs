namespace Sitko.EditorJS.Blocks;

public interface IContentBlockOptions
{
    string ScriptUrl { get; }
    string ClassName { get; }
    object Config { get; }
}

public interface IContentBlockOptions<TBlock> : IContentBlockOptions where TBlock : ContentBlock;

public interface IContentBlockOptions<TBlock, out TConfig> : IContentBlockOptions<TBlock>
    where TConfig : ContentBlockConfig, new() where TBlock : ContentBlock
{
    new TConfig Config { get; }
}
