using System.Text.Json.Nodes;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using Xunit;

namespace XSharp.Tests;

public sealed class MapAnimationTests
{
    internal static Dictionary<string, JsonNode> Fixture()
    {
        var entries = LevelPackageTests.Fixture();
        var maps = entries["tilemaps/test.json"]["maps"]!.AsArray();
        maps[0]!["collision"] = (byte)CollisionData.BREAKABLE;
        maps[0]!["breaksTo"] = 1;
        var next = maps[0]!.DeepClone();
        next["id"] = 1;
        next["breaksTo"] = 0;
        maps.Add(next);
        entries["entities/entities.json"] = JsonNode.Parse("""
            [{"ClassName":"env_map_animation","Properties":{
                "origin":{"x":16,"y":0},"ReplacementTilemap":"test",
                "Frames":[0,17,1,33],"Cells":[0,0,224,240]
            }}]
            """)!;
        return entries;
    }

    internal static LevelPackage Read(Dictionary<string, JsonNode> entries)
    {
        using var stream = LevelPackageTests.Archive(entries);
        return LevelPackage.Read(stream);
    }

    [Fact]
    public void MapAnimationSchemaPreflightsWithoutAnEngine()
    {
        var package = Read(Fixture());
        package.ValidateForRuntime();
        Assert.Empty(package.InspectEntities());
        var schema = Assert.Single(EntitySchema.Classes(), entry => entry.ClassName == "env_map_animation");
        Assert.Equal(typeof(MapAnimation), schema.Type);
        Assert.Contains(schema.Properties, p => p.Name == "Frames" && p.PropertyType == typeof(ushort[]));
        Assert.Contains(schema.Properties, p => p.Name == "Cells" && p.PropertyType == typeof(ushort[]));
        Assert.Contains(schema.Inputs, input => input.Name == "Disable");
    }

    [Theory]
    [InlineData("ReplacementTilemap", "null")]
    [InlineData("ReplacementTilemap", "\"missing\"")]
    [InlineData("Frames", "[]")]
    [InlineData("Frames", "[0,500,1]")]
    [InlineData("Frames", "[0,1,1,0]")]
    [InlineData("Frames", "[0,1,1,65536]")]
    [InlineData("Frames", "[0,1,2,1]")]
    [InlineData("Frames", "[1,20,0,20]")]
    [InlineData("Cells", "null")]
    [InlineData("Cells", "[0]")]
    [InlineData("Cells", "[0,0,0,0]")]
    [InlineData("Cells", "[0,0,1,16]")]
    [InlineData("Cells", "[0,0,240,0]")]
    [InlineData("origin", """{"x":0.5,"y":0}""")]
    [InlineData("origin", """{"x":0,"y":-16}""")]
    public void MapAnimationRejectsInvalidAuthoredProperties(string key, string value)
    {
        var entries = Fixture();
        entries["entities/entities.json"][0]!["Properties"]![key] = JsonNode.Parse(value);
        var package = Read(entries);
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
        Assert.Equal("env_map_animation", Assert.Single(package.InspectEntities()).ClassName);
    }

    [Fact]
    public void MapAnimationRejectsCollisionChangesAndCompetingControllers()
    {
        var entries = Fixture();
        entries["tilemaps/test.json"]["maps"]![1]!["collision"] = (byte)CollisionData.NONE;
        Assert.Throws<InvalidDataException>(Read(entries).ValidateForRuntime);

        entries = Fixture();
        var entities = entries["entities/entities.json"].AsArray();
        entities.Add(entities[0]!.DeepClone());
        Assert.Throws<InvalidDataException>(Read(entries).ValidateForRuntime);
    }

    [Fact]
    public void MapAnimationChecksAbsolutePositionsBeforeConvertingToFixedPoint()
    {
        var valid = Assert.Single(MapAnimation.ResolvePositions((16, 32), [32736, 32720], 65536, 65536));
        Assert.Equal(32752, valid.X.Floor());
        Assert.Equal(32752, valid.Y.Floor());
        Assert.Throws<InvalidDataException>(() => MapAnimation.ResolvePositions((16, 0), [32752, 0], 65536, 65536));
        Assert.Throws<InvalidDataException>(() => MapAnimation.ResolvePositions((0, 16), [0, 32752], 65536, 65536));
    }

    [Fact]
    public void MapAnimationSupportsTheFullSchemaLimitWithoutOverflow()
    {
        var frames = new ushort[4096];
        var cells = new ushort[4096];
        for (int i = 0; i < 2048; i++)
        {
            frames[2 * i] = (ushort)(i % 1024);
            frames[2 * i + 1] = ushort.MaxValue;
            cells[2 * i] = (ushort)(16 * i);
        }
        MapAnimationSequence.ValidateCells(cells);
        var sequence = new MapAnimationSequence(frames);
        const long duration = 65535L * 60;
        Assert.Equal(1023, sequence.MapAtTick((2047 * duration + 999) / 1000));
        Assert.Equal(0, sequence.MapAtTick((2048 * duration + 999) / 1000));
        Assert.Equal((int)(((System.Numerics.BigInteger)long.MaxValue * 1000 / duration) % 1024),
            sequence.MapAtTick(long.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => sequence.MapAtTick(-1));
        Assert.Throws<InvalidDataException>(() => new MapAnimationSequence([1024, 16]));
        Assert.Throws<InvalidDataException>(() => new MapAnimationSequence(new ushort[4098]));
        Assert.Throws<InvalidDataException>(() => MapAnimationSequence.ValidateCells(new ushort[4098]));
    }
}

public partial class CommonEnemyIntegrationTests
{
    private (MapAnimation Actor, JsonLevelLoader Loader) SpawnMapAnimation(string frames = null)
    {
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(MapAnimation).AssemblyQualifiedName!] =
            new(typeof(MapAnimation)) { Called = true };
        var entries = MapAnimationTests.Fixture();
        if (frames != null)
            entries["entities/entities.json"][0]!["Properties"]!["Frames"] = JsonNode.Parse(frames);
        var loader = new JsonLevelLoader(MapAnimationTests.Read(entries));
        Set("customLevel", loader);
        loader.ApplyGeometry(engine);
        loader.ApplyEntities(engine);
        var actor = Assert.Single(engine.Entities.OfType<MapAnimation>());
        Assert.True(actor.Spawning);
        actor.NotifySpawn();
        actor.PostSpawn();
        return (actor, loader);
    }

