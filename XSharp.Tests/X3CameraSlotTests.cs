using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private Breakable[] PrepareTerrainGroup(bool bounded, int count)
    {
        PrepareEventSpawning();
        foreach (var type in new[] { typeof(Breakable), typeof(CameraGroup) })
            Get<Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        engine.UseOriginalObjectSlots = bounded;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.Camera.SetOrigin(128, 128, false);
        return Enumerable.Range(0, count).Select(i =>
        {
            var actor = engine.Entities.Create<Breakable>(new { Origin = new Vector(50 + i, 128) }).Target;
            actor.Place();
            return actor;
        }).ToArray();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3DestroyedTerrainReplaysOnlyItsRestoreOutputAndRespectsCapacity(bool bounded)
    {
        var actors = PrepareTerrainGroup(bounded, 15);
        Breakable Block(string name, int mask, bool group = true)
        {
            var block = engine.Entities.Create<Breakable>(new
            {
                Origin = new Vector(160, 128), SpawnWithGroup = group, DestructionMask = mask
            }).Target;
            block.TargetName = name;
            block.Place(false);
            return block;
        }
        var first = Block("first", 1);
        var second = Block("second", 0x100);
        var intact = Block("intact", 2);
        var unrelated = Block("unrelated", 1, false);
        var entrance = engine.Entities.Create<CameraGroup>(new
        {
            Origin = new Vector(180, 128), Members = "first,second,intact", MinimumScrollX = 0, MaximumScrollX = 320
        }).Target;
        entrance.Place();
        var outputs = new List<string>();
        foreach (var block in new[] { first, second, intact, unrelated })
        {
            block.RestoredBroken += e => outputs.Add(e.TargetName);
            block.Broken += _ => outputs.Add("break");
        }
        var ram = new byte[8192];
        ram[0x1FE0] = ram[0x1FE1] = 1;
        engine.RestoreX3Terrain(ram);
        Assert.Equal(new[] { "first", "second" }, outputs);
        Assert.False(intact.GroupBroken || unrelated.GroupBroken);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        FinishSpawn(entrance);
        void Tick()
        {
            entrance.PreThink();
            entrance.DoFrame();
            entrance.PostThink();
        }
        outputs.Clear();
        Tick();
        Assert.Equal(bounded ? Array.Empty<string>() : new[] { "first" }, outputs);
        actors[0].Kill();
        Tick();
        Assert.Equal("second", outputs.Last());
        Assert.False(first.Spawning || second.Spawning || first.Alive || second.Alive);
        Tick();
        Assert.True(intact.Spawning);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3CameraEnemiesAndTerrainShareCapacityAndSkipFailedAllocations(bool bounded)
    {
        var actors = PrepareTerrainGroup(bounded, 16);
        Breakable Block(string name)
        {
            var block = engine.Entities.Create<Breakable>(new { Origin = new Vector(160, 128), SpawnWithGroup = true }).Target;
            block.TargetName = name;
            block.Place(false);
            return block;
        }
        var missed = Block("first");
        var next = Block("second");
        var entrance = engine.Entities.Create<CameraGroup>(new
        {
            Origin = new Vector(180, 128), Members = "first,second", MinimumScrollX = 0, MaximumScrollX = 320
        }).Target;
        entrance.Place();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.Equal(bounded ? 15 : 16, actors.Count(a => a.Spawning));
        Assert.Equal(bounded ? 0x0D18 : 0, actors[0].CameraEventSlotAddress);
        Assert.False(missed.Spawning || next.Spawning);
        Assert.True(entrance.Spawning);
        Assert.Equal(bounded ? 0x1D18 : 0, entrance.CameraEventSlotAddress);
        FinishSpawn(entrance);
        void Tick()
        {
            entrance.PreThink();
            entrance.DoFrame();
            entrance.PostThink();
        }
        Tick();
        Assert.Equal(!bounded, missed.Spawning);
        actors[0].Origin = (50.5, 128.75);
        actors[0].Kill();
        Tick();
        Assert.True(next.Spawning);
        Assert.Equal(bounded ? 0x0D18 : 0, next.CameraEventSlotAddress);
        FinishSpawn(next);
        Assert.Equal(bounded ? new Vector(160.5, 128.75) : new Vector(160, 128), next.Origin);
        Assert.Equal(!bounded, missed.Spawning);
        engine.Camera.SetOrigin(448, 128, false);
        Tick();
        Assert.False(next.MarkedToRemove);
        Tick();
        Assert.True(next.MarkedToRemove);
        Assert.Equal(0, next.CameraEventSlotAddress);
        Assert.True(entrance.MarkedToRemove);
        Assert.Equal(0, entrance.CameraEventSlotAddress);
    }
}
