using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Breakable Lower, Breakable Upper, CameraGroup Group, byte[] Ram) PrepareMotorImport(bool bounded)
    {
        PrepareTerrainGroup(bounded, 0);
        Breakable Motor(string name, int y, int mask)
        {
            var block = engine.Entities.Create<Breakable>(new
            {
                Origin = new Vector(4048, y), SpawnWithGroup = true, DestructionMask = mask,
                StartingHealth = (XSharp.Math.Fixed.FixedSingle)15, KillOnOffscreen = false
            }).Target;
            block.TargetName = name;
            block.Place(false);
            return block;
        }
        var lower = Motor("lower", 1184, 2);
        var upper = Motor("upper", 1120, 1);
        var group = engine.Entities.Create<CameraGroup>(new
        {
            Origin = new Vector(2432, 640), Members = "lower,upper", MinimumScrollX = 2304, MaximumScrollX = 4608
        }).Target;
        group.Place();
        var ram = new byte[8192];
        var control = ram.AsSpan(0x1E08, 16);
        control[0] = 1;
        control[1] = 2;
        control[2] = 2;
        control[5] = control[8] = 0x80;
        control[6] = 9;
        control[9] = 2;
        control[10] = 12;
        control[11] = 3;
        return (lower, upper, group, ram);
    }

    private static void WriteMotor(byte[] ram, int address, bool lower, byte state, byte hp)
    {
        var actor = ram.AsSpan(address, 64);
        actor[0] = 1;
        actor[1] = state;
        actor[2] = (byte)(state == 4 ? 1 : 0);
        actor[4] = 128;
        actor[5] = 0xD0;
        actor[6] = 0x0F;
        actor[7] = 64;
        actor[8] = (byte)(lower ? 0xA0 : 0x60);
        actor[9] = 4;
        actor[10] = 0x1A;
        actor[11] = (byte)(lower ? 18 : 17);
        actor[0x27] = hp;
        actor[0x34] = (byte)(lower ? 0x71 : 0x61);
        actor[0x35] = 0xBF;
        actor[0x36] = 3;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3TerrainMovieRestoresSwappedSlotsAndDamagedMotor(bool bounded)
    {
        var (lower, upper, group, ram) = PrepareMotorImport(bounded);
        foreach (var motor in new[] { lower, upper })
        {
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(motor));
            motor.Spawn();
            FinishSpawn(motor);
        }
        WriteMotor(ram, 0x0D18, false, 2, 7);
        WriteMotor(ram, 0x0D58, true, 4, 0);
        ram[0x1FE0] = 2;
        engine.RestoreX3Terrain(ram);
        Assert.Equal(bounded ? 0x0D58 : 0, lower.CameraEventSlotAddress);
        Assert.Equal(bounded ? 0x0D18 : 0, upper.CameraEventSlotAddress);
        Assert.Equal(3, lower.RestorationUpdates);
        Assert.True(lower.MarkedToRemove);
        Assert.True(upper.Alive && !upper.MarkedToRemove && !upper.GroupBroken);
        Assert.Equal(7, upper.Health);
        Assert.Equal(new Vector(4048.5, 1120.25), upper.Origin);
        Assert.True(group.Alive);
        Assert.Equal(bounded ? 0x1E08 : 0, group.CameraEventSlotAddress);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        FinishSpawn(scanner);
        for (int i = 0; i < 3; i++) TickTerrain(scanner);
        Assert.Equal(0, lower.CameraEventSlotAddress);
        Assert.Equal(0, lower.RestorationUpdates);
        if (bounded) Assert.Equal(14, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
        // State 02 checks the scroll now, 04 retires the group next update.
        group.PreThink(); group.DoFrame(); group.PostThink();
        Assert.False(upper.MarkedToRemove);
        group.PreThink(); group.DoFrame(); group.PostThink();
        Assert.True(upper.MarkedToRemove && group.MarkedToRemove);
        if (bounded) Assert.Equal(15, CameraEventSpawner.X3EnemySlots.Pool.FreeCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X3TerrainMovieContinuesFromNextRowAfterFailedAllocation(bool bounded)
    {
        var (lower, upper, group, ram) = PrepareMotorImport(bounded);
        ram[0x1E09] = 0;
        ram[0x1E16] = 1;
        engine.RestoreX3Terrain(ram);
        Assert.True(group.Alive);
        Assert.DoesNotContain(group, (IEnumerable<Entity>)engine.spawnedEntities);
        group.PreThink(); group.DoFrame(); group.PostThink();
        Assert.False(lower.Alive || lower.Spawning);
        Assert.True(upper.Spawning);
    }

    [Fact]
    public void X3TerrainMovieRestoresPendingActorBeforeItHasCoordinates()
    {
        var (lower, upper, group, ram) = PrepareMotorImport(true);
        ram[0x1E09] = 0;
        ram[0x1E16] = 1;
        WriteMotor(ram, 0x1098, true, 0, 0);
        ram.AsSpan(0x1098 + 5, 5).Clear();
        ram.AsSpan(0x1098 + 0x34, 2).Clear();
        engine.RestoreX3Terrain(ram);
        Assert.True(lower.Spawning && !lower.Alive);
        Assert.Equal(0x1098, lower.CameraEventSlotAddress);
        FinishSpawn(lower);
        Assert.Equal(15, lower.Health);
        group.PreThink(); group.DoFrame(); group.PostThink();
        Assert.True(upper.Spawning);
    }

    [Fact]
    public void X3TerrainMovieResetsCheckpointActorsBeforeFirstAdmission()
    {
        var (lower, upper, group, ram) = PrepareMotorImport(true);
        foreach (var block in new[] { lower, upper })
        {
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(block));
            block.Spawn();
            FinishSpawn(block);
        }
        ram[0x1E09] = ram[0x1E0A] = 0;
        ram[0x1E16] = 99; // unused until 03:C7D2 loads the count
        engine.RestoreX3Terrain(ram);
        Assert.False(lower.Alive || upper.Alive);
        group.PreThink(); group.DoFrame(); group.PostThink();
        Assert.True(lower.Spawning && !lower.MarkedToRemove);
        Assert.False(upper.Spawning);
        Assert.Equal(0x0D18, lower.CameraEventSlotAddress);
    }

    [Fact]
    public void X3TerrainMoviePreservesUnrelatedOwnersAndOtherRecordedAddresses()
    {
        var (lower, upper, group, ram) = PrepareMotorImport(true);
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        Assert.True(pool.TryAllocate(9001, out _));
        var controls = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, XSharp.Engine.Content.OriginalGame.X3);
        Assert.True(controls.Pool.TryAllocateAt(9002, 15, out _));
        WriteMotor(ram, 0x0D18, true, 2, 6);
        WriteMotor(ram, 0x0D58, false, 2, 8);
        engine.RestoreX3Terrain(ram);
        Assert.True(pool.TryGetOwnedSlot(9001, out var other));
        Assert.Equal(0x0D18, other.Address);
        Assert.True(controls.Pool.TryGetOwnedSlot(9002, out other));
        Assert.Equal(0x1E08, other.Address);
        Assert.Equal(0x1D18, group.CameraEventSlotAddress);
        Assert.Equal(0x0D58, upper.CameraEventSlotAddress);
        Assert.Equal(0x0D98, lower.CameraEventSlotAddress);
        Assert.DoesNotContain(lower, (IEnumerable<Entity>)engine.spawnedEntities);
        Assert.DoesNotContain(upper, (IEnumerable<Entity>)engine.spawnedEntities);
        Assert.Equal(6, lower.Health);
        Assert.Equal(8, upper.Health);
        Assert.Equal(new Vector(4048.5, 1184.25), lower.Origin);
        Assert.Equal(12, pool.FreeCount);
        Assert.Equal(14, controls.Pool.FreeCount);
    }

    [Fact]
    public void X3TerrainMovieRetiresAbsentCheckpointGroupAndRestoresVacantBytes()
    {
        var (lower, upper, group, ram) = PrepareMotorImport(true);
        var controls = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, XSharp.Engine.Content.OriginalGame.X3);
        Assert.True(controls.TryReserveUntilDeath(group, out _));
        group.Spawn();
        FinishSpawn(group);
        foreach (var block in new[] { lower, upper })
        {
            Assert.True(CameraEventSpawner.TryReserveX3Enemy(block));
            block.Spawn();
            FinishSpawn(block);
        }
        Array.Clear(ram);
        ram[0x0D1C] = 53;
        ram[0x0D58 + 0x36] = 36;
        engine.RestoreX3Terrain(ram);
        Assert.False(group.Alive || lower.Alive || upper.Alive);
        Assert.Equal(16, controls.Pool.FreeCount);
        var pool = CameraEventSpawner.X3EnemySlots.Pool;
        Assert.Equal(15, pool.FreeCount);
        Assert.Equal(53, pool.VacantRecord(0)[4]);
        Assert.Equal(36, pool.VacantRecord(1)[0x36]);
    }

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
        int hits = 0, flags = 0, patches = 0, effects = 0;
        block.BreakEffects += _ => effects++;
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
            Assert.Equal(phase == 0 && i > 0 ? 1 : 0, effects);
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
    [InlineData(false)]
    [InlineData(true)]
    public void X3HornetTerrainStartsTheFourUpdateBreakAfterTheLethalFrame(bool bounded)
    {
        PrepareTerrainGroup(bounded, 0);
        var player = Target();
        var block = engine.Entities.Create<Breakable>(new
        {
            Origin = new Vector(160, 128), SpawnWithGroup = true,
            DestructionMask = 1, ReplaceMapOnBreak = false
        }).Target;
        block.Place(false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(block));
        block.Spawn();
        engine.CompleteGameplaySpawns();
        int breaks = 0;
        block.Broken += _ => breaks++;

        // Weapons precede both the camera scanner and the terrain actor.
        player.Hurt(block, block.Health);
        Assert.True(block.Health == 0 && block.Alive && !block.MarkedToRemove);
        for (long i = 0; i <= 5; i++)
        {
            typeof(XSharp.Engine.BaseEngine).GetProperty("FrameCounter")!.SetValue(engine, i);
            TickTerrain(scanner);
            if (i <= 1)
            {
                block.PreThink();
                block.DoFrame();
                block.PostThink();
            }
            Assert.Equal(i > 0, block.DestructionLatched);
            Assert.Equal(i > 0 ? 1 : 0, breaks);
            Assert.Equal(i > 0 && bounded ? 5 - (int)i : 0, block.SlotUpdates);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3HornetTerrainReservesTheEntranceButWaitsForTheRoomDoorToReleaseIt(bool bounded)
    {
        PrepareTerrainGroup(bounded, 0);
        var player = Target();
        var blocks = Enumerable.Range(0, 8).Select(i =>
        {
            var block = engine.Entities.Create<Breakable>(new
            {
                Origin = new Vector(3600 + 32 * i, 128), SpawnWithGroup = true, KillOnOffscreen = false
            }).Target;
            block.TargetName = $"terrain_{i}";
            block.Place(false);
            return block;
        }).ToArray();
        var entrance = engine.Entities.Create<CameraGroup>(new
        {
            Origin = new Vector(2944, 128), MinimumScrollX = 2816, MaximumScrollX = 5888,
            Members = string.Join(",", blocks.Reverse().Select(block => block.TargetName))
        }).Target;
        entrance.Place();
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        player.StartBossDoorCrossing(holdCameraTriggers: true);
        engine.Camera.SetOrigin(2688 + 128, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(entrance.Spawning);
        FinishSpawn(scanner);
        FinishSpawn(entrance);
        var slot = entrance.CameraEventSlotAddress;
        Assert.Equal(bounded, slot != 0);
        void Tick()
        {
            TickTerrain(scanner);
            entrance.PreThink();
            entrance.DoFrame();
            entrance.PostThink();
        }

        // The event is visible for much longer than eight visits before
        // scrolling reaches the retention band. Closing is still restricted.
        for (int x = 2688; x <= 2816; x += 4)
        {
            engine.Camera.SetOrigin(x + 128, 128, false);
            Tick();
            Assert.True(entrance.Alive && !entrance.MarkedToRemove);
            Assert.Equal(slot, entrance.CameraEventSlotAddress);
            Assert.All(blocks, b => Assert.False(b.Spawning || b.Alive));
        }
        player.RestoreRoomExitSpeed(0);
        for (int i = blocks.Length - 1; i >= 0; i--)
        {
            Tick();
            Assert.True(blocks[i].Spawning);
            Assert.All(blocks.Take(i), b => Assert.False(b.Spawning || b.Alive));
            FinishSpawn(blocks[i]);
        }
        Tick();
        Tick();
        Assert.True(entrance.Alive && !entrance.MarkedToRemove);
        Assert.All(blocks, b => Assert.True(b.Alive && !b.MarkedToRemove));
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
