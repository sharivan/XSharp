using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class LocalMapChangesTests : IDisposable
{
    private readonly BaseEngine previous = BaseEngine.Engine;
    private readonly Mock<BaseEngine> engine = new();
    private readonly Layout layout;
    private readonly Map first, second;
    private readonly Block template;
    private readonly Scene source;

    public LocalMapChangesTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine.Object);
        engine.Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        layout = new Mock<Layout>(2, 2).Object;
        first = layout.AddMap(CollisionData.SOLID);
        second = layout.AddMap(CollisionData.NONE);
        template = layout.AddBlock();
        for (int row = 0; row < XSharp.Engine.Consts.SIDE_MAPS_PER_BLOCK; row++)
            for (int col = 0; col < XSharp.Engine.Consts.SIDE_MAPS_PER_BLOCK; col++)
                template[row, col] = first;
        source = layout.AddScene();
        source[0, 0] = source[0, 1] = template;
        layout.SetScene((0, 0), source);
        layout.SetScene((256, 0), source);
    }

    [Fact]
    public void LocalPatchIsolatesSharedSceneAndBlockAndLeavesOtherPlacedCellsUntouched()
    {
        layout.SetMapLocal((0, 0), second);
        Assert.Same(second, layout.GetMapFrom((0, 0)));
        Assert.Same(first, layout.GetMapFrom((16, 0)));
        Assert.Same(first, layout.GetMapFrom((32, 0)));
        Assert.Same(first, layout.GetMapFrom((256, 0)));
        Assert.Same(first, template[0, 0]);
        Assert.Same(template, source[0, 0]);
        Assert.NotSame(source, layout.GetSceneFrom(new Vector(0, 0)));
        Assert.Same(source, layout.GetSceneFrom(new Vector(256, 0)));
        Assert.Same(second, layout.GetMapByID(second.ID));
    }

    [Fact]
    public void RenderedSceneBuildsOneIsolatedMeshThenRefreshesOnlyItsChangedBlocks()
    {
        typeof(Scene).GetProperty(nameof(Scene.Tessellated))!.SetValue(source, true);
        layout.SetMapLocal((0, 0), second);
        var copy = layout.GetSceneFrom(new Vector(0, 0));
        Assert.True(copy.Tessellated);
        Mock.Get(copy).Protected().Verify("TesselateImpl", Times.Once());
        layout.SetMapLocal((32, 0), second);
        Mock.Get(copy).Protected().Verify("TesselateImpl", Times.Once());
        Mock.Get(copy).Protected().Verify("RefreshLayersImpl", Times.Once(), ItExpr.IsAny<int>(), ItExpr.IsAny<int>(), ItExpr.IsAny<int>(), ItExpr.IsAny<int>());
        Assert.True(source.Tessellated);
        Assert.Same(first, template[0, 0]);
    }

    [Fact]
    public void RestoringEmptyStateRestoresTemplatesAndRepeatedRestoresReuseDerivedRegistries()
    {
        layout.SetMapLocal((0, 0), second);
        layout.SetMapLocal((32, 0), null!);
        string state = layout.CaptureMapChanges();
        int scenes = Count("sceneList"), blocks = Count("blockList");
        for (int i = 0; i < 8; i++)
        {
            layout.RestoreMapChanges("[]");
            Assert.Same(source, layout.GetSceneFrom(new Vector(0, 0)));
            Assert.Same(first, layout.GetMapFrom((0, 0)));
            layout.RestoreMapChanges(state);
            Assert.Equal(state, layout.CaptureMapChanges());
            Assert.Same(second, layout.GetMapFrom((0, 0)));
            Assert.Null(layout.GetMapFrom((32, 0)));
            Assert.Equal(scenes, Count("sceneList"));
            Assert.Equal(blocks, Count("blockList"));
        }
    }

    [Theory]
    [InlineData("[{\"Row\":0,\"Col\":0,\"Map\":9999}]")]
    [InlineData("[{\"Row\":-1,\"Col\":0,\"Map\":0}]")]
    [InlineData("[{\"Row\":0,\"Col\":9999,\"Map\":0}]")]
    [InlineData("[{\"Row\":0,\"Col\":0,\"Map\":-2}]")]
    [InlineData("[{\"Row\":0,\"Col\":0,\"Map\":0},{\"Row\":0,\"Col\":0,\"Map\":1}]")]
    public void InvalidSavedChangesAreRejectedBeforeChangingTheLiveLayout(string invalid)
    {
        layout.SetMapLocal((0, 0), second);
        string before = layout.CaptureMapChanges();
        Assert.Throws<InvalidDataException>(() => layout.RestoreMapChanges(invalid));
        Assert.Equal(before, layout.CaptureMapChanges());
        Assert.Same(second, layout.GetMapFrom((0, 0)));
    }

    [Fact]
    public void PatchCoordinatesAndReplacementMapMustBelongToTheLayout()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => layout.SetMapLocal((-0.5, 0), second));
        Assert.Throws<ArgumentOutOfRangeException>(() => layout.SetMapLocal((512, 0), second));
        var other = new Mock<Layout>(1, 1).Object;
        var foreign = other.AddMap();
        Assert.Throws<ArgumentException>(() => layout.SetMapLocal((0, 0), foreign));
        Assert.Equal("[]", layout.CaptureMapChanges());
    }

    private int Count(string field)
    {
        return ((System.Collections.ICollection) typeof(Layout).GetField(field,
        BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(layout)!).Count;
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous);
    }
}
