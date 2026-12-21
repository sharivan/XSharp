using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void TickTerrain(CameraEventSpawner scanner)
    {
        scanner.PreThink();
        scanner.DoFrame();
        scanner.PostThink();
    }

    [Theory]
    [InlineData(0, 255, 5)]
    [InlineData(1, 4, 4)]
    [InlineData(1, 3, 3)]
    [InlineData(1, 2, 2)]
    [InlineData(1, 1, 1)]
    public void X3TerrainImportDoesNotApplyAnUnfinishedBreakEarly(int phase, int timer, int remaining)
    {
        PrepareTerrainGroup(false, 0);
        var block = engine.Entities.Create<Breakable>(new
        {
            Origin = new Vector(4048, 1120), SpawnWithGroup = true, DestructionMask = 1
        }).Target;
        block.Place(false);
        int hits = 0, flags = 0, patches = 0;
        block.RestoredDestruction += _ => flags++;
        block.Broken += _ => hits++;
        block.RestoredBroken += _ => patches++;
        var ram = new byte[8192];
        ram[0x1FE0] = (byte)phase;
        var slot = ram.AsSpan(0x1098, 64);
        slot[0] = 1;
        slot[1] = 4;
        slot[2] = (byte)phase;
        slot[5] = 0xD0;
        slot[6] = 0x0F;
        slot[8] = 0x60;
        slot[9] = 0x04;
        slot[10] = 0x1A;
        slot[11] = 17;
        slot[0x34] = 0x61;
        slot[0x35] = 0xBF;
        slot[0x36] = (byte)timer;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        FinishSpawn(scanner);
        engine.RestoreX3Terrain(ram);
        Assert.True(block.GroupBroken);
        for (int i = 0; i <= remaining; i++)
        {
            Assert.Equal(phase == 0 && i == 0 ? 0 : 1, flags);
            Assert.Equal(i == remaining ? 1 : 0, patches);
            Assert.False(block.Spawning || block.Alive);
            TickTerrain(scanner);
        }
        Assert.Equal(1, patches);
        Assert.Equal(0, hits);
    }

    [Theory]
    [InlineData(0, 256)]
    [InlineData(1, 1)]
    [InlineData(4, 4)]
    [InlineData(255, 255)]
    public void X3RestoredTerrainUsesTheRetainedCounterWithoutDelayingTheMap(int timer, int ticks)
    {
        PrepareTerrainGroup(true, 0);
        var block = engine.Entities.Create<Breakable>(new
        {
            Origin = new Vector(1624, 728), SpawnWithGroup = true, DestructionMask = 1
        }).Target;
        block.Place(false);
        int patches = 0;
        block.RestoredBroken += _ => patches++;
        var ram = new byte[8192];
        ram[0x1FE0] = 1;
        var slot = ram.AsSpan(0x0D58, 64);
        slot[0] = 1;
        slot[1] = 4;
        slot[2] = 1;
        slot[4] = 128;
        slot[5] = 0x58;
        slot[6] = 6;
        slot[8] = 0xD8;
        slot[9] = 2;
        slot[10] = 0x12;
        slot[11] = 8;
        slot[0x27] = 10;
        slot[0x34] = 0xD1;
        slot[0x35] = 0xBE;
        slot[0x36] = (byte)timer;
        ram[0x0D18 + 0x36] = 13;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        FinishSpawn(scanner);
        engine.RestoreX3Terrain(ram);
        var slots = CameraEventSpawner.X3EnemySlots.Pool;
        Assert.Equal(13, slots.VacantRecord(0)[0x36]);
        Assert.Equal(new Vector(1624.5, 728), block.Origin);
        for (int i = 0; i < ticks; i++)
        {
            Assert.Equal(1, patches);
            Assert.Equal(0x0D58, block.CameraEventSlotAddress);
            Assert.False(slots.IsVacant(1));
            Assert.False(block.Alive || block.Spawning);
            TickTerrain(scanner);
        }
        Assert.Equal(0, block.CameraEventSlotAddress);
        Assert.Equal(0, slots.VacantRecord(1)[0x36]);
        Assert.Equal(128, slots.VacantRecord(1)[4]);
        Assert.Empty(scanner.PendingTerrain);
        Assert.Equal(1, patches);
    }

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
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        FinishSpawn(scanner);
        FinishSpawn(entrance);
        void Tick()
        {
            TickTerrain(scanner);
            entrance.PreThink();
            entrance.DoFrame();
            entrance.PostThink();
        }
        outputs.Clear();
        Tick();
        Assert.Empty(outputs);
        actors[0].Kill();
        Tick();
        Assert.Equal(bounded ? Array.Empty<string>() : new[] { "first" }, outputs);
        Assert.False(first.Spawning || second.Spawning || first.Alive || second.Alive);
        Tick();
        Assert.Equal("second", outputs.Last());
        Assert.Equal(!bounded, intact.Spawning);
        if (bounded)
        {
            Assert.Equal(0x0D18, second.CameraEventSlotAddress);
            var slots = CameraEventSpawner.X3EnemySlots.Pool;
            Assert.False(slots.HasFree);
            Assert.Equal(256, second.SlotUpdates);
            engine.Camera.SetOrigin(448, 128, false);
            Tick();
            Tick();
            Assert.True(slots.HasFree);
            Assert.Equal(254, slots.VacantRecord(0)[0x36]);
            Assert.Equal(0, second.CameraEventSlotAddress);
        }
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
