using Devoctomy.Blazwiz.Sync.Interfaces;
using Devoctomy.Blazwiz.UI.Sync.Components;
using Devoctomy.Blazwiz.UI.Sync.ViewModels;
using Microsoft.Extensions.Time.Testing;
using Moq;

namespace Devoctomy.Blazwiz.UI.Sync.UnitTests.Components;

public class FileHistoryComponentsTests
{
    private readonly TestText testText = new();

    [Fact]
    public void GivenANewPicker_WhenReadingIdPrefix_ThenItIsFileHistory()
    {
        // Arrange
        var sut = new FileHistoryPicker();

        // Act
        var idPrefix = sut.IdPrefix;

        // Assert
        Assert.Equal("file-history", idPrefix);
    }

    [Fact]
    public void GivenAPicker_WhenParametersAreSet_ThenItKeepsThem()
    {
        // Arrange
        var model = CreateModel();

        // Act
        var sut = new TestFileHistoryPicker(model, "doc-history");

        // Assert
        Assert.Same(model, sut.Model);
        Assert.Equal("doc-history", sut.IdPrefix);
    }

    [Fact]
    public void GivenANewBar_WhenReadingIdPrefix_ThenItIsFileHistory()
    {
        // Arrange
        var sut = new FileHistoryBar();

        // Act
        var idPrefix = sut.IdPrefix;

        // Assert
        Assert.Equal("file-history", idPrefix);
    }

    [Fact]
    public void GivenABar_WhenParametersAreSet_ThenItKeepsThem()
    {
        // Arrange
        var model = CreateModel();

        // Act
        var sut = new TestFileHistoryBar(model, "doc-history");

        // Assert
        Assert.Same(model, sut.Model);
        Assert.Equal("doc-history", sut.IdPrefix);
    }

    private FileHistoryViewModel CreateModel() =>
        new(new Mock<ISyncFileHistoryService>().Object, new Mock<IConnectivityService>().Object, testText.Sync, testText.Errors, new FakeTimeProvider());

    // Parameters are set from inside the component, as the renderer does (BL0005).
    private sealed class TestFileHistoryPicker : FileHistoryPicker
    {
        public TestFileHistoryPicker(FileHistoryViewModel model, string idPrefix)
        {
            Model = model;
            IdPrefix = idPrefix;
        }
    }

    private sealed class TestFileHistoryBar : FileHistoryBar
    {
        public TestFileHistoryBar(FileHistoryViewModel model, string idPrefix)
        {
            Model = model;
            IdPrefix = idPrefix;
        }
    }
}
