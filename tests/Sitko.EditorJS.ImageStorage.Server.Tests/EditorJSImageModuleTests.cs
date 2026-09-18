using FluentAssertions;
using Sitko.Core.Storage;

namespace Sitko.EditorJS.Image.Tests;

public class TestStorageOptions : StorageOptions;

public class EditorJSImageModuleTests
{
    private const long MaxFileSize = 1024;

    [Theory]
    [InlineData("image/png", 100, true)]
    [InlineData("image/jpeg", MaxFileSize, true)]
    [InlineData(null, 100, false)]
    [InlineData("", 100, false)]
    [InlineData("application/pdf", 100, false)]
    [InlineData("text/html", 100, false)]
    [InlineData("image/png", 0, false)]
    [InlineData("image/png", MaxFileSize + 1, false)]
    public void IsValidUpload_ReturnsExpected(string? contentType, long length, bool expected) =>
        EditorJSImageModule<TestStorageOptions>.IsValidUpload(contentType, length, MaxFileSize).Should().Be(expected);
}
