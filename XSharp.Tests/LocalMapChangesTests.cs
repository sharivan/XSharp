using System.Text.Json;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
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

    [Fact]
    public void DoorAppliesColumnMajorMapsAcrossSceneBoundaryBeforeCallbacks()
    {
        var world = new World(2, 2);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine.Object, world);
        var fg = world.ForegroundLayout;
        var maps = Enumerable.Range(0, 7).Select(_ => fg.AddMap()).ToArray();
        var scene = fg.AddScene();
        var block = fg.AddBlock();
        for (int row = 0; row < 2; row++)
            for (int col = 0; col < 2; col++)
                block[row, col] = maps[0];
        scene[0, 0] = scene[0, 7] = scene[1, 0] = scene[1, 7] = block;
        fg.SetScene((0, 0), scene);
        fg.SetScene((256, 0), scene);
        var door = new BossDoor { Origin = (248, 23) };
        var properties = JsonSerializer.SerializeToElement(new
        {
            OpeningMaps = maps.Skip(1).Select(m => m.ID).ToArray(),
            ClosingMaps = Enumerable.Repeat(maps[0].ID, 6).ToArray()
        });
        door.ApplyLevelProperties(EntitySchema.ReadProperties(EntitySchema.Describe("boss_door", typeof(BossDoor)), properties));
        Assert.Throws<ArgumentException>(() => door.OpeningMaps = [1, 2]);
        var opened = false;
        door.OpeningEvent += _ =>
        {
            for (int i = 0; i < 6; i++)
                Assert.Same(maps[opened && i == 0 ? 6 : i + 1], fg.GetMapFrom((240 + i / 3 * 16, i % 3 * 16)));
            opened = true;
        };
        door.OnStartClosed(completedClosing: false);
        Assert.Same(maps[0], fg.GetMapFrom((240, 0)));
        door.OnStartOpening();
        Assert.True(opened);
        Assert.Same(maps[0], fg.GetMapFrom((0, 0)));
        fg.SetMapLocal((240, 0), maps[6]);
        door.OnStartClosed(completedClosing: true);
        for (int i = 0; i < 6; i++)
            Assert.Same(maps[0], fg.GetMapFrom((240 + i / 3 * 16, i % 3 * 16)));
        door.OnStartOpening();
        Assert.Same(maps[6], fg.GetMapFrom((240, 0)));
    }

    [Fact]
    public void AuthoredDoorCapturesTheLiveFloorAndCanWaitOpenWithoutAPlayer()
    {
        var world = new World(2, 2);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine.Object, world);
        var fg = world.ForegroundLayout;
        var floor = fg.AddMap(CollisionData.SOLID);
        var panel = fg.AddMap(CollisionData.DOOR);
        fg.SetMapLocal((16, 16), floor);
        var door = new BossDoor
        {
            Origin = (24, 39), AutoCross = false,
            ClosingMaps = Enumerable.Repeat((ushort) panel.ID, 6).ToArray()
        };
        int opened = 0, closed = 0;
        door.Opened += _ => opened++;
        door.Closed += _ => closed++;
        door.OnStartClosed(false);
        Assert.Equal(0, closed);
        Assert.Same(panel, fg.GetMapFrom((16, 16)));
        Assert.Same(panel, fg.GetMapFrom((32, 48)));
        door.OnStartOpening();
        door.OnStartPlayerCrossing();
        for (int frame = 0; frame <= 180; frame++)
            door.OnPlayerCrossing(frame);
        Assert.Equal(1, opened);
        Assert.Same(floor, fg.GetMapFrom((16, 16)));
        Assert.Null(fg.GetMapFrom((32, 48)));
        door.OnEndClosing();
        door.OnStartClosed(true);
        Assert.Equal(1, closed);
        Assert.Same(panel, fg.GetMapFrom((32, 48)));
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
