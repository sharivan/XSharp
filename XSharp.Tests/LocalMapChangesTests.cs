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

    public sealed class BlockSprite : XSharp.Engine.Entities.Sprite
    {
        protected override Box GetHitbox() => new Box(0, 0, 7, 9);
    }

    private World CreateWorld()
    {
        var world = new World(2, 2);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine.Object, world);
        return world;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RemoveOverlappingWorldSpritesInEitherOrder(bool lowerFirst)
    {
        var grid = CreateWorld().ForegroundLayout;
        var floor = grid.AddMap(CollisionData.SOLID);
        var lower = grid.AddMap(CollisionData.NONE);
        var upper = grid.AddMap(CollisionData.SOLID);
        grid.SetMapLocal((240, 0), floor);
        var a = new BlockSprite { Alive = true, Origin = (240, 0), WorldMaps = [(ushort) lower.ID, (ushort) lower.ID], WorldMapColumns = 2 };
        var b = new BlockSprite { Alive = true, Origin = (240, 0), WorldMaps = [(ushort) upper.ID] };
        int transitions = 0;
        a.MovedToWorld += source => { Assert.Same(a, source); transitions++; };
        a.RestoredFromWorld += source => { Assert.Same(a, source); transitions++; };
        a.MakeSolid();
        a.MoveToWorld();
        a.MoveToWorld();
        Assert.False(engine.Object.CanUpdateGameplayEntity(a));
        Assert.Equal(CollisionData.NONE, a.CollisionData);
        b.MoveToWorld();
        grid.SetMapLocal((240, 0), null!);
        Assert.Same(upper, grid.GetMapFrom((240, 0)));
        Assert.Same(lower, grid.GetMapFrom((256, 0)));
        string state = grid.CaptureMapChanges();
        grid.RestoreMapChanges(state);
        a.RebuildGeometry();
        b.RebuildGeometry();
        (lowerFirst ? a : b).RestoreFromWorld();
        Assert.Same(lowerFirst ? upper : lower, grid.GetMapFrom((240, 0)));
        (lowerFirst ? b : a).RestoreFromWorld();
        a.RestoreFromWorld();
        Assert.Null(grid.GetMapFrom((240, 0)));
        Assert.Null(grid.GetMapFrom((256, 0)));
        Assert.Equal(CollisionData.SOLID, a.CollisionData);
        Assert.True(engine.Object.CanUpdateGameplayEntity(a));
        Assert.Equal(2, transitions);
        Assert.Equal(state, grid.CaptureMapChanges());
    }

    [Fact]
    public void RejectPartialOutOfBoundsStampBeforeWritingAnyCell()
    {
        var grid = CreateWorld().ForegroundLayout;
        ushort id = (ushort) grid.AddMap(CollisionData.NONE).ID;
        var a = new BlockSprite { Alive = true, Origin = (496, 0), WorldMaps = [id, id], WorldMapColumns = 2 };
        Assert.Throws<ArgumentException>(a.MoveToWorld);
        Assert.False(a.IsWorldGeometry);
        Assert.Null(grid.GetMapFrom((496, 0)));
    }

    [Fact]
    public void PoseUsesExactWorldBoundsAndRemembersSpriteCollision()
    {
        var world = CreateWorld();
        var a = new BlockSprite { Alive = true, Origin = (64, 64) };
        a.MakeSolid();
        a.MoveToWorld();
        a.MakeNonSolid();
        Assert.NotEqual(CollisionFlags.NONE, world.GetCollisionFlags(new Box(65, 65, 2, 2)));
        Assert.Equal(CollisionFlags.NONE, world.GetCollisionFlags(new Box(74, 65, 2, 2)));
        var tracer = new TracerCollisionChecker();
        tracer.Setup(new Box(65, 65, 2, 2), CollisionFlags.NONE, true, false, false);
        Assert.NotEqual(CollisionFlags.NONE, tracer.GetCollisionFlags());
        a.RestoreFromWorld();
        Assert.Equal(CollisionFlags.NONE, tracer.GetCollisionFlags());
        Assert.Equal(CollisionData.NONE, a.CollisionData);
        Assert.Equal(CollisionFlags.NONE, world.GetCollisionFlags(new Box(65, 65, 2, 2)));
    }

    [Fact]
    public void DoorPreparesItsFloorEvenWhenAnotherPlacementLooksLikeTheFloor()
    {
        var grid = CreateWorld().ForegroundLayout;
        var floor = grid.AddMap(CollisionData.NONE);
        var closed = grid.AddMap(CollisionData.DOOR);
        grid.SetMapLocal((16, 16), closed);
        var block = new BlockSprite();
        grid.PlaceGeometry(block, [((16, 16), floor)]);
        var door = new BossDoor
        {
            Origin = (24, 39),
            OpeningMaps = Enumerable.Repeat((ushort) floor.ID, 6).ToArray(),
            ClosingMaps = Enumerable.Repeat((ushort) closed.ID, 6).ToArray()
        };
        door.OnStartClosed(false);
        Assert.Same(closed, grid.GetMapFrom((16, 16)));
        door.OnStartOpening();
        grid.RemoveGeometry(block);
        Assert.Same(floor, grid.GetMapFrom((16, 16)));
    }

    [Fact]
    public void DoorRevealsUnderlayWithoutErasingASecondPlacement()
    {
        var grid = CreateWorld().ForegroundLayout;
        var floor = grid.AddMap(CollisionData.NONE);
        var doorMap = grid.AddMap(CollisionData.DOOR);
        var top = grid.AddMap(CollisionData.SOLID);
        var door = new BossDoor
        {
            Origin = (24, 39),
            OpeningMaps = Enumerable.Repeat((ushort) floor.ID, 6).ToArray(),
            ClosingMaps = Enumerable.Repeat((ushort) doorMap.ID, 6).ToArray()
        };
        door.OnStartClosed(false);
        var a = new BlockSprite { Alive = true, Origin = (16, 16), WorldMaps = [(ushort) top.ID] };
        a.MoveToWorld();
        door.OnStartOpening();
        Assert.Same(top, grid.GetMapFrom((16, 16)));
        a.RestoreFromWorld();
        Assert.Same(floor, grid.GetMapFrom((16, 16)));
    }

    private XSharp.Engine.Entities.EntityFactory CreatePlacementFactory()
    {
        var factory = new XSharp.Engine.Entities.EntityFactory();
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine.Object, factory);
        typeof(BaseEngine).GetField("precacheActions", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(engine.Object, new Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>
            {
                [typeof(BlockSprite).AssemblyQualifiedName!] = new(typeof(BlockSprite)) { Called = true },
                [typeof(BossDoor).AssemblyQualifiedName!] = new(typeof(BossDoor)) { Called = true },
                [typeof(BossDoorSprite).AssemblyQualifiedName!] = new(typeof(BossDoorSprite)) { Called = true }
            });
        typeof(BaseEngine).GetField("partition", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(engine.Object, new Partition<XSharp.Engine.Entities.Entity>(new Box(0, 0, 512, 512), 2, 2));
        return factory;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WorldPlacementSurvivesGameplayLayerChangeButReleasesOnMenuTransfer(bool useMap)
    {
        var world = CreateWorld();
        var grid = world.ForegroundLayout;
        var factory = CreatePlacementFactory();
        var floor = grid.AddMap(CollisionData.NONE);
        var panel = grid.AddMap(CollisionData.SOLID);
        grid.SetMapLocal((64, 64), floor);
        BlockSprite actor = factory.Create<BlockSprite>();
        actor.Origin = (64, 64);
        actor.Alive = true;
        actor.MakeSolid();
        if (useMap) actor.WorldMaps = [(ushort) panel.ID];
        int explicitRestores = 0;
        actor.RestoredFromWorld += _ => explicitRestores++;
        actor.MoveToWorld();

        // Changing the drawing layer within gameplay keeps the same world.
        engine.Object.Stage.Gameplay!.Attach(actor, "foreground");
        Assert.True(actor.IsWorldGeometry);
        Assert.Equal(CollisionData.NONE, actor.CollisionData);
        Assert.Same(useMap ? panel : floor, grid.GetMapFrom((64, 64)));
        var probe = new Box(65, 65, 2, 2);
        if (!useMap)
        {
            Assert.Same(actor, Assert.Single(grid.StaticPoses));
            Assert.NotEqual(CollisionFlags.NONE, world.GetCollisionFlags(probe));
        }

        var menu = engine.Object.Stage.CreateLayout("preview");
        menu.Attach(actor);
        Assert.Same(actor, Assert.Single(menu.Entities));
        Assert.Same(floor, grid.GetMapFrom((64, 64)));
        Assert.Empty(grid.StaticPoses);
        Assert.Equal(CollisionFlags.NONE, world.GetCollisionFlags(probe));
        Assert.False(actor.IsWorldGeometry);
        Assert.Equal(CollisionData.SOLID, actor.CollisionData);
        Assert.Equal(0, explicitRestores);
        actor.MoveToWorld();
        Assert.False(actor.IsWorldGeometry);
    }

    [Fact]
    public void DoorTransferredToMenuReleasesItsPanelsAndCannotChangeTheGameplayMap()
    {
        var grid = CreateWorld().ForegroundLayout;
        var factory = CreatePlacementFactory();
        var floor = grid.AddMap(CollisionData.NONE);
        var panel = grid.AddMap(CollisionData.DOOR);
        var replacement = grid.AddMap(CollisionData.SOLID);
        grid.SetMapLocal((16, 16), floor);
        typeof(BaseEngine).GetField("spriteSheetsByName", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(engine.Object, new Dictionary<string, int>());
        var door = factory.Create<BossDoor>(new { AwaysVisible = false }).Target;
        door.Origin = (24, 39);
        door.OpeningMaps = Enumerable.Repeat((ushort) floor.ID, 6).ToArray();
        door.ClosingMaps = Enumerable.Repeat((ushort) panel.ID, 6).ToArray();
        door.OnStartClosed(false);
        Assert.Same(panel, grid.GetMapFrom((16, 16)));
        var menu = engine.Object.Stage.CreateLayout("preview");
        menu.Attach(door);
        Assert.Same(floor, grid.GetMapFrom((16, 16)));

        grid.SetMapLocal((16, 16), replacement);
        door.OnStartOpening();
        Assert.Same(replacement, grid.GetMapFrom((16, 16)));
        door.OnStartClosed(true);
        Assert.Same(replacement, grid.GetMapFrom((16, 16)));
    }

    [Fact]
    public void EntitySavePreservesTheOriginalPlacementAndCollision()
    {
        var grid = CreateWorld().ForegroundLayout;
        var factory = CreatePlacementFactory();
        BlockSprite actor = factory.Create<BlockSprite>();
        actor.Alive = true;
        actor.MakeSolid();
        var panel = grid.AddMap(CollisionData.DOOR);
        actor.WorldMaps = [(ushort) panel.ID];
        actor.MoveToWorld();
        int index = actor.Index;
        using var bytes = new MemoryStream();
        using (var writer = new EngineBinarySerializer(bytes))
            factory.Serialize(writer);
        grid.RestoreMapChanges(grid.CaptureMapChanges());
        using (var reader = new EngineBinarySerializer(new MemoryStream(bytes.ToArray())))
        {
            factory.Deserialize(reader);
            reader.Resolve();
        }
        BlockSprite restored = factory.GetReferenceTo<BlockSprite>(index);
        Assert.True(restored.IsWorldGeometry);
        restored.RebuildGeometry();
        Assert.Same(panel, grid.GetMapFrom((0, 0)));
        restored.RestoreFromWorld();
        Assert.Null(grid.GetMapFrom((0, 0)));
        Assert.Equal(CollisionData.SOLID, restored.CollisionData);
    }

    [Fact]
    public void WorldInputsAreInheritedByOrdinarySprites()
    {
        foreach (string name in new[] { "MakeSolid", "MakeNonSolid", "MoveToWorld", "RestoreFromWorld" })
            Assert.NotNull(typeof(BlockSprite).GetMethod(name)?.GetCustomAttribute<XSharp.Engine.Entities.InputAttribute>());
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
