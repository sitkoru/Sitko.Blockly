using AntDesign;
using Bunit;
using Moq;
using Microsoft.Extensions.DependencyInjection;
using Sitko.Blockly.AntDesignComponents.Display;
using Sitko.Blockly.AntDesignComponents.Display.Blocks;
using Sitko.Blockly.Blocks;
using Sitko.Core.Storage;
using Xunit;

namespace Sitko.Blockly.Tests;

public class GalleryAutoplayTests
{
    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 2)]
    public void PassesAutoplayToCarousel(bool specifyAutoplay, int seconds)
    {
        using var context = new Bunit.TestContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        _ = context.Services.AddAntDesign();
        var storage = new Mock<IStorage>();
        _ = storage.Setup(x => x.PublicUri(It.IsAny<StorageItem>())).Returns(new Uri("https://example.com/image.jpg"));
        var block = new GalleryBlock();
        block.Pictures.Add(new StorageItem("one.jpg"));
        block.Pictures.Add(new StorageItem("two.jpg"));
        var rendered = context.RenderComponent<AntGalleryBlockComponent>(parameters =>
        {
            _ = parameters.Add(x => x.Block, block)
                .Add(x => x.Options, new AntDesignBlocklyListOptions(storage: storage.Object));
            if (specifyAutoplay)
            {
                _ = parameters.Add(x => x.Autoplay, TimeSpan.FromSeconds(2));
            }
        });
        try
        {
            Assert.Equal(TimeSpan.FromSeconds(seconds), rendered.FindComponent<Carousel>().Instance.Autoplay);
        }
        finally
        {
            // AntDesign 0.20.4 освобождает таймер только при повторной установке параметров.
            rendered.SetParametersAndRender(parameters => parameters.Add(x => x.Autoplay, TimeSpan.Zero));
        }
    }
}