    private static void TickMapAnimation(MapAnimation actor)
    {
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
    }

    [Fact]
    public void MapAnimationChangesOnlyItsOwnCellsAtExactBoundariesAndPauses()
    {
        var (actor, _) = SpawnMapAnimation();
        var foreground = engine.World.ForegroundLayout;
        var first = engine.ResolveLevelMap("test", 0);
        var second = engine.ResolveLevelMap("test", 1);
        Assert.Equal(1, first.ID); // The fixture reserves atlas slot zero.
        Assert.Equal("[]", foreground.CaptureMapChanges());
        TickMapAnimation(actor);
        Assert.Equal("[]", foreground.CaptureMapChanges());
        actor.Disable();
        TickMapAnimation(actor);
        actor.Enable();
        Set("paused", true);
        TickMapAnimation(actor);
        Set("paused", false);
        Assert.Equal("[]", foreground.CaptureMapChanges());
        TickMapAnimation(actor);
        Assert.Same(second, foreground.GetMapFrom((16, 0)));
        Assert.Same(second, foreground.GetMapFrom((240, 240)));
        Assert.Same(first, foreground.GetMapFrom((0, 0)));
        Assert.Same(first, foreground.GetMapFrom((48, 0))); // Same block template.
        TickMapAnimation(actor);
        Assert.Same(first, foreground.GetMapFrom((16, 0))); // 50 ms, exactly three ticks.
    }

    [Fact]
    public void MapAnimationAdvancesSeveralShortFramesPerTickAndMatchesRandomAccess()
    {
        var (actor, _) = SpawnMapAnimation("[0,1,1,2,0,1,1,3]");
        var sequence = new MapAnimationSequence(actor.Frames);
        var first = engine.ResolveLevelMap("test", 0);
        var second = engine.ResolveLevelMap("test", 1);
        for (int tick = 0; tick <= 420; tick++)
        {
            int phase = tick * 1000 % (7 * 60);
            bool showFirst = phase < 60 || phase is >= 180 and < 240;
            Assert.Equal(showFirst ? 0 : 1, sequence.MapAtTick(tick));
            Assert.Same(showFirst ? first : second, engine.World.ForegroundLayout.GetMapFrom((16, 0)));
            TickMapAnimation(actor);
        }
    }

    [Fact]
    public void MapAnimationSkipsRepeatedMapsAndAnimatesUnderTemporaryCovers()
    {
        var (actor, _) = SpawnMapAnimation("[0,10,0,20,1,20]");
        var foreground = engine.World.ForegroundLayout;
        var cover = foreground.AddMap(CollisionData.SOLID);
        foreground.PlaceGeometry(actor, [((16, 0), cover)]);
        TickMapAnimation(actor);
        Assert.Equal("[]", foreground.CaptureMapChanges());
        TickMapAnimation(actor);
        Assert.Same(cover, foreground.GetMapFrom((16, 0)));
        foreground.RemoveGeometry(actor);
        Assert.Same(engine.ResolveLevelMap("test", 1), foreground.GetMapFrom((16, 0)));
    }

    [Fact]
    public void MapAnimationReusesPreparedMapsAndLocalPatchesWithoutBoxingCellKeys()
    {
        var (actor, _) = SpawnMapAnimation();
        // Prepare the layout's local scene and block copies on the first change.
        for (int i = 0; i < 12; i++) actor.AdvanceSequence();
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1024; i++) actor.AdvanceSequence();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - start;
        Assert.Equal(0L, allocated);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void MapAnimationRestoresFractionalTimeAndNeverReclaimsBrokenCells(bool named)
    {
        var (actor, loader) = SpawnMapAnimation();
        var foreground = engine.World.ForegroundLayout;
        Assert.True(foreground.TryBreakMap((16, 0)));
        TickMapAnimation(actor);
        TickMapAnimation(actor);
        // Both slots now show frame one, but only the second is still owned.
        int index = actor.Index;
        string changes = foreground.CaptureMapChanges();
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
        {
            if (named) writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }
        loader.ApplyGeometry(engine);
        foreground.RestoreMapChanges(changes);
        using var copy = new MemoryStream(saved.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        Assert.Equal(named, reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        var restored = Assert.IsType<MapAnimation>(engine.Entities[index]);
        Assert.NotSame(actor, restored);
        ((IEntitySnapshotListener)restored).OnSnapshotRestored();
        var first = engine.ResolveLevelMap("test", 0);
        var second = engine.ResolveLevelMap("test", 1);
        Assert.Same(second, foreground.GetMapFrom((240, 240)));
        TickMapAnimation(restored);
        Assert.Same(first, foreground.GetMapFrom((240, 240)));
        Assert.Same(second, foreground.GetMapFrom((16, 0)));
        for (int i = 0; i < 9; i++) TickMapAnimation(restored);
        Assert.Same(second, foreground.GetMapFrom((16, 0)));
        Assert.Same(first, foreground.GetMapFrom((240, 240)));
    }
}
