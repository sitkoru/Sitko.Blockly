using FluentAssertions;
using Sitko.EditorJS.Blocks;
using Sitko.EditorJS.Blocks.Paragraph;

namespace Sitko.EditorJS.Tests;

[ContentBlock("paragraph")]
public record DuplicateKeyBlock : ContentBlock<ParagraphBlockData>;

public record DuplicateKeyBlockOptions : ContentBlockOptions<DuplicateKeyBlock>
{
    public override string ScriptUrl { get; set; } = "";
    public override string ClassName { get; set; } = "";
}

[Collection("Json")]
public class ContentBlocksRegistryTests
{
    [Fact]
    public void Register_SamePairTwice_IsNoOp()
    {
        ContentBlocksRegistry.Clear();
        ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();

        var register = () => ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();

        register.Should().NotThrow();
        ContentBlocksRegistry.GetKey<ParagraphBlock>().Should().Be("paragraph");
    }

    [Fact]
    public void Register_SameKeyDifferentType_Throws()
    {
        ContentBlocksRegistry.Clear();
        ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();

        var register = () => ContentBlocksRegistry.Register<DuplicateKeyBlock, DuplicateKeyBlockOptions>();

        register.Should().Throw<InvalidOperationException>().WithMessage("*paragraph*");
    }

    [Fact]
    public void TryGetKey_UnregisteredType_ReturnsFalse()
    {
        ContentBlocksRegistry.Clear();

        var found = ContentBlocksRegistry.TryGetKey(typeof(ParagraphBlock), out var key);

        found.Should().BeFalse();
        key.Should().BeNull();
    }

    [Fact]
    public void TryGetType_And_GetKey_RoundTrip()
    {
        ContentBlocksRegistry.Clear();
        ContentBlocksRegistry.Register<ParagraphBlock, ParagraphBlockOptions>();

        ContentBlocksRegistry.TryGetType("paragraph", out var type).Should().BeTrue();
        type.Should().Be(typeof(ParagraphBlock));
        ContentBlocksRegistry.GetKey(typeof(ParagraphBlock)).Should().Be("paragraph");
    }
}
