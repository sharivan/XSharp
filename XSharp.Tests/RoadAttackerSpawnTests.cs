using Moq.Protected;
using RideArmorDust = XSharp.Objects.X1.RideArmorDust;
using XSharp.Graphics.X1;
using XSharp.NPCs.X1;
using Dialogue = XSharp.Engine.Entities.HUD.Dialogue;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    public sealed class FailingCleanupSprite : Sprite
    {
        protected override Box GetHitbox() => Box.EMPTY_BOX;
        protected override void OnCleanup() => throw new InvalidOperationException("cleanup failed");
    }

    [Fact]
    public void CleanupFailureReportsLayerMembershipAfterUnlinking()
    {
        PrepareEventSpawning();
        var sprite = engine.Entities.Create<FailingCleanupSprite>().Target;
        var layer = Get<List<Sprite>[]>("sprites")[sprite.Layer];
        layer.Add(sprite);
        var failure = Assert.Throws<System.Reflection.TargetInvocationException>(() => FinishRemoval(sprite));
        var error = Assert.IsType<InvalidOperationException>(failure.InnerException);
        Assert.Equal("cleanup failed", error.Message);
        Assert.DoesNotContain(sprite, layer);
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var path = XSharp.Engine.Diagnostics.FatalErrorReports.Write(error, temp.FullName, false);
            Assert.Contains($"priority -1 | count {layer.Count} | actual index -1", File.ReadAllText(path!));
        }
        finally { temp.Delete(true); }
    }

    [Fact]
    public void InvalidRemovalLayerReportsThePendingBodyThroughReflection()
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        var body = engine.Entities.Create<RoadAttackerBody>().Target;
        body.Layer = int.MaxValue;
        int slot = body.Index;
        var failure = Assert.Throws<System.Reflection.TargetInvocationException>(() => FinishRemoval(body));
        Assert.IsType<IndexOutOfRangeException>(failure.InnerException);
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var path = XSharp.Engine.Diagnostics.FatalErrorReports.Write(failure, temp.FullName, false);
            string log = File.ReadAllText(path!);
            Assert.Contains($"RemoveEntity {typeof(RoadAttackerBody).FullName} | index {slot} |", log);
            Assert.Contains($"force False | layer {int.MaxValue} | priority", log);
        }
        finally { temp.Delete(true); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RoadAttackerBodyCancelledWithItsOwnerKeepsRenderOrder(bool registerBody)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Floor();
        Target();
        var car = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(100, 100) }).Target;
        car.Spawn();
        car.CreateResources();
        engine.spawnedEntities.Remove(car);
        FinishSpawn(car);
        var body = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());
        var layer = Get<List<Sprite>[]>("sprites")[body.Layer];
        Assert.Contains(car, layer);
        Assert.True(body.Spawning);
        if (registerBody)
        {
            engine.spawnedEntities.Remove(body);
            FinishSpawn(body);
            Assert.Contains(body, layer);
        }
        else
        {
            Assert.Equal(-1, body.Priority);
            Assert.DoesNotContain(body, layer);
        }
        int slot = body.Index;
        car.Kill();
        Assert.True(body.MarkedToRemove);
        FinishRemoval(body);
        Assert.False(engine.spawnedEntities.Remove(slot));
        Assert.DoesNotContain(body, layer);
        Assert.Equal(-1, body.Priority);
        Assert.Equal(layer.IndexOf(car), car.Priority);
        Assert.False(body.Spawning);
        FinishRemoval(car);
        Assert.DoesNotContain(car, layer);
    }

    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 6)]
    public void RoadAttackerFragmentsSharePendingEffectSlots(bool originalSlots, int expected)
    {
        Prepare(typeof(RoadAttacker));
        PrepareBusterSheet();
        engine.UseOriginalObjectSlots = originalSlots;
        var type = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        for (int i = 0; i < 29; i++)
            engine.Entities.Create<X1LemonImpact>(new { NativeSlot = i }).Target.Spawn();

        RoadAttackerDebris.Emit(engine, (100, 100), Direction.LEFT, 4);
        var parts = engine.Entities.OfType<RoadAttackerDebris>().ToArray();
        Assert.Equal(Enumerable.Range(29, expected), parts.Select(part => part.NativeSlot).Order());
        Assert.Null(engine.FindFreeX1SmallEffectSlot(31));
    }

    [Fact]
    public void LemonImpactPreservesEffectFractionsAndKeepsTheFiringSlotAfterDeath()
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        PrepareBusterSheet();
        var type = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 7] = 32;
        pool.RestoreVacantRecords(ram);
        X1LemonImpact.Emit((120.75, 100.25), 0x1268);
        var effect = Assert.Single(engine.Entities.OfType<X1LemonImpact>());
        engine.spawnedEntities.Remove(effect);
        FinishSpawn(effect);
        Assert.Equal(new Vector(120, 100.125), effect.Origin);
        Assert.Equal(0x1268, effect.SourceShot);
        effect.Kill();
        Assert.True(pool.TryAllocate(7000, out var reused));
        Assert.Equal(0x1928, reused.Address);
        Assert.Equal(0x1268, pool.ReadRetainedWord(7000, 0x1A));
        Assert.Equal(0x78, pool.ReadRetainedByte(7000, 0x1E));
        Assert.Equal(new Vector(50, 30.125), reused.ApplyFractions((50, 30)));
    }

    [Fact]
    public void RoadAttackerFragmentsAndSmokeReuseTheSameSmallEffectFractions()
    {
        Prepare(typeof(RoadAttacker));
        PreparePassenger();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1948 + 4] = 64;
        ram[0x1948 + 7] = 124;
        pool.RestoreVacantRecords(ram);
        engine.Entities.Create<RideArmorDust>(new { NativeSlot = 0 }).Target.Spawn();
        RoadAttackerDebris.Emit(engine, (120, 130), Direction.LEFT, 4);
        var part = engine.Entities.OfType<RoadAttackerDebris>().Single(p => p.NativeSlot == 1);
        Assert.Equal(new Vector(136.25, 130 + 124 / 256.0), part.Origin);
        part.Origin += (0.5, 0.25);
        part.Velocity = (240 / 256.0, -1856 / 256.0);
        part.Kill();
        X1BossSmoke.EmitWithRandomDrift((140, 90));
        var smoke = Assert.Single(engine.Entities.OfType<X1BossSmoke>());
        Assert.Equal(1, smoke.NativeSlot);
        Assert.False(smoke.UpdateAfterCamera);
        Assert.Equal(201, smoke.ControllerPriority);
        Assert.Equal(new Vector(140.75, 90 + 188 / 256.0), smoke.Origin);
        Assert.Equal(new Vector(240 / 256.0, -1856 / 256.0), smoke.Velocity);
        smoke.Kill();
        Assert.Equal(26, pool.FreeCount);
    }

    [Theory]
    [InlineData(false, 32)]
    [InlineData(true, 33)]
    public void RoadAttackerSmokeIntegratesBeforeDecelerationAndRetiresOnSignChange(bool right, int lifetime)
    {
        PrepareEventSpawning();
        PreparePassenger();
        Target();
        engine.Camera.SetOrigin((128, 112), false);
        var smoke = engine.Entities.Create<X1BossSmoke>().Target;
        smoke.DriftRight = right;
        // The last rescued armor puff continues outside the live area.
        int y = right ? 120 : -100;
        smoke.Origin = (120, y);
        smoke.Spawn();
        engine.spawnedEntities.Remove(smoke);
        FinishSpawn(smoke);
        int sign = right ? 1 : -1;
        for (int tick = 1; tick <= lifetime; tick++)
        {
            if (tick > 1)
            {
                smoke.PreThink();
                smoke.DoFrame();
                if (!smoke.MarkedToRemove)
                    smoke.PostThink();
            }
            int travelled = tick * 192 - 3 * tick * (tick - 1);
            Assert.Equal(new Vector(120 + sign * travelled / 256.0, y - 2 * tick), smoke.Origin);
            Assert.Equal(tick == lifetime, smoke.MarkedToRemove);
            if (tick < lifetime)
                Assert.Equal(new Vector(sign * (192 - tick * 6) / 256.0, -2), smoke.Velocity);
        }
    }

    [Fact]
    public void RoadAttackerDamagedArmorDoesNotDrawDriftWhenTheSmallPoolIsFull()
    {
        PreparePassenger();
        engine.UseOriginalObjectSlots = true;
        for (int i = 0; i < 31; i++)
            engine.Entities.Create<RideArmorDust>(new { NativeSlot = i }).Target.Spawn();
        ushort seed = engine.RNG.Value;
        X1BossSmoke.EmitWithRandomDrift((120, 120));
        X1BossSmoke.EmitExhaust((120, 120), 0);
        Assert.Equal(seed, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<X1BossSmoke>());
    }

    [Fact]
    public void IntroImpactExplosionPreservesSlotFractionsThroughPostSpawnAndReuse()
    {
        PrepareExplosionSlotFixture();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var ram = new byte[8192];
        ram[0x1928 + 4] = 64;
        ram[0x1928 + 7] = 124;
        pool.RestoreVacantRecords(ram);
        engine.SpawnX1ImpactExplosion((7352, 402));
        var burst = Assert.Single(engine.Entities.OfType<X1SmallExplosionEffect>());
        burst.CreateResources();
        burst.NotifySpawn();
        burst.PostSpawn();
        Assert.Equal(new Vector(7352.25, 402.484375), burst.Origin);
        Assert.Equal(ExplosionEffectSound.NONE, burst.EffectSound);
        burst.Kill();
        Assert.True(pool.TryAllocateAt(999, 0, out var slot));
        Assert.Equal(new Vector(0.25, 0.484375), slot.ApplyFractions(Vector.NULL_VECTOR));
    }

    [Fact]
    public void IntroDetachedArmBouncesOnceAndStopsDrawingBeforeRetirement()
    {
        PrepareEventSpawning();
        PreparePassenger();
        engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin((7331, 384), false);
        var arm = engine.Entities.Create<IntroArmorFragment>().Target;
        arm.Origin = (7371.5, 414.34375);
        arm.Spawn();
        engine.spawnedEntities.Remove(arm);
        FinishSpawn(arm);
        Assert.False(arm.Visible);
        for (int tick = 1; tick <= 88; tick++)
        {
            arm.PreThink();
            arm.DoFrame();
            if (!arm.MarkedToRemove)
                arm.PostThink();
            Assert.Equal(tick == 88, arm.MarkedToRemove);
            if (tick == 1)
                Assert.Equal(new Vector(7370.5, 411.53125), arm.Origin);
            if (tick == 40)
                Assert.Equal(new Vector(7331.5, 448.09375), arm.Origin);
            if (tick == 41)
                Assert.Equal(new Vector(7330.5, 442.03125), arm.Origin);
            if (tick == 87)
                Assert.Equal(new Vector(7284.5, 549.84375), arm.Origin);
            if (tick < 88)
                Assert.Equal(tick < 79 && (tick & 1) != 0, arm.Visible);
        }
    }

    [Fact]
    public void RoadAttackerFragmentsMatchBothDirectionsInCarsBeforeVile()
    {
        Prepare(typeof(RoadAttacker));
        Vector origin = (512, 512);
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "debris.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToList();
        Assert.Equal(60, rows.Count(row => row[3] == 0));
        Assert.Equal(48, rows.Count(row => row[15] == 0));
        foreach (var group in rows.GroupBy(row => row[0]))
        {
            var order = RoadAttackerDebris.Group(group.First()[1]).ToArray();
            Assert.Equal(order, group.Where(row => row[3] == 0).Select(row => row[4]));
            foreach (var slot in group.GroupBy(row => row[2]))
            {
                var first = slot.First();
                var fragment = engine.Entities.Create<RoadAttackerDebris>().Target;
                fragment.Launch(origin, group.Key == 28 ? Direction.RIGHT : Direction.LEFT, first[4]);
                // Exercise the same word-only writes as the original initializer.
                var ram = new byte[8192];
                ram[first[2] + 4] = (byte) first[5];
                ram[first[2] + 7] = (byte) first[6];
                pool.RestoreVacantRecords(ram);
                engine.RetainX1SmallEffectPosition(fragment, (first[2] - 0x1928) / 32);
                fragment.Spawn();
                fragment.NotifySpawn();
                fragment.PostSpawn();
                foreach (var r in slot)
                {
                    typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)r[11]);
                    engine.Camera.SetOrigin(origin + new Vector(r[12] + 128, r[13] + 128), false);
                    if (r[3] > 0)
                    {
                        fragment.PreThink();
                        fragment.DoFrame();
                        if (!fragment.MarkedToRemove)
                            fragment.PostThink();
                    }
                    string context = $"Frame {r[0] + r[3]}, slot {r[2]:X}, piece {r[4]}";
                    Assert.True(fragment.MarkedToRemove == (r[15] == 0), context + " retirement");
                    if (fragment.MarkedToRemove)
                        continue;
                    Assert.True(fragment.Visible == (r[14] != 0), context + " visibility");
                    // The native effect slot retains subpixels from its last owner.
                    var delta = fragment.Origin - origin;
                    int[] actual = [delta.X.RawValue >> 8, delta.Y.RawValue >> 8,
                        fragment.Velocity.X.RawValue >> 8, -fragment.Velocity.Y.RawValue >> 8,
                        fragment.Image, fragment.Remaining];
                    int[] expected = r[5..11];
                    Assert.True(expected.SequenceEqual(actual),
                        $"Frame {r[0]} slot {r[2]} age {r[3]} expected {string.Join(',', expected)}, got {string.Join(',', actual)}");
                }
            }
        }
    }

    [Fact]
    public void RoadAttackerCameraSpawnUsesItsFirstDispatchOnlyForInitialization()
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Floor();
        Target().Origin = (100, 160);
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        // TAScar 80..83 translated to a floor at Y=192, preserving the four
        // pixels between the event and the 16-pixel tile boundary.
        var car = engine.Entities.Create<RoadAttacker>(new
        {
            Origin = new Vector(160, 180),
            SpawnOnNear = true,
            SpawnOnCameraColumn = true
        }).Target;
        car.Spawn();
        car.CreateResources();
        car.NotifySpawn();
        car.PostSpawn();
        foreach (var expected in new Vector[] { (160, 180), (160, 179.1875), (159.9375, 179.1875) })
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
            Assert.Equal(expected, car.Origin);
        }
    }

    [Fact]
    public void RoadAttackerShedsThreeGroupsOnlyOnDamageStageChanges()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        var player = Target();
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        foreach (int count in new[] { 6, 6, 12 })
        {
            var existing = engine.Entities.OfType<Sprite>().ToHashSet();
            player.Hurt(car, car.Health);
            Tick();
            var fragments = engine.Entities.OfType<Sprite>().Except(existing).ToArray();
            Assert.Equal(count, fragments.OfType<RoadAttackerDebris>().Count());
            Assert.Equal(count == 12 ? 0 : 1, fragments.OfType<ExplosionEffect>().Count());
            if (count == 12)
                break;
            Tick();
            player.Hurt(car, 1);
            for (int i = 0; i < 4; i++)
                Tick();
            Assert.Equal(fragments.Length, engine.Entities.OfType<Sprite>().Except(existing).Count());
        }
    }

    [Theory]
    [InlineData(-33, 100, true)]
    [InlineData(-32, 100, false)]
    [InlineData(287, 100, false)]
    [InlineData(288, 100, true)]
    [InlineData(100, -17, true)]
    [InlineData(100, -16, false)]
    [InlineData(100, 239, false)]
    [InlineData(100, 240, true)]
    public void RoadAttackerShotChecksTheHalfOpenDisplayWindowAtSpawn(int x, int y, bool retire)
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var shot = engine.Entities.Create<RoadAttackerShot>().Target;
        shot.Facing = Direction.LEFT;
        shot.Origin = engine.Camera.LeftTop + (x, y);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(retire, shot.MarkedToRemove);
        Assert.Equal(retire, shot.KilledOnOffscreen);
    }

    [Fact]
    public void DisarmedPassengerUsesTheFullSetOfNativeAssemblyAnchors()
    {
        using var sheet = new MemorySheet();
        RoadAttackerPassenger.AddFrames(sheet);
        var poses = sheet.GetFrameSequence("Original");
        var pilots = sheet.GetFrameSequence("Pilot");
        var body = poses[27].X1Pieces;
        var pilot = pilots[0].X1Pieces;
        Assert.NotNull(body);
        Assert.NotNull(pilot);

        // $8F:D0ED. A flattened region may split at a seam, but its OBJ
        // must still enter and leave as a single 8x8 or 16x16 unit.
        (int X, int Y, int Size)[] native =
        [
            (5,-23,16), (-2,-35,16), (-10,-27,8), (-22,-23,8), (-22,-15,8), (-14,-23,8),
            (-28,-13,8), (-4,-22,8), (-12,-22,8), (-20,-22,8), (-4,-14,8), (-4,-6,8),
            (3,-22,16), (-20,-14,16), (-18,-34,8), (-10,-35,8), (-1,-43,8), (-9,-43,8),
            (-14,2,8), (-14,-4,8), (2,1,16), (-6,2,16), (-12,1,16), (-6,17,8), (2,9,16),
            (-12,9,16), (-11,4,8), (-22,-4,8), (-26,4,16), (-7,25,8), (1,25,8), (9,25,8),
            (-5,25,8), (-13,25,8), (-21,25,8), (-20,17,8), (12,-6,8), (4,-6,8)
        ];
        foreach (bool mirror in new[] { false, true })
        {
            var anchors = new HashSet<(int, int, int)>();
            void Include(X1SpritePieces assembly, int dx, int dy)
            {
                foreach (var part in assembly.Parts)
                {
                    var (x, y) = X1SpritePieces.Offset(part, mirror, false);
                    anchors.Add((x + (mirror ? dx : -dx), y + dy, part.Size));
                    Assert.True(assembly.NeedsSplit(319 - x, 320, mirror));
                }
            }
            Include(body, -2, -1);
            Include(pilot, 14, -40);
            Assert.Equal(native.Length, anchors.Count);
            foreach (var (x, y, size) in native)
                Assert.Contains((mirror ? x : -x - size, y, size), anchors);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RoadAttackerShotKeepsOnlyTheInnerHalfAtTheLastColumn(bool mirror)
    {
        using var sheet = new MemorySheet();
        XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, RoadAttackerShot.Data);
        var frame = sheet.GetFrameSequence("Original")[0];
        var pieces = frame.X1Pieces;
        Assert.NotNull(pieces);
        Assert.Equal(2, pieces.Parts.Length);
        Assert.False(pieces.NeedsSplit(253, 256, mirror));
        Assert.True(pieces.NeedsSplit(255, 256, mirror));
        Assert.False(pieces.NeedsSplit(258, 256, mirror));
        // TAScar 595, 686, 767. The slot is still active at X=255.
        var inner = Assert.Single(pieces.Parts.Where(piece =>
        {
            var (x, y) = X1SpritePieces.Offset(piece, mirror, false);
            return X1SpritePieces.Submitted(255 + x, 167 + y, 256, 224);
        }));
        Assert.Equal((-8, -4), X1SpritePieces.Offset(inner, mirror, false));
        Assert.Equal(8, inner.Frame.SourceBox.Width.Floor());
    }

    [Fact]
    public void RoadAttackerShotsRetireAtRecordedCameraEdges()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var samples = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "road-shots.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(613, samples.Length);
        Assert.Equal(9, samples.Select(r => r[0]).Distinct().Count());
        foreach (var lifetime in samples.GroupBy(r => r[0]))
        {
            var shot = engine.Entities.Create<RoadAttackerShot>().Target;
            shot.Facing = Direction.RIGHT;
            var shift = new Vector(lifetime.First()[3] - 64, 256);
            foreach (var r in lifetime)
            {
                engine.Camera.SetOrigin(new Vector(r[3] + 128, r[4] + 128) - shift, false);
                var position = new Vector(FixedSingle.FromSubpixels(r[5]), FixedSingle.FromSubpixels(r[6])) - shift;
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)r[2]);
                if (r[2] == lifetime.Key + 1)
                {
                    shot.Origin = position;
                    shot.Spawn();
                    shot.CreateResources();
                    shot.NotifySpawn();
                    shot.PostSpawn();
                }
                // The engine also dispatches the controller on the activation tick.
                if (!shot.MarkedToRemove)
                {
                    shot.PreThink();
                    shot.DoFrame();
                    if (!shot.MarkedToRemove)
                        shot.PostThink();
                }
                string context = $"Frame {r[2]} slot {r[1]:X}";
                Assert.True(shot.Origin == position, context + " motion");
                Assert.True(shot.MarkedToRemove == (r[7] == 0), context + " retirement");
            }
            Assert.True(shot.KilledOnOffscreen);
        }
    }

    [Fact]
    public void RoadAttackerShotsReservePendingSlotsAndReuseReleasedFractions()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        for (int i = 0; i < 7; i++)
            Assert.True(pool.TryAllocate(5000 + i, out _));
        Assert.True(RoadAttackerShot.Emit((100, 100), Direction.LEFT));
        Assert.False(RoadAttackerShot.Emit((100, 100), Direction.RIGHT));
        var shot = Assert.Single(engine.Entities.OfType<RoadAttackerShot>());
        Assert.Equal(new Vector(76, 88), shot.Origin);
        Assert.Equal(0, pool.FreeCount);
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.Origin += new Vector(FixedSingle.FromSubpixels(40), FixedSingle.FromSubpixels(152));
        shot.Kill();
        FinishRemoval(shot);
        Assert.Equal(1, pool.FreeCount);
        Assert.True(RoadAttackerShot.Emit((100, 100), Direction.RIGHT));
        var next = Assert.Single(engine.Entities.OfType<RoadAttackerShot>());
        Assert.Equal(new Vector(124, 88) + new Vector(FixedSingle.FromSubpixels(40), FixedSingle.FromSubpixels(152)), next.Origin);
    }

    [Fact]
    public void RoadAttackerDeliveryRequiresThreeFreeSlotsAndReleasesCancelledReservations()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
        carrier.Spawn();
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        for (int i = 0; i < 13; i++)
            Assert.True(slots.Pool.TryAllocate(5000 + i, out _));
        carrier.Emit((100, 100));
        Assert.Empty(engine.Entities.OfType<RoadAttacker>());
        Assert.Equal(2, slots.Pool.FreeCount);
        slots.Pool.Release(5000, Vector.NULL_VECTOR);
        carrier.Emit((100, 100));
        var car = Assert.Single(engine.Entities.OfType<RoadAttacker>());
        Assert.Equal(2, slots.Pool.FreeCount);
        // Another entity can take a slot before the queued car initializes.
        Assert.True(slots.Pool.TryAllocate(5000, out _));
        engine.AdvanceEntityControllers(false);
        Assert.True(car.MarkedToRemove);
        Assert.False(car.Visible);
        Assert.DoesNotContain<Entity>(car, Get<EntitySet<Entity>>("aliveEntities").AsEnumerable());
        Assert.Equal(2, slots.Pool.FreeCount);
        Assert.Empty(engine.Entities.OfType<RoadAttackerBody>());
        Assert.Empty(engine.Entities.OfType<RoadAttackerClamp>());
    }

    [Fact]
    public void RoadAttackerDeliveriesEarnCreditOnlyAfterBothShellsRetire()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        var player = Target();
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
        carrier.Spawn();
        carrier.NotifySpawn();
        carrier.PostSpawn();
        const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
        var shift = new Vector(7168, 256);
        var slots = RoadAttackerCarrier.EnemySlots(engine);
        Assert.True(slots.TryReserveUntilDeath(carrier, out var ship));
        Assert.Equal(0xE68, ship.Address);
        // The preceding Jamminger leaves the fractional bytes in $0EA8.
        Assert.True(slots.Pool.TryAllocate(5000, out var previous));
        Assert.Equal(0xEA8, previous.Address);
        Assert.True(slots.Pool.TryAllocate(5001, out var oldCar));
        Assert.Equal(0xEE8, oldCar.Address);
        slots.Pool.Release(5000, new Vector(FixedSingle.FromSubpixels(212), FixedSingle.FromSubpixels(6)));
        slots.Pool.Release(5001, new Vector(FixedSingle.FromSubpixels(64), FixedSingle.FromSubpixels(240)));
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        engine.PlayerBuster = BusterProfile.X1Strict;
        var sheet = PrepareBusterSheet();
        player.Direction = Direction.LEFT;
        var shots = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivery-shots.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToLookup(row => row[0]);
        var launches = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivery-launches.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(row => row[0]);
        var activeShots = new Dictionary<int, (BusterWeapon Shot, int End)>();
        var shotPool = SnesObjectPoolController.GetOrCreate(engine, 0x1228, 64, 8).Pool;
        var seeds = launches.Values.GroupBy(row => row[1]).Select(group => group.First()).ToArray();
        foreach (var seed in seeds)
        {
            Assert.True(shotPool.TryAllocate(seed[1], out var initial));
            Assert.Equal(seed[1], initial.Address);
        }
        foreach (var seed in seeds)
            shotPool.Release(seed[1], new Vector(FixedSingle.FromSubpixels(seed[8]), FixedSingle.FromSubpixels(seed[9])));
        var inputs = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivery-input.csv"))
            .Skip(1).Select(line => line.Split(',')).ToDictionary(row => int.Parse(row[0]), row => row[1] == "1");
        var charge = new XSharp.Gameplay.X1.X1BusterChargeControl();
        bool held = false;
        var blocked = new List<int>();
        var cameras = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivery-camera.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(row => row[0]);
        var impacts = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivery-impacts.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(row => row[0]);
        var liveImpacts = new Dictionary<X1LemonImpact, int>();
        var impactType = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[impactType.AssemblyQualifiedName!] = new(impactType) { Called = true };
        int samples = 0, released = 0;
        void AdvanceShots(int frame)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)frame);
            if (cameras.TryGetValue(frame, out var camera))
                engine.Camera.SetOrigin(new Vector(camera[1] + 128, camera[2] + 128) - shift, false);
            bool pressed = inputs.TryGetValue(frame, out bool next) && next;
            held = inputs.GetValueOrDefault(frame, held);
            bool canFire = activeShots.Count < engine.PlayerBuster.MaximumShots;
            var request = charge.Step(held, arms: false, canEmit: canFire,
                frozen: activeShots.Values.Any(pair => pair.Shot is X1FullCharge)).WeaponRequest;
            if (pressed && !canFire)
                blocked.Add(frame);
            bool fire = pressed && canFire || request != 0;
            Assert.True(fire == launches.ContainsKey(frame), $"Unexpected buster admission at {frame}");
            if (fire)
            {
                var launch = launches[frame];
                Assert.Equal(launch[2] == 3 ? 8 : 0, request);
                player.Direction = launch[4] == 0 ? Direction.LEFT : Direction.RIGHT;
                player.Origin = new Vector(FixedSingle.FromSubpixels(launch[5]), FixedSingle.FromSubpixels(launch[6])) - shift;
                byte pose = (byte)launch[3];
                BusterWeapon shot = request == 8
                    ? (BusterWeapon)engine.ShootCharged(player, player.Origin, pose).Target
                    : (BusterWeapon)engine.ShootLemon(player, player.Origin, false, pose).Target;
                Get<EntitySet<Entity>>("spawnedEntities").Remove(shot);
                shot.NotifySpawn();
                shot.PostSpawn();
                shot.CheckTouchingEntities = false;
                Assert.True(shotPool.TryGetOwnedSlot(shot.Index, out var allocation));
                Assert.Equal(launch[1], allocation.Address);
                activeShots.Add(launch[1], (shot, launch[7]));
            }
            foreach (var (slot, (shot, end)) in activeShots.ToArray())
            {
                shot.PreThink();
                shot.DoFrame();
                if (!shot.MarkedToRemove)
                    shot.PostThink();
                Assert.True(shot.MarkedToRemove == (frame == end),
                    $"Frame {frame}, slot {slot:X}, {shot.GetType().Name} at {shot.Origin}, expected release {end}");
                if (shot.MarkedToRemove)
                {
                    Assert.False(shotPool.TryGetOwnedSlot(shot.Index, out _));
                    activeShots.Remove(slot);
                    released++;
                }
            }
            var pending = Get<EntitySet<Entity>>("spawnedEntities");
            var effects = pending.OfType<X1LemonImpact>();
            if (impacts.Remove(frame, out var point))
            {
                var effect = Assert.Single(effects);
                var contact = new Vector(point[1], point[2]) - shift;
                Assert.True(effect.Origin.RoundToFloor() == contact, $"Frame {frame}: expected {contact}, got {effect.Origin}");
                pending.Remove(effect);
                FinishSpawn(effect);
                liveImpacts.Add(effect, frame);
            }
            else
                Assert.Empty(effects);
            foreach (var (impact, start) in liveImpacts.ToArray())
            {
                int age = frame - start;
                impact.PreThink();
                impact.DoFrame();
                Assert.Equal(age == 7, impact.MarkedToRemove);
                if (impact.MarkedToRemove)
                {
                    liveImpacts.Remove(impact);
                    continue;
                }
                Assert.Equal(age < 4 ? 137 : age < 6 ? 154 : 172,
                    sheet.GetFrameSequence(impact.CurrentAnimation.FrameSequenceName)[impact.CurrentAnimation.CurrentFrame].SourceBox.Left.Floor());
                impact.PostThink();
            }
            // Simulate fragments between deliveries as well. Leaving the first
            // car's debris queued would exhaust the small-effect pool.
            foreach (var piece in engine.Entities.OfType<RoadAttackerDebris>().Where(p => !p.MarkedToRemove).ToArray())
            {
                if (piece.Spawning)
                {
                    pending.Remove(piece);
                    FinishSpawn(piece);
                }
                piece.PreThink();
                piece.DoFrame();
                if (!piece.MarkedToRemove)
                    piece.PostThink();
            }
            foreach (var row in shots[frame])
            {
                var shot = activeShots[row[1]].Shot;
                Vector expected = new Vector(FixedSingle.FromSubpixels(row[4]), FixedSingle.FromSubpixels(row[5])) - shift;
                Assert.True(shot.Origin == expected, $"Frame {frame}, slot {row[1]:X}: expected {expected}, actual {shot.Origin}");
                Assert.True(shot.Alive && !shot.MarkedToRemove && shot.Damage > 0);
                // The charge retains unused slot velocity until launch.
                if (shot is not X1FullCharge { Firing: true })
                    Assert.Equal(FixedSingle.FromSubpixels(row[6]), shot.Velocity.X);
                var size = row[2] == 0 ? (8, 8) : row[3] switch
                {
                    0 => (18, 22), 1 => (26, 22), 2 => (36, 34), _ => (42, 34)
                };
                Assert.Equal(size, (shot.Hitbox.Width.Floor(), shot.Hitbox.Height.Floor()));
                samples++;
            }
        }
        var flight = new RoadCarrierMotion(7040, 256);
        var combat = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "delivered-combat.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(row => row[0]);
        var clamps = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "clamp.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(row => row[0]);
        Assert.Equal(340, clamps.Count);
        int delivered = 0, checkedFrames = 0;
        RoadAttackerClamp clamp = null!;
        RoadAttacker car = null!;
        RoadAttackerBody shell = null!;
        RoadAttackerMotion motion = null!;
        var retirements = new List<int>();
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "carrier.csv")).Skip(1))
        {
            var sample = Array.ConvertAll(line.Split(','), int.Parse);
            int retired = (int)type.GetField("retired", flags)!.GetValue(carrier)!;
            Assert.Equal(sample[4], retired);
            int Random() => sample[6] switch { 200 => 0, 30 => 2, 100 => 4, 60 => 6, _ => throw new InvalidDataException(line) };
            bool emitted = false;
            flight.Advance(sample[3], (sample[2] & 1) == 0, Random, origin =>
            {
                carrier.Emit(origin - shift);
                emitted = true;
                delivered++;
            }, retired, _ => throw new InvalidOperationException());
            carrier.Origin = flight.Position - shift;
            player.Origin = new Vector(sample[3], 431) - shift;
            if (sample[0] == 5 && sample[1] <= 475)
                AdvanceShots(sample[1]);
            if (sample[0] != 5 || !combat.TryGetValue(sample[1], out var r))
            {
                Assert.False(emitted);
                continue;
            }
            checkedFrames++;
            Assert.Equal(r[1] == 0, emitted);
            var position = new Vector(FixedSingle.FromSubpixels(r[11]), FixedSingle.FromSubpixels(r[12])) - shift;
            if (emitted)
            {
                engine.AdvanceEntityControllers(false);
                car = engine.Entities.OfType<RoadAttacker>().Single(c => !c.MarkedToRemove);
                Assert.True(slots.Pool.TryGetOwnedSlot(car.Index, out var owned));
                Assert.Equal(0xEA8, owned.Address);
                Assert.Equal(position, car.Origin);
                Assert.True(car.Alive);
                shell = engine.Entities.OfType<RoadAttackerBody>().Single(s => !s.MarkedToRemove);
                clamp = engine.Entities.OfType<RoadAttackerClamp>().Single(s => !s.MarkedToRemove);
                Assert.True(shell.Alive);
                Assert.True(clamp.Alive);
                Assert.Equal(0xEE8, shell.Slot.Address);
                Assert.Equal(0xF28, clamp.Slot.Address);
                Assert.True(clamp.Priority < car.Priority && clamp.Priority < shell.Priority);
                motion = (RoadAttackerMotion)typeof(RoadAttacker).GetField("motion", flags)!.GetValue(car)!;
            }
            else
            {
                static void Tick(Entity actor)
                {
                    if (actor.MarkedToRemove) return;
                    actor.PreThink();
                    actor.DoFrame();
                    actor.PostThink();
                }
                // Supply completed player and shot positions for the actor pass.
                // Keep the fixture player out of the global spawn-only updates.
                engine.UpdatePlayerPhysicsBeforeActors = true;
                Tick(car);
                engine.UpdatePlayerPhysicsBeforeActors = false;
                Tick(shell);
                Tick(clamp);
            }
            if (clamps.Remove(sample[1], out var expectedClamp))
            {
                Assert.Equal(expectedClamp[1], r[1]);
                Assert.Equal(new Vector(expectedClamp[2], expectedClamp[3]), (carrier.Origin + shift).RoundToFloor());
                AssertClamp(clamp, expectedClamp, shift);
            }
            if (sample[1] == 177)
            {
                // The shot impact at $1928 precedes six fragments at $1948..$19E8.
                Assert.Equal(0, Assert.Single(liveImpacts.Keys).NativeSlot);
                var pieces = engine.Entities.OfType<RoadAttackerDebris>();
                Assert.Equal(Enumerable.Range(1, 6), pieces.Select(piece =>
                    Assert.IsAssignableFrom<IX1SmallPoolEffect>(piece).NativeSlot).Order());
            }
            Assert.Equal(r[2], (int)type.GetField("retired", flags)!.GetValue(carrier)!);
            Assert.Equal(r[3] == 0, car.MarkedToRemove);
            Assert.Equal(car.MarkedToRemove, shell.MarkedToRemove);
            if (r[3] == 0)
            {
                Assert.False(slots.Pool.TryGetOwnedSlot(car.Index, out _));
                Assert.False(slots.Pool.TryGetOwnedSlot(shell.Index, out _));
                retirements.Add(r[0]);
                continue;
            }
            var bounds = ((IX1BusterTarget)car).BusterHitbox;
            bool stripped = r[0] is >= 178 and < 236 or >= 427;
            Assert.Equal(car.Origin + (0, stripped ? 2 : -2), bounds.Center);
            Assert.Equal(stripped ? 56 : 48, bounds.Width.Floor());
            Assert.Equal(stripped ? 16 : 24, bounds.Height.Floor());
            Assert.Equal(car.Origin.RoundToFloor() + new Vector(0.25, r[15] + 0.9375), shell.Origin);
            Assert.Equal(r[1] >= 169, clamp.MarkedToRemove);
            int[] observed = [car.Health.Ceil(), motion.Phase, motion.Step,
                (car.Origin.X + shift.X).RawValue >> 8, (car.Origin.Y + shift.Y).RawValue >> 8,
                motion.Wheels.Frame, car.BodyFrame, car.BodyOffset];
            Assert.True(observed.SequenceEqual(r[8..]), $"Expected {string.Join(',', r)}, actual {string.Join(',', observed)}");
        }
        Assert.Equal(2, delivered);
        Assert.Equal(new[] { 225, 228 }, blocked);
        Assert.Equal(26, launches.Count);
        Assert.Empty(impacts);
        Assert.Empty(liveImpacts);
        Assert.Equal(24, released);
        Assert.Equal(2, activeShots.Count);
        Assert.Equal(229, samples);
        Assert.Empty(clamps);
        Assert.Equal(376, checkedFrames);
        Assert.Equal(10, flight.Phase);
        Assert.Equal(new[] { 236, 475 }, retirements);
    }

    [Fact]
    public void RoadAttackerDamageEmitsTwoBurstsBeforeTheFourDestructionBursts()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        var player = Target();
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        var expected = new List<Vector>();
        for (int phase = 0; phase < 2; phase++)
        {
            player.Hurt(car, car.Health);
            Tick();
            expected.Add(car.Origin.RoundToFloor());
            Assert.Equal(expected, engine.Entities.OfType<ExplosionEffect>().Select(effect => effect.Origin));
            Tick();
        }
        player.Hurt(car, car.Health);
        Tick();
        var origin = car.Origin;
        for (int tick = 1; tick <= 15; tick++)
        {
            Tick();
            int? offset = tick switch { 1 => 0, 5 => -16, 10 => 8, 15 => -8, _ => null };
            if (offset.HasValue)
                expected.Add(origin.RoundToFloor() + (offset.Value, 0));
            Assert.Equal(expected, engine.Entities.OfType<XSharp.Engine.Entities.Effects.ExplosionEffect>()
                .Select(effect => effect.Origin).ToList());
            Assert.Equal(tick == 15, car.MarkedToRemove);
        }
    }

    [Fact]
    public void RoadAttackerBodyHidesBeyondDisplayMarginAndReturnsWithoutRespawning()
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Floor();
        Target();
        var car = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(100, 100) }).Target;
        car.Spawn();
        car.CreateResources();
        engine.spawnedEntities.Remove(car);
        FinishSpawn(car);
        var shell = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());
        engine.spawnedEntities.Remove(shell);
        FinishSpawn(shell);
        var camera = engine.Camera;
        void Check(int x, int y, bool visible)
        {
            car.Origin = new Vector(camera.Left.Floor() + x, camera.Top.Floor() + y - car.BodyOffset);
            shell.PreThink();
            shell.DoFrame();
            shell.PostThink();
            Assert.Equal(visible, shell.Visible);
            Assert.True(shell.Alive);
            Assert.False(shell.MarkedToRemove);
        }
        Check(-32, 100, true);
        Check(-33, 100, false);
        // The previous view included a three-pixel pulse (TAScar 1017).
        Set("entityCameraShakeOffset", new Vector(3, 0));
        Check(-31, 100, false);
        Set("entityCameraShakeOffset", Vector.NULL_VECTOR);
        Check(-31, 100, true);
        Check(camera.Width.Floor() + 31, 100, true);
        Check(camera.Width.Floor() + 32, 100, false);
        Check(100, -16, true);
        Check(100, -17, false);
        Check(100, camera.Height.Floor() + 15, true);
        Check(100, camera.Height.Floor() + 16, false);
        Check(100, 100, true);
    }

    [Fact]
    public void RoadAttackerArrivalAppliesTheRequestedLimitAfterScrollAndShake()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(0, 256, 7168, 224);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new XSharp.Engine.World.World(4, 32));
        engine.Camera.SetOrigin((7006, 384), false);
        var player = Target();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManXStrict);
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
        carrier.Spawn();
        engine.spawnedEntities.Remove(carrier);
        FinishSpawn(carrier);
        long clock = 141;
        void Advance(int x)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, ++clock);
            player.Origin = (x, 419);
            carrier.PreThink();
            carrier.DoFrame();
            carrier.PostThink();
            engine.Camera.SetOrigin((x, 384));
            carrier.OnCameraUpdated();
        }

        // TAScar 929 requests the lock after camera motion. The effective
        // limit starts changing on 930, before the first page transfer.
        Advance(7008);
        Assert.Equal(6880, engine.Camera.Left.Floor());
        Assert.Equal(0, engine.CameraConstraintsBox.Left.Floor());
        Advance(7009);
        Assert.Equal(6881, engine.Camera.Left.Floor());
        Assert.Equal(6883, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(7680, engine.CameraConstraintsBox.Right.Floor());
        var tremor = Assert.IsAssignableFrom<ICameraShakeSource>(carrier);
        var backdrop = Assert.IsAssignableFrom<IBackgroundScrollSource>(carrier);
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "carrier-background.csv"))
            .Skip(1).Take(36).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(36, rows.Length);
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            Assert.Equal(931 + i, row[1]);
            Advance(7011 + 3 * i / 2);
            Assert.Equal(new Vector(row[4], row[5]), carrier.Origin.RoundToFloor());
            Assert.Equal(row[2], (engine.Camera.Left + tremor.CameraShakeOffset.X).Floor());
            Assert.Equal(System.Math.Min(6976, row[2] + 2), engine.CameraConstraintsBox.Left.Floor());
            var pulse = backdrop.BackgroundVisible && tremor.ShakeBackground ? tremor.CameraShakeOffset : Vector.NULL_VECTOR;
            Assert.Equal(new Vector(row[6], row[7]), backdrop.BackgroundCameraPosition + pulse);
        }
    }

    [Theory]
    [InlineData(0, 255, 255.5, 257)]
    [InlineData(1, 256, 255.5, 256)]
    public void RoadAttackerDeliveryTracksLiveCarrierAndDetachesOnLoss(byte clockOffset, double firstY, double secondY, double thirdY)
    {
        Prepare(typeof(RoadAttacker));
        PrepareEventSpawning();
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(0, 256, 7168, 224);
        ((Entity)engine.Camera).Origin = (7140, 384);
        Target().Origin = (7150, 436);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new XSharp.Engine.World.World(4, 32));
        engine.UseOriginalObjectSlots = true;
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
        carrier.Spawn();
        engine.spawnedEntities.Remove(carrier);
        carrier.Origin = (6848, 384);
        FinishSpawn(carrier);
        var backdrop = Assert.IsAssignableFrom<IBackgroundScrollSource>(carrier);
        Assert.False(backdrop.ControlsBackground);
        int frame = 0;
        void Update()
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)++frame);
            foreach (var actor in Get<EntitySet<Entity>>("aliveEntities"))
                if (!actor.MarkedToRemove)
                    actor.PreThink();
            engine.AdvanceEntityControllers(false);
        }
        Update();
        Assert.Equal(6976, engine.CameraConstraintsBox.Left.Floor());
        Assert.True(engine.Camera.Left >= 6880, engine.Camera.Left.ToString());
        // Allocation (TAScar 930) precedes the first page transfer (931).
        Update();
        Assert.False(backdrop.ControlsBackground);
        Assert.True(RoadAttackerCarrier.EnemySlots(engine).Pool.TryGetOwnedSlot(carrier.Index, out _));
        for (int tick = 1; tick <= 35; tick++)
        {
            Update();
            Assert.True(backdrop.ControlsBackground);
            Assert.Equal(tick == 35, backdrop.BackgroundVisible);
            Assert.True(backdrop.UpperBackgroundOverActors);
        }
        // The imported $0B9C phase can be odd relative to the sandbox clock.
        // A one-tick offset reproduces TAScar 966..968 (179, 180, 181).
        engine.Player.AlignX1LogicClock((byte)(frame + clockOffset));
        foreach (double y in new[] { firstY, secondY, thirdY })
        {
            Update();
            Assert.Equal((FixedSingle)y, carrier.Origin.Y);
        }
        while (frame < 350 && !engine.Entities.OfType<RoadAttacker>().Any())
            Update();
        var car = Assert.Single(engine.Entities.OfType<RoadAttacker>());
        var shell = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());
        var clamp = Assert.Single(engine.Entities.OfType<RoadAttackerClamp>());
        Assert.True(carrier.ControllerPriority < car.ControllerPriority);
        Assert.True(car.ControllerPriority < shell.ControllerPriority);
        Assert.True(car.ControllerPriority < clamp.ControllerPriority);
        for (int tick = 0; tick <= 48; tick++)
        {
            if (tick > 0)
                Update();
            Assert.True(car.Alive && shell.Alive && clamp.Alive);
            Assert.True(backdrop.ControlsBackground);
            Assert.False(backdrop.RepeatHorizontally);
            Assert.Equal(new Vector(2848, 336) + engine.Camera.LeftTop.RoundToFloor() - carrier.Origin.RoundToFloor(),
                backdrop.BackgroundCameraPosition);
            Assert.Equal(carrier.Origin.RoundToFloor() + (0, tick - 33), clamp.Origin.RoundToFloor());
            if (tick > 0)
                Assert.Equal(carrier.Origin.RoundToFloor() + (0, tick - 44), car.Origin.RoundToFloor());
        }
        carrier.Kill();
        Update();
        Assert.True(car.MarkedToRemove && shell.MarkedToRemove && clamp.MarkedToRemove);
        var pool = RoadAttackerCarrier.EnemySlots(engine).Pool;
        foreach (var actor in new Entity[] { carrier, car, shell, clamp })
            Assert.False(pool.TryGetOwnedSlot(actor.Index, out _));
    }

    private static void AssertClamp(RoadAttackerClamp clamp, int[] row, Vector shift)
    {
        Assert.Equal(row[4] == 0, clamp.MarkedToRemove);
        if (clamp.MarkedToRemove)
            return;

        var sprite = Assert.IsAssignableFrom<Sprite>(clamp);
        Assert.True(sprite.Visible);
        Assert.False(sprite.Animating);
        Assert.Equal(row[8], sprite.CurrentAnimation.CurrentFrame);
        var position = clamp.Origin + shift;
        int[] actual = [clamp.Phase, clamp.Step, clamp.Extension, clamp.Image,
            position.X.Floor(), position.Y.Floor()];
        Assert.True(actual.SequenceEqual(row[5..]), $"Expected {string.Join(',', row)}, actual {string.Join(',', actual)}");
    }

    [Fact]
    public void RoadAttackerClampFollowsCarrierAfterCarReleaseInBothDeliveries()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var anchor = Target();
        RoadAttackerClamp clamp = null!;
        int samples = 0;
        foreach (var line in File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "clamp.csv")).Skip(1))
        {
            var r = Array.ConvertAll(line.Split(','), int.Parse);
            anchor.Origin = (r[2] + 0.75, r[3] + 0.5);
            if (r[1] == 0)
            {
                var car = engine.Entities.Create<RoadAttacker>(new
                {
                    Origin = anchor.Origin - new Vector(0, 48),
                    Carrier = engine.Entities.GetReferenceTo(anchor)
                }).Target;
                car.Spawn();
                car.CreateResources();
                car.NotifySpawn();
                car.PostSpawn();
                clamp = Assert.Single(engine.Entities.OfType<RoadAttackerClamp>(), c => !c.MarkedToRemove);
                clamp.CreateResources();
                clamp.NotifySpawn();
                clamp.PostSpawn();
            }
            else
            {
                clamp.PreThink();
                clamp.DoFrame();
                clamp.PostThink();
            }
            AssertClamp(clamp, r, default);
            samples++;
        }
        Assert.Equal(340, samples);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void RoadAttackerShellSkipsContactDuringHitStun(int stages)
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(false, true);
        player.Origin = (150, 100);
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        for (int i = 0; i < stages; i++)
        {
            player.Hurt(car, car.Health);
            Tick();
            Tick();
        }
        Assert.Equal(CollisionData.SOLID, car.CollisionData);
        var start = car.Origin;
        player.Hurt(car, 1);
        // Clip 5 input 444 re-enters stun on the restoration tick. Player
        // physics on 445 must not sweep against the previously solid deck.
        Assert.Equal(CollisionData.NONE, car.CollisionData);
        // $81:DCFC checks the phase after the chassis updates.
        foreach (int offset in new[] { -2, 0, -2 })
        {
            Tick();
            Assert.Equal(start + (offset, 0), car.Origin);
            Assert.Equal(CollisionData.NONE, car.CollisionData);
        }
        engine.UpdatePlayerPhysicsBeforeActors = true;
        // Clip 5 input 448. The restored shell already resolves a side
        // against the completed step. The next input sees the blocking bit.
        int side = stages == 1 ? 1 : -1;
        var before = start + (-1 + side * 27, -4);
        player.Origin = before;
        var observer = (IPlayerUpdateObserver)car;
        observer.BeforePlayerUpdate(player);
        observer.AfterPlayerMotion(player);
        Tick();
        Assert.Equal(start + (-1, 0), car.Origin);
        Assert.Equal(CollisionData.SOLID, car.CollisionData);
        Assert.Equal(before + (side * 7, 0), player.Origin);
        var source = (IPlayerSolidContactSource)car;
        Assert.Equal(side > 0 ? Direction.LEFT : Direction.RIGHT, source.GetPlayerSolidContact(player).BlockingSides);
        player.Origin += (side * 10, 0);
        observer.BeforePlayerUpdate(player);
        observer.AfterPlayerMotion(player);
        Tick();
        Assert.Equal(Direction.NONE, source.GetPlayerSolidContact(player).BlockingSides);
    }

    public sealed class RoadRider : Player
    {
        internal override void PlaySound(string name, bool ignoreUpdatesUntilFinished = false) { }

        internal int ProtectionEnded { get; private set; }
        protected override void OnEndInvincibility()
        {
            base.OnEndInvincibility();
            ProtectionEnded++;
        }

        internal void BeginFall(Vector speed)
        {
            OnCreateResources();
            Animating = true;
            Direction = Direction.RIGHT;
            SetState(PlayerState.FALL, Direction.RIGHT, 0);
            Velocity = speed;
        }

        internal void WalkFrame(Keys keys)
        {
            PushKeys(keys);
            OnThink();
            OnPostThink();
        }

        internal void StepPhysics() => DoPhysics();

        internal void StandAfterDeckLowered()
        {
            SetStandState();
            WasLanded = true;
        }

        internal void SetControllerState(PlayerState value) =>
            typeof(Player).GetField("state", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .SetValue(this, value);

        internal void PrepareRider()
        {
            worldCollider = CreateWorldCollider();
            spriteCollider = CreateSpriteCollider();
            CheckCollisionWithWorld = CheckCollisionWithSolidSprites = true;
            Alive = true;
            Health = 32;
        }
    }

    private RoadRider PrepareRoadRider(bool controller, bool capturePhysics)
    {
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(RoadRider).AssemblyQualifiedName!] =
            new PrecacheAction(typeof(RoadRider)) { Called = true };
        if (controller)
        {
            engine.NoCameraConstraints = true;
            var sheet = new MemorySheet();
            foreach (string name in new[] { "Stand", "PreWalking", "Walking", "Jumping", "GoingUp", "Falling", "Landing", "TakingDamage" })
                sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, name == "PreWalking" ? 5 : 4, name != "PreWalking");
            Get<Dictionary<string, int>>("spriteSheetsByName")["X"] = Get<List<SpriteSheet>>("spriteSheets").Count;
            Get<List<SpriteSheet>>("spriteSheets").Add(sheet);
        }
        Get<Dictionary<string, int>>("precachedSoundsByName")["X Hurt"] = 0;
        RoadRider player = engine.Entities.Create<RoadRider>();
        if (capturePhysics)
            player.CapturePhysics(engine.PlayerPhysics);
        player.PrepareRider();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        return player;
    }

    [Theory]
    [InlineData("x1-strict", true)]
    [InlineData("x1", false)]
    [InlineData("x2", false)]
    [InlineData("x3", false)]
    public void LastProtectionTickCoversTheStrictX1ActorPass(string profile, bool protectedAtZero)
    {
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(profile);
        var player = PrepareRoadRider(true, true);
        player.Origin = (100, 80);
        player.BeginFall(default);
        player.MakeInvincible(1);
        player.WalkFrame(Keys.NONE);
        Assert.Equal(0, player.RemainingInvincibilityFrames);
        Assert.Equal(1, player.ProtectionEnded);
        Assert.Equal(protectedAtZero, player.IsDamageImmune);
        player.WalkFrame(Keys.NONE);
        Assert.False(player.IsDamageImmune);
        Assert.Equal(1, player.ProtectionEnded);
    }

    public static IEnumerable<object[]> IntroRecoilSamples()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "recoil.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(21, rows.Length);
        foreach (var group in rows.Chunk(3))
            yield return [group[0][0], group[0][1], group];
    }

    [Theory]
    [MemberData(nameof(IntroRecoilSamples))]
    public void StrictIntroRecoilStoresImpulseBeforeMoving(int clip, int hit, int[][] samples)
    {
        static Vector Speed(int[] sample) =>
            new(FixedSingle.FromSubpixels(sample[5]), FixedSingle.FromSubpixels(-sample[6]));

        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(true, true);
        player.Origin = (100, 80);
        player.BeginFall(Speed(samples[0]));
        player.Direction = samples[1][5] < 0 ? Direction.RIGHT : Direction.LEFT;
        var origin = player.Origin;
        player.Hurt(player, 1);
        for (int tick = 0; tick < 3; tick++)
        {
            if (tick > 0)
                player.WalkFrame(Keys.NONE);
            Assert.True(player.TakingDamage);
            Assert.True(player.Velocity == Speed(samples[tick]),
                $"Clip {clip}, hit {hit}, tick {tick}: {player.Velocity}");
            Assert.Equal(tick < 2 ? origin : origin + Speed(samples[2]), player.Origin);
        }
    }

    [Theory]
    [InlineData("x1")]
    [InlineData("x2")]
    [InlineData("x3")]
    public void OtherProfilesKeepImmediateRecoil(string profile)
    {
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(profile);
        var player = PrepareRoadRider(true, true);
        player.Origin = (100, 80);
        player.BeginFall((1, 2));
        player.Hurt(player, 1);
        Assert.Equal(new Vector(player.Physics.RecoilSpeedX, player.Physics.RecoilSpeedY), player.Velocity);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void RoadAttackerTransfersShellMotionThroughPlayerCollisionUntilCarsBeforeVile(bool continuous, bool controller)
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        for (int x = 512; x < 1024; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        if (continuous)
            engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(controller, continuous);
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        var motion = (RoadAttackerMotion) typeof(RoadAttacker).GetField("motion",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(car)!;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "road.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(1132, rows.Length);
        var rider = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "road-rider.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(row => row[0]);
        Assert.Equal(82, rider.Count);
        static Vector RecordedVelocity(int[] sample) =>
            new(FixedSingle.FromSubpixels(sample[3]), FixedSingle.FromSubpixels(-sample[4]));
        static Vector RecordedPosition(int[] sample) =>
            new(FixedSingle.FromSubpixels(sample[1]), FixedSingle.FromSubpixels(sample[2]));
        // Warm up the same controller as the movie, including terrain contact,
        // suspension and direction changes before the driver is defeated.
        motion.Origin = (5880, 388);
        int[] rolls = [1, 1, 3, 0];
        int shots = 0;
        int first = Array.FindIndex(rows, row => row[0] == 4 && row[1] == 581);
        Assert.True(first > 0);
        for (int i = 1; i < first; i++)
        {
            var row = rows[i];
            if (row[2] == rows[i - 1][2]) continue;
            motion.Advance(row[3], false, p => (byte)(p.Y >= (p.X < 6160 ? 400 : 448) ? 52 : 0), () => rolls[shots++]);
            if (row[1] is 93 or 94 or 98 or 580) motion.Hit(row[7]);
        }
        // Shift both actors by whole scenes so the recorded floor is at y=192.
        var shift = new Vector(6400, 256);
        Vector Chassis(int[] row) => new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])) - shift;
        motion.Origin -= shift;
        car.Origin = motion.Origin;
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        car.UpdatePartition(true);
        RoadAttackerShot? projectile = null;
        RoadAttacker? shooter = null;
        if (controller)
        {
            // Warm up the other car ($0F68), including three hits, the
            // turn, the drop to the lower road and its prior firing delays.
            shooter = (RoadAttacker)Spawn(typeof(RoadAttacker));
            var pursuit = (RoadAttackerMotion) typeof(RoadAttacker).GetField("motion",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(shooter)!;
            pursuit.Origin = (6000, 388);
            int[] delays = [1, 0, 3];
            int launches = 0;
            for (int i = Array.FindIndex(rows, r => r[1] == 169); rows[i][1] < 605; i++)
            {
                var sample = rows[i];
                if (sample[2] == rows[i - 1][2]) continue;
                pursuit.Advance(sample[3], false, p => (byte)(p.Y >= (p.X < 6160 ? 400 : 448) ? 52 : 0),
                    () => delays[launches++]);
                if (sample[1] is 183 or 184 or 188)
                    pursuit.Hit(sample[1] == 183 ? 3 : sample[1] == 184 ? 2 : 1);
            }
            Assert.Equal(3, launches);
            Assert.Equal(14, pursuit.Cooldown);
            pursuit.Origin -= shift;
            shooter.Origin = pursuit.Origin;
            shooter.UpdatePartition(true);
            engine.UseOriginalObjectSlots = true;
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
            Assert.True(pool.TryAllocate(5000, out var oldShot));
            Assert.Equal(0x1428, oldShot.Address);
            pool.Release(5000, new Vector(FixedSingle.FromSubpixels(rider[604][12]), FixedSingle.FromSubpixels(rider[604][13])));
        }
        int updates = 0;
        for (int i = first; i < rows.Length; i++)
        {
            var prev = rows[i - 1];
            var row = rows[i];
            if (row[2] == prev[2]) continue;
            // Replay player motion independently of the support's contribution.
            if (continuous && row[0] == 4 && row[1] is >= 605 and <= 685)
            {
                // Seed once at the end of frame 604. No per-frame position corrections.
                if (row[1] == 605)
                {
                    engine.UpdatePlayerPhysicsBeforeActors = true;
                    player.Origin = RecordedPosition(rider[604]) - shift;
                    player.UpdatePartition(true);
                }
                ((IPlayerUpdateObserver)car).BeforePlayerUpdate(player);
                int frame = row[1];
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)frame);
                var sample = rider[frame];
                if (controller)
                {
                    if (frame == 605)
                    {
                        player.Health = rider[604][9];
                        player.MakeInvincible(rider[604][10]);
                        player.BeginFall(RecordedVelocity(rider[604]));
                    }
                    player.WalkFrame(sample[6] != 0 ? Keys.RIGHT : Keys.NONE);
                }
                else
                {
                    player.RefreshSolidContacts();
                    // Supply AI state transitions and the impulses that change
                    // horizontal speed. Integrate all motion through Player.DoPhysics.
                    player.SetControllerState(frame switch
                    {
                        605 or 685 => PlayerState.FALL,
                        < 638 or >= 675 => PlayerState.WALK,
                        < 668 => PlayerState.TAKING_DAMAGE,
                        < 670 => PlayerState.STAND,
                        _ => PlayerState.PRE_WALK
                    });
                    if (frame is 605 or 638 or 669 or 671 or 676)
                        player.Velocity = RecordedVelocity(rider[frame == 605 ? 604 : frame]);
                    if (frame is not (638 or 668 or 675 or 685))
                        player.StepPhysics();
                }
                Assert.True(player.Velocity == RecordedVelocity(sample),
                    $"Frame {frame} expected velocity {RecordedVelocity(sample)}, got {player.Velocity}");
                ((IPlayerUpdateObserver)car).AfterPlayerMotion(player);
                Tick();
                updates++;
                var actual = player.Origin + shift;
                Assert.True(actual == RecordedPosition(sample),
                    $"Frame {row[1]} expected {RecordedPosition(sample)}, got {actual}, requested {player.RequestedPhysicsOrigin + shift} state {player.State}");
                if (frame <= 637 || frame >= 668)
                    Assert.True(player.Landed == (sample[5] != 0), $"Frame {row[1]} landed={player.Landed}");
                Assert.Equal(sample[5] != 0, RoadAttackerMotion.OnDeck(player.Hitbox.RoundOriginToFloor(),
                    car.Hitbox.RoundOriginToFloor()));
                Assert.Equal(Chassis(row), car.Origin);
                Assert.Equal(row[15], car.BodyOffset);
                if (controller)
                {
                    shooter!.PreThink();
                    shooter.DoFrame();
                    shooter.PostThink();
                    if (frame < 618)
                        Assert.Empty(engine.Entities.OfType<RoadAttackerShot>());
                    else if (frame == 618)
                    {
                        projectile = Assert.Single(engine.Entities.OfType<RoadAttackerShot>());
                        Assert.Equal(Direction.RIGHT, projectile.Facing);
                        Assert.True(projectile.Spawning);
                    }
                    else if (frame == 619)
                    {
                        Assert.NotNull(projectile);
                        projectile.CreateResources();
                        projectile.NotifySpawn();
                        projectile.PostSpawn();
                        projectile.KillOnOffscreen = false;
                        projectile.UpdatePartition(true);
                    }
                    else if (projectile != null)
                    {
                        var incoming = player.Velocity;
                        projectile.PreThink();
                        projectile.DoFrame();
                        projectile.PostThink();
                        Assert.Equal(incoming, player.Velocity);
                    }
                    Assert.Equal(sample[11] != 0, projectile != null);
                    if (projectile != null)
                    {
                        Assert.False(projectile.MarkedToRemove, $"Shot removed at {frame}");
                        var shotPosition = new Vector(FixedSingle.FromSubpixels(sample[12]), FixedSingle.FromSubpixels(sample[13]));
                        Assert.Equal(shotPosition, projectile.Origin + shift);
                    }
                    Assert.Equal(sample[10], player.RemainingInvincibilityFrames);
                    Assert.True(player.Health == sample[9], $"Frame {frame} expected HP {sample[9]}, got {player.Health}");
                    var expectedState = sample[7] switch
                    {
                        0 => PlayerState.STAND,
                        2 => PlayerState.PRE_WALK,
                        4 => PlayerState.WALK,
                        8 => PlayerState.FALL,
                        14 => PlayerState.TAKING_DAMAGE,
                        _ => throw new InvalidDataException($"Unexpected player mode {sample[7]}")
                    };
                    Assert.True(player.State == expectedState, $"Frame {frame} expected {expectedState}, got {player.State}");
                }
                if (row[1] == 685)
                {
                    player.Velocity = default;
                    engine.UpdatePlayerPhysicsBeforeActors = false;
                }
                continue;
            }
            if (controller && row[0] == 4 && row[1] == 583)
            {
                // First active update after driver loss. Jump integration
                // happens between sampling the rider and dispatching the car.
                engine.UpdatePlayerPhysicsBeforeActors = true;
                ((IPlayerUpdateObserver)car).BeforePlayerUpdate(player);
                player.Velocity = (FixedSingle.FromSubpixels(376), FixedSingle.FromSubpixels(-1299));
                player.Origin += player.Velocity;
                ((IPlayerUpdateObserver)car).AfterPlayerMotion(player);
                Tick();
                updates++;
                Assert.Equal(row[15], car.BodyOffset);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(1647178), FixedSingle.FromSubpixels(105266)), player.Origin + shift);
                Assert.Equal(FixedSingle.FromSubpixels(-1299), player.Velocity.Y);
                player.Velocity = Vector.NULL_VECTOR;
                engine.UpdatePlayerPhysicsBeforeActors = false;
                continue;
            }
            // At driver loss X has walked one pixel and is still standing on
            // the road. The new solid shell must resolve the overlap itself.
            // Clip 4: $0BAC/$0BAF fractions after walking, before shell correction.
            var before = (i == first ? new Vector(row[3] + 210 / 256.0, prev[16] + 69 / 256.0)
                                     : new Vector(prev[3], prev[16])) - shift;
            player.Origin = before;
            player.UpdatePartition(true);
            Tick();
            updates++;
            Assert.Equal(row[5], motion.Phase);
            Assert.Equal(row[6], motion.Step);
            Assert.Equal(row[7], motion.HP);
            Assert.Equal(Chassis(row), car.Origin);
            Assert.Equal(row[15], car.BodyOffset);
            var expected = i == first ? new Vector(0, row[16] - prev[16]) :
                prev[4] == 1 ? new Vector(row[17], row[18]) : Vector.NULL_VECTOR;
            Assert.True(player.Origin - before == expected,
                $"Clip {row[0]} frame {row[1]} expected transfer {expected}, got {player.Origin - before}");
        }
        Assert.Equal(626, updates);
        Assert.Equal(14, motion.Destruction);
    }

    private static void TickShell(RoadAttacker car)
    {
        car.PreThink();
        car.DoFrame();
        car.PostThink();
    }

    private RoadAttacker RollingShell(double x, Vector shift)
    {
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        var motion = (RoadAttackerMotion)typeof(RoadAttacker).GetField("motion",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(car)!;
        motion.Phase = 4;
        motion.Step = 0;
        motion.Origin = new Vector(x, 435.9375) - shift;
        // Both cars have already landed. The default airborne spawn
        // would inject a separate suspension impulse on the next tick.
        typeof(RoadAttackerMotion).GetField("airborne",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(motion, (byte)0);
        motion.Horizontal = 384;
        motion.Right = true;
        TickShell(car);
        car.UpdatePartition(true);
        return car;
    }

    [Fact]
    public void RoadAttackerShellRetainsContactDuringDestructionUntilRemoval()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(true, true);
        player.Origin = (240, 80);
        var shift = new Vector(7168, 256);
        var car = RollingShell(7263.25, shift);
        var motion = (RoadAttackerMotion)typeof(RoadAttacker).GetField("motion",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.GetValue(car)!;
        motion.Phase = 6;
        motion.Step = 0;
        TickShell(car);
        // TAScar 1120. The lowered deck just lost contact, but still has
        // the previous passenger offset. The next tick enters phase 8.
        motion.BodyOffset = 1;
        motion.Hit(0);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.Origin = new Vector(7293.6015625, 418.93359375) - shift;
        player.BeginFall(default);
        player.StandAfterDeckLowered();
        player.UpdatePartition(true);

        foreach (var (input, x, y, vx, vy, state) in new[]
        {
            (Keys.NONE, 7293.6015625, 419.93359375, 0.0, 0.0, PlayerState.FALL),
            (Keys.NONE, 7293.6015625, 421.93359375, 0.0, 0.0, PlayerState.LAND),
            (Keys.RIGHT, 7295.0703125, 422.93359375, 1.46875, 0.0, PlayerState.WALK),
            (Keys.RIGHT, 7297.5390625, 422.93359375, 1.46875, 0.0, PlayerState.WALK),
            (Keys.RIGHT, 7297.5390625, 422.93359375, 1.46875, 0.0, PlayerState.FALL),
            (Keys.RIGHT, 7299.0078125, 423.18359375, 1.46875, 0.25, PlayerState.FALL)
        })
        {
            ((IPlayerUpdateObserver)car).BeforePlayerUpdate(player);
            player.WalkFrame(input);
            ((IPlayerUpdateObserver)car).AfterPlayerMotion(player);
            TickShell(car);
            Assert.Equal(8, motion.Phase);
            Assert.Equal(new Vector(x, y), player.Origin + shift);
            Assert.Equal(new Vector(vx, vy), player.Velocity);
            Assert.Equal(state, player.State);
        }
        for (int tick = 6; tick <= 15; tick++)
        {
            Assert.Equal(CollisionData.SOLID, car.CollisionData);
            TickShell(car);
            Assert.Equal(tick, motion.Destruction);
        }
        Assert.True(car.MarkedToRemove);
    }

    [Fact]
    public void RoadAttackerShortJumpReleaseConsumesDeckContactBeforeWalking()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(true, true);
        player.Origin = (100, 80);
        var shift = new Vector(6656, 256);
        var car = RollingShell(6859.75, shift);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.Origin = new Vector(6893.1953125, 431.23046875) - shift;
        player.BeginFall(default);
        player.SetControllerState(PlayerState.STAND);
        player.MakeInvincible(60);
        player.UpdatePartition(true);

        // TAScar 851..855. Jump from the road against the moving shell.
        void Step(Keys input)
        {
            ((IPlayerUpdateObserver)car).BeforePlayerUpdate(player);
            player.WalkFrame(input);
            ((IPlayerUpdateObserver)car).AfterPlayerMotion(player);
            TickShell(car);
        }
        for (int i = 0; i < 5; i++)
            Step(Keys.JUMP);
        Assert.Equal(new Vector(6900.1953125, 415.43359375), player.Origin + shift);
        Assert.Equal(new Vector(0, -4.32421875), player.Velocity);

        // 856..863. Dispatch fall on release. The previous deck contact
        // allows walking, then idle keeps VX until its initialization.
        foreach (var (input, x, y, vx, vy, state) in new[]
        {
            (Keys.NONE, 6900.1953125, 415.68359375, 0.0, 0.25, PlayerState.FALL),
            (Keys.NONE, 6900.1953125, 416.18359375, 0.0, 0.5, PlayerState.FALL),
            (Keys.RIGHT, 6901.6640625, 416.93359375, 1.46875, 0.75, PlayerState.FALL),
            (Keys.RIGHT, 6903.1328125, 418.93359375, 1.46875, 1.0, PlayerState.FALL),
            (Keys.RIGHT, 6905.6015625, 420.93359375, 1.46875, 0.0, PlayerState.WALK),
            (Keys.NONE, 6907.6015625, 420.93359375, 1.46875, 0.0, PlayerState.STAND),
            (Keys.NONE, 6908.6015625, 420.93359375, 0.0, 0.0, PlayerState.STAND),
            (Keys.NONE, 6910.6015625, 419.93359375, 0.0, 0.0, PlayerState.STAND)
        })
        {
            Step(input);
            Assert.Equal(new Vector(x, y), player.Origin + shift);
            Assert.Equal(new Vector(vx, vy), player.Velocity);
            Assert.Equal(state, player.State);
        }
    }

    [Fact]
    public void RoadAttackerFrontWheelHitsBeforeShellPushout()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(true, true);
        player.Origin = (100, 80);
        var shift = new Vector(6656, 256);
        var car = RollingShell(6801.25, shift);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.Health = 4;
        player.Origin = new Vector(6835.09375, 423.98046875) - shift;
        player.BeginFall((1.46875, 1.5));
        player.UpdatePartition(true);
        // TAScar 812..814. The upper edge misses on 812. On 813 the
        // wheel deals two damage before the shell pushes X to the right.
        foreach (var (input, x, y, hp) in new[]
        {
            (Keys.RIGHT, 6836.5625, 425.73046875, 4),
            (Keys.NONE, 6838.5625, 427.73046875, 2),
            (Keys.NONE, 6839.5625, 427.73046875, 2)
        })
        {
            ((IPlayerUpdateObserver)car).BeforePlayerUpdate(player);
            player.WalkFrame(input);
            ((IPlayerUpdateObserver)car).AfterPlayerMotion(player);
            TickShell(car);
            Assert.Equal(new Vector(x, y), player.Origin + shift);
            Assert.Equal((FixedSingle)hp, player.Health);
            Assert.Equal(hp == 2, player.TakingDamage);
        }
    }

    [Fact]
    public void RoadAttackerResolvesAdjacentShellsAfterFallingMotion()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        var player = PrepareRoadRider(true, true);
        player.Origin = (100, 80);
        var shift = new Vector(6400, 256);
        // TAScar 741. Rear shell $0F28 resolves the side before $0FA8
        // corrects the feet. The player only consumes landing on 743.
        var rear = RollingShell(6677.75, shift);
        var front = RollingShell(6697.75, shift);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        player.Origin = new Vector(6709.65625, 415.73046875) - shift;
        player.BeginFall((1.46875, 3.75));
        player.UpdatePartition(true);
        foreach (var (x, y, speed, state) in new[]
        {
            (6713.125, 417.73046875, 4, PlayerState.FALL),
            (6715.59375, 419.73046875, 0, PlayerState.WALK),
            (6719.0625, 420.73046875, 0, PlayerState.WALK)
        })
        {
            ((IPlayerUpdateObserver)rear).BeforePlayerUpdate(player);
            ((IPlayerUpdateObserver)front).BeforePlayerUpdate(player);
            player.WalkFrame(Keys.RIGHT);
            ((IPlayerUpdateObserver)rear).AfterPlayerMotion(player);
            ((IPlayerUpdateObserver)front).AfterPlayerMotion(player);
            TickShell(rear);
            TickShell(front);
            Assert.True(new Vector(x, y) == player.Origin + shift,
                $"Expected ({x}, {y}), got {player.Origin + shift}, requested {player.RequestedPhysicsOrigin + shift} " +
                $"rear {rear.Origin + shift} + {rear.BodyOffset} front {front.Origin + shift} + {front.BodyOffset}");
            Assert.Equal(new Vector(1.46875, speed), player.Velocity);
            Assert.Equal(state, player.State);
        }
    }

    [Fact]
    public void RoadAttackerDeckTracksTheShellAcrossDriverLossAndStopping()
    {
        Prepare(typeof(RoadAttacker));
        PrepareEnemyExplosion();
        Floor();
        var player = Target();
        var car = (RoadAttacker)Spawn(typeof(RoadAttacker));
        void Tick()
        {
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        void Deck(int width, int top)
        {
            Assert.Equal(width, car.Hitbox.Width.Floor());
            Assert.Equal(top, (car.Hitbox.Top - car.Origin.Y - car.BodyOffset).Floor());
        }
        player.Hurt(car, car.Health);
        Tick();
        Deck(58, -8);
        Tick();
        Deck(56, -5);
        player.Hurt(car, car.Health);
        Tick();
        Deck(56, -5);
        Tick();
        Deck(56, -3);
    }

    [Fact]
    public void ImportedTeleportAdvancesX1PhaseOnBothDispatchesWithoutSteppingActors()
    {
        Target();
        long frame = engine.FrameCounter;
        var player = engine.Player;
        player.AlignX1LogicClock(61);
        Assert.Equal(1, player.X1LogicPhase);
        player.AdvanceImportedTeleportClock();
        Assert.Equal(2, player.X1LogicPhase);
        player.AdvanceImportedTeleportClock();
        Assert.Equal(3, player.X1LogicPhase);
        Assert.Equal(frame, engine.FrameCounter);
    }

    [Theory]
    [InlineData(100, false)]
    [InlineData(199.75, false)]
    [InlineData(200, true)]
    [InlineData(201, true)]
    public void PassingCarsCheckThePlayerOnlyOnFirstDispatch(double playerX, bool rejected)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        PreparePassenger();
        var traffic = new MemorySheet();
        Get<Dictionary<string, int>>("spriteSheetsByName")[HighwayCar.SheetName] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(traffic);
        foreach (var model in HighwayCar.Models)
        {
            HighwayCar.AddSequence(traffic, model);
            Get<Dictionary<string, int>>("precachedPalettesByName")["HighwayCar" + model.Name] = 0;
        }
        var type = typeof(HighwayCar);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var player = Target();
        player.Origin = (playerX, 120);
        engine.Camera.SetOrigin((128, 112), false);
        var car = engine.Entities.Create<HighwayCar>(new
        {
            Origin = new Vector(200, 120), Model = HighwayCarModel.Damaged, SpeedSubpixels = 896
        }).Target;
        car.Place();
        car.Spawn();
        engine.spawnedEntities.Remove(car);
        FinishSpawn(car);
        Assert.Equal(0, car.NativeSlot);
        int[] images = [0, 1, 1, 2, 2, 1, 1, 0];
        for (int tick = 1; tick <= images.Length; tick++)
        {
            player.AlignX1LogicClock((byte)(242 + tick));
            car.PreThink();
            car.DoFrame();
            Assert.Equal(rejected, car.MarkedToRemove);
            if (rejected)
            {
                Assert.True(car.KilledOnOffscreen);
                Assert.Empty(engine.Entities.OfType<X1BossSmoke>());
                return;
            }
            car.PostThink();
            Assert.Equal(images[tick - 1], car.Image);
            Assert.Equal("Damaged", car.CurrentAnimation.FrameSequenceName);
            Assert.Equal(images[tick - 1], car.CurrentAnimation.CurrentFrame);
            Assert.Equal("HighwayCarDamaged", car.PaletteName);
            Assert.Equal(tick % 2 == 1 ? 1 : 2, car.Remaining);
            Assert.Equal(new Vector(200 - tick * 3.5, 120), car.Origin);
            Assert.Equal(tick < 6 ? 0 : 1, engine.Entities.OfType<X1BossSmoke>().Count());
        }
    }

    [Fact]
    public void HighwayExhaustSamplesBothOffsetsBeforeMovingAndAlwaysDriftsRight()
    {
        PrepareEventSpawning();
        PreparePassenger();
        Target();
        engine.RNG.UpdateSeed(33949);
        engine.Entities.Create<RideArmorDust>(new { NativeSlot = 0 }).Target.Spawn();
        X1BossSmoke.EmitExhaust((493.5, 363), 0);
        var puff = Assert.Single(engine.Entities.OfType<X1BossSmoke>());
        Assert.Equal(42961, engine.RNG.Value);
        Assert.Equal(201, puff.ControllerPriority);
        Assert.True(puff.UpdateAfterCamera);
        Assert.Equal(new Vector(520, 345), puff.Origin);
        engine.spawnedEntities.Remove(puff);
        FinishSpawn(puff);
        Assert.Equal(new Vector(520.75, 343), puff.Origin);
        Assert.Equal(new Vector(186 / 256.0, -2), puff.Velocity);
    }

    [X1RomFact]
    public void HighwayEventsExportFourIndependentLaneAndModelSettings()
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, 0);
        using var memory = new MemoryStream();
        writer.Save(memory);
        memory.Position = 0;
        using var zip = new System.IO.Compression.ZipArchive(memory);
        using var entities = System.Text.Json.JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var cars = entities.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "prop_highway_car")
            .Select(e => e.GetProperty("Properties")).ToArray();
        Assert.Equal(4, cars.Length);
        Assert.All(cars, car => Assert.False(car.TryGetProperty("subid", out _)));
        Assert.Equal(new[] { ("319", "360", "Compact", 512, true), ("383", "368", "Standard", 512, false),
            ("479", "360", "Compact", 512, true), ("511", "363", "Damaged", 896, false) },
            cars.Select(car => (car.GetProperty("origin").GetProperty("x").GetString(),
                car.GetProperty("origin").GetProperty("y").GetString(), car.GetProperty("Model").GetString(),
                car.GetProperty("SpeedSubpixels").GetInt32(), car.GetProperty("DrawBehindPlayer").GetBoolean())));
    }

    [X1RomFact]
    public void RoadAttackerIntroEventExportsOneCarrierAtTheNativePlacement()
    {
        var writer = new XSharp.Exporter.LevelWriter();
        writer.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!, 0);
        using var memory = new MemoryStream();
        writer.Save(memory);
        memory.Position = 0;
        using var zip = new System.IO.Compression.ZipArchive(memory);
        using var entities = System.Text.Json.JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var carrier = Assert.Single(entities.RootElement.EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "logic_road_attacker_carrier");
        Assert.Equal("intro_road_carrier", carrier.GetProperty("Properties").GetProperty("targetname").GetString());
        var origin = carrier.GetProperty("Properties").GetProperty("origin");
        Assert.Equal("6848", origin.GetProperty("x").GetString());
        Assert.Equal("384", origin.GetProperty("y").GetString());
    }

    [Fact]
    public void RoadAttackerCarrierRepreparesBothDialoguesOnLevelReload()
    {
        PrepareEventSpawning();
        PreparePassenger();
        PrepareSupport();
        Moq.Mock.Get(engine).Protected().Setup<XSharp.Graphics.IFont>("CreateFont", ItExpr.IsAny<XSharp.Graphics.FontDescription>())
            .Returns(() => Moq.Mock.Of<XSharp.Graphics.IFont>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        actions.Remove(typeof(RoadAttackerCarrier).AssemblyQualifiedName!);
        Target();
        for (int load = 0; load < 2; load++)
        {
            if (load != 0)
            {
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, false);
                engine.ResetLevelAssetPrecache();
                Assert.True(actions[typeof(Dialogue).AssemblyQualifiedName!].Called);
            }
            Assert.Equal(0, engine.PrecachedDialogueCount);
            // The headless fixture supplies graphics and sound dependencies.
            // Only the carrier declaration owns the two inline sources.
            Get<HashSet<Type>>("preparedEntityAssets").UnionWith([
                typeof(RoadAttacker), typeof(RoadAttackerPassenger), typeof(Zero),
                typeof(IntroArmorFragment), typeof(IntroArmorFlash), typeof(IntroArmorTrail), typeof(IntroReleasePulse), typeof(IntroBoardingClamp),
                typeof(IntroRescueShot), typeof(X1BossSmoke), typeof(Dialogue), typeof(XSharp.Engine.Entities.HUD.X1CapsuleDialogueHUD), typeof(IntroDialoguePortrait),
                typeof(SnesObjectPoolController)
            ]);
            engine.CallPrecacheAction<RoadAttackerCarrier>();
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.LevelAssetsPrecached))!.SetValue(engine, true);
            foreach (var text in new[] { RoadAttackerCarrier.Warning, RoadAttackerCarrier.Farewell })
            {
                var panel = engine.Entities.Create<Dialogue>().Target;
                panel.Text = text;
                panel.StartSilent = false;
                panel.Spawn();
                engine.spawnedEntities.Remove(panel);
                FinishSpawn(panel);
                Assert.True(panel.Active);
                Assert.Equal(text == RoadAttackerCarrier.Warning ? 1 : 8, panel.PageCount);
                panel.Close();
            }
            Assert.Equal(2, engine.PrecachedDialogueCount);
        }
    }

    private void PreparePassenger()
    {
        if (!Get<Dictionary<string, int>>("spriteSheetsByName").ContainsKey(RoadAttackerClamp.Data.Key))
            Prepare(typeof(RoadAttackerClamp));
        var passengerSheet = new MemorySheet();
        RoadAttackerPassenger.AddFrames(passengerSheet);
        Get<Dictionary<string, int>>("spriteSheetsByName")[RoadAttackerPassenger.Sheet] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(passengerSheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[RoadAttackerPassenger.Sheet] = 0;
        var passengerType = typeof(RoadAttackerPassenger);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[passengerType.AssemblyQualifiedName!] =
            new(passengerType) { Called = true };
        var smokeSheet = new MemorySheet();
        smokeSheet.AddFrameSquence("Smoke").AddFrame(0, 0, 14, 14, 5);
        Get<Dictionary<string, int>>("spriteSheetsByName")["Smoke"] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(smokeSheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")["SmokePalette"] = 0;
        var expansion = new MemorySheet();
        var cells = expansion.AddFrameSquence("Expand");
        foreach (var cell in XSharp.Gameplay.X1.X1TombotDustArtData.Frames)
            cells.AddFrame(cell.OriginX, cell.OriginY, cell.Left, cell.Top, cell.Width, cell.Height);
        Get<Dictionary<string, int>>("spriteSheetsByName")["TombotDust"] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(expansion);
        var armor = XSharp.Objects.X1.RideArmor.Data;
        var trail = new MemorySheet();
        var images = trail.AddFrameSquence("Original");
        foreach (var image in armor.Art.Frames)
            images.AddFrame(image.OriginX, image.OriginY, image.Left, image.Top, image.Width, image.Height);
        Get<Dictionary<string, int>>("spriteSheetsByName")[armor.Key] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(trail);
        Get<Dictionary<string, int>>("precachedPalettesByName")[armor.Key] = 0;
        var trailType = typeof(IntroArmorTrail);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[trailType.AssemblyQualifiedName!] =
            new(trailType) { Called = true };
        var smoke = typeof(X1BossSmoke);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[smoke.AssemblyQualifiedName!] = new(smoke) { Called = true };
        var dust = typeof(RideArmorDust);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[dust.AssemblyQualifiedName!] = new(dust) { Called = true };
        var shot = typeof(IntroStunShot);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shot.AssemblyQualifiedName!] = new(shot) { Called = true };
    }

    private void PrepareSupport()
    {
        var supportSheet = new MemorySheet();
        ZeroX1Art.AddFrames(supportSheet);
        Get<Dictionary<string, int>>("spriteSheetsByName")[ZeroX1Art.Sheet] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(supportSheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[ZeroX1Art.Sheet] = 0;
        var portraits = new MemorySheet();
        IntroPortraitArt.AddFrames(portraits);
        Get<Dictionary<string, int>>("spriteSheetsByName")[IntroPortraitArt.Key] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(portraits);
        foreach (int image in new[] { 0, 4, 5 })
            Get<Dictionary<string, int>>("precachedPalettesByName")[IntroPortraitArt.PaletteFor(image)] = 0;
        Prepare(typeof(ArmorSoldier));
        foreach (var supportType in new[] { typeof(Zero), typeof(IntroRescueShot), typeof(Dialogue), typeof(IntroDialoguePortrait),
            typeof(IntroArmorFragment), typeof(IntroArmorFlash), typeof(IntroReleasePulse), typeof(IntroBoardingClamp) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[supportType.AssemblyQualifiedName!] = new(supportType) { Called = true };
    }

    [Fact]
    public void RoadAttackerZeroIsAnIndependentNpcWithSceneInputs()
    {
        PrepareEventSpawning();
        PrepareSupport();
        var player = Target();
        engine.Content.RegisterModule(new X1EnemiesModule());
        var fixture = LevelPackageTests.Fixture();
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse("""
            {"ClassName":"npc_zero_x1","Properties":{"origin":{"x":"200","y":"120"},"targetname":"helper"}}
            """));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var zero = Assert.IsType<Zero>(Assert.Single(engine.Entities.GetEntitiesByTargetName("helper")));
        Assert.IsAssignableFrom<XSharp.Engine.Entities.NPCs.NPC>(zero);
        if (!zero.Spawning)
            zero.Spawn();
        engine.spawnedEntities.Remove(zero);
        FinishSpawn(zero);
        Assert.Same(player, engine.Player);
        Assert.False(zero.CheckTouchingEntities);
        Assert.False(zero.KillOnOffscreen);
        Assert.Empty(engine.Entities.OfType<RoadAttackerCarrier>());
        engine.EntityOutputs.FireInput("helper", "FacePlayer");
        Assert.Equal(Direction.LEFT, zero.Direction);
        engine.EntityOutputs.FireInput("helper", "FaceRight");
        Assert.Equal(Direction.RIGHT, zero.Direction);
        foreach (var pose in Enum.GetValues<ZeroPose>())
        {
            engine.EntityOutputs.FireInput("helper", pose.ToString());
            Assert.Equal((int)pose, zero.CurrentAnimation.CurrentFrame);
        }
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RoadAttackerPassengerLiveShotsCaptureAndReleasePlayer(bool playWarningInput)
    {
        var music = new List<byte>();
        engine.NativeMusicRequested += (game, command) =>
        {
            Assert.Equal(XSharp.Engine.Content.OriginalGame.X1, game);
            music.Add(command);
        };
        PrepareEventSpawning();
        PreparePassenger();
        PrepareSupport();
        Moq.Mock.Get(engine).Protected().Setup<XSharp.Graphics.IFont>("CreateFont", ItExpr.IsAny<XSharp.Graphics.FontDescription>())
            .Returns(() => Moq.Mock.Of<XSharp.Graphics.IFont>());
        engine.PrecacheDialogue(text: RoadAttackerCarrier.Warning);
        engine.PrecacheDialogue(text: RoadAttackerCarrier.Farewell);
        var player = Target();
        player.Health = 2;
        player.Origin = (7318, 431);
        engine.NoCameraConstraints = true;
        engine.Camera.SetOrigin((7414, 384), false);
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var carrier = engine.Entities.Create<RoadAttackerCarrier>().Target;
        carrier.Spawn();
        engine.spawnedEntities.Remove(carrier);
        FinishSpawn(carrier);
        Set("cameraConstraints", new List<Vector>());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new XSharp.Engine.World.World(4, 32));
        Moq.Mock.Get(engine).Protected().Setup<XSharp.Engine.World.Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Moq.Mock<XSharp.Engine.World.Scene>(id).Object);
        for (int x = 7168; x < 7680; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 448), CollisionData.SOLID);
        var actor = engine.Entities.Create<RoadAttackerPassenger>().Target;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "encounter-opening.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        var entry = new RoadAttackerArrival((7490 + 244 / 256.0, 414 + 38 / 256.0)) { Upward = -1408 };
        actor.Origin = entry.Position;
        actor.Spawn();
        Assert.True(actor.Health == 127);
        engine.spawnedEntities.Remove(actor);
        FinishSpawn(actor);
        Assert.True(actor.Health == 127);
        actor.BeginCombat(entry);
        player.GodMode = true;
        Assert.False(actor.TryStun(player));
        player.GodMode = false;
        player.NoClip = true;
        Assert.False(actor.TryStun(player));
        player.NoClip = false;
        player.Direction = Direction.RIGHT;
        engine.PlayerBuster = BusterProfile.X1;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareBusterSheet();
        var impact = typeof(X1LemonImpact);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[impact.AssemblyQualifiedName!] = new(impact) { Called = true };
        PrepareEnemyExplosion();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        var lemons = new List<BusterLemon>();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        Assert.True(pool.TryAllocate(5000, out _));
        Assert.True(pool.TryAllocate(5001, out _));
        pool.Release(5000, (40 / 256.0, 152 / 256.0));
        pool.Release(5001, (40 / 256.0, 88 / 256.0));
        engine.RNG.UpdateSeed((ushort)rows[0][28]);
        static byte Floor(X1TerrainSample point) => point.Y >= 448 ? (byte)CollisionData.SOLID : (byte)0;
        var shots = new List<IntroStunShot>();
        var camera = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "encounter-camera.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToDictionary(r => r[0], r => r[4]);
        for (int frame = 639; frame <= 988; frame++)
        {
            if (camera.TryGetValue(frame - 1, out int left))
                engine.Camera.SetOrigin((left + 128, 384), false);
            engine.RNG.NextValue();
            foreach (var shot in engine.Entities.OfType<IntroStunShot>().Where(s => s.Spawning).ToArray())
            {
                engine.spawnedEntities.Remove(shot);
                FinishSpawn(shot);
                shots.Add(shot);
            }
            if (frame <= 781)
                player.Origin = (rows[frame - 637][13] / 256.0, rows[frame - 637][14] / 256.0);
            // Run both player shots from their observed launch coordinates.
            // $83:CFAC checks weapons after dispatching the passenger action.
            foreach (var lemon in lemons.Where(s => !s.MarkedToRemove))
            {
                lemon.PreThink();
                lemon.DoFrame();
                if (!lemon.MarkedToRemove)
                    lemon.PostThink();
            }
            if (frame is 645 or 655)
            {
                var lemon = Assert.IsType<BusterLemon>(engine.ShootLemon(player,
                    (frame == 645 ? 7332 : 7332.25, 428), false).Target);
                engine.spawnedEntities.Remove(lemon);
                FinishSpawn(lemon);
                lemons.Add(lemon);
            }
            actor.AdvanceCombat(carrier, player, Floor);
            Assert.True(actor.Health == rows[frame - 637][11], $"Armor HP {actor.Health} at {frame}");
            if (frame >= 645)
                Assert.Equal(frame >= 681, lemons[0].MarkedToRemove);
            if (frame >= 655)
                Assert.Equal(frame >= 692, lemons[1].MarkedToRemove);
            foreach (var shot in shots.Where(s => !s.MarkedToRemove))
            {
                shot.PreThink();
                shot.DoFrame();
                shot.PostThink();
            }
            // $16 is reserved, then initialized, then submitted on its first movement.
            if (frame is 692 or 792)
                Assert.False(engine.Entities.OfType<IntroStunShot>().Single(s => s.Spawning).Visible);
            if (frame is 693 or 694 or 793 or 794)
                Assert.Equal(frame is 694 or 794, shots[^1].Visible);
            if (frame is >= 693 and < 781)
                Assert.Equal((frame - 693) / 2 % 2, shots[0].CurrentAnimation.CurrentFrame);
            if (frame >= 781)
            {
                Assert.Equal("Shock", shots[0].CurrentAnimation.Name);
                Assert.Equal((frame - 780) / 2 % 3, shots[0].CurrentAnimation.CurrentFrame);
            }
            // The first panel takes Start on its creation tick. The grip
            // alone did not inhibit the pause menu in the preceding ticks.
            if (frame >= 781)
                Assert.Equal(frame < 988, player.CanEnterNativePauseMenu);
            if (frame == 988)
                break;
            Assert.False(actor.MarkedToRemove);
            var row = rows[frame - 637];
            Assert.True(row[28] == engine.RNG.Value, $"RNG at {frame}");
            Assert.Equal((row[2], row[3], row[8], row[9]),
                (actor.Combat.Phase, actor.Combat.Step, actor.Combat.Image, actor.Combat.ImageTime));
            Assert.Equal(new Vector(row[4] / 256.0, row[5] / 256.0), actor.Origin);
            Assert.True((frame >= 781) == player.IsCaptured, $"Capture at {frame}");
            if (frame >= 781)
            {
                Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
                var control = actor.CapturedControl;
                Assert.Equal(frame < 976 ? IntroPlayerControl.Phase.Stun : IntroPlayerControl.Phase.Grip, control.Mode);
                Assert.Equal(frame switch { 781 or >= 976 => 0, < 812 => 2, _ => 4 }, control.Step);
                Assert.Equal(frame switch
                {
                    781 => -1, < 786 => 51, < 788 => 52, 788 or 789 or 792 or 793 or 796 or 797 => 53,
                    < 811 => 52, 811 => 51, < 977 => 0, _ => 4
                }, control.Image);
                int up = frame < 782 ? 0 : frame <= 798 ? 512 - 64 * (frame - 782) : -64;
                Assert.Equal(new Vector(frame < 782 ? 0 : -138 / 256.0, -up / 256.0), player.ControllerVelocity);
            }
            Assert.Equal(new Vector(row[13] / 256.0, row[14] / 256.0), player.Origin);
            for (int i = 0; i < shots.Count; i++)
            {
                Assert.True((row[18 + 5 * i] < 0) == shots[i].MarkedToRemove, $"Lifetime of shot {i} at {frame}");
                if (!shots[i].MarkedToRemove)
                    Assert.Equal(new Vector(row[19 + 5 * i] / 256.0, row[20 + 5 * i] / 256.0), shots[i].Origin);
            }
        }
        Assert.Equal(2, shots.Count);
        Assert.True(player.IsCaptured);
        Assert.True(carrier.Rescuing);
        Assert.False(actor.MarkedToRemove);
        void SpawnPending()
        {
            foreach (var entity in engine.Entities.Where(e => e.Spawning).ToArray())
            {
                engine.spawnedEntities.Remove(entity);
                FinishSpawn(entity);
            }
        }
        SpawnPending();
        // Resume the live carrier at the handoff. No map outputs or test
        // code supply the recall, framing, boarding or departure signals.
        void SetCarrier(string name, object value) => typeof(RoadAttackerCarrier)
            .GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(carrier, value);
        var flight = new RoadCarrierMotion(7371, 230) { Phase = 10, Step = 14 };
        SetCarrier("motion", flight);
        SetCarrier("activated", true);
        SetCarrier("lockedLeft", 7203);
        SetCarrier("publishedLeft", 7203);
        SetCarrier("publishedRight", 7459);
        engine.CameraConstraintsBox = new Box(7203, 256, 256, 224);
        carrier.TrackEncounter(actor);
        int completions = 0;
        carrier.EncounterEnded += _ => completions++;
        void Tick()
        {
            carrier.PreThink();
            carrier.DoFrame();
            carrier.PostThink();
            carrier.OnCameraUpdated();
            // This fixture drives the individual actors without the engine's
            // effect sweep. The passenger reads the prior clamp countdown.
            foreach (var clamp in engine.Entities.OfType<IntroBoardingClamp>().Where(c => c.Alive && !c.MarkedToRemove))
            {
                clamp.PreThink();
                clamp.DoFrame();
                clamp.PostThink();
            }
        }
        int speechSounds = 0;
        engine.NativeSoundRequested += sound =>
        {
            if (sound.Action == "Intro text")
            {
                Assert.Equal(0x0B, sound.Command);
                speechSounds++;
            }
        };
        var warning = Assert.Single(engine.Entities.OfType<Dialogue>());
        Assert.True(warning.Active);
        Assert.False(warning.Visible);
        var capturedControl = typeof(Player).GetMethod("UpdateCapturedControl",
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
        int lastFrame = playWarningInput ? 1302 : 988 + 500;
        for (int frame = 989; frame <= lastFrame; frame++)
        {
            bool start = playWarningInput && frame is (>= 1169 and <= 1184) or (>= 1194 and <= 1250);
            player.PushKeys(start ? Keys.START : Keys.NONE);
            Assert.True((bool)capturedControl.Invoke(player, null)!);
            Assert.False(engine.Paused);
            Tick();
            warning.DoFrame();
            Assert.True(carrier.GetRescueControl(player) is { Mode: IntroPlayerControl.Phase.Grip, Step: 1, Image: 4 });
            Assert.True(warning.Active == (!playWarningInput || frame < 1302), $"Panel at {frame}");
            Assert.Equal(frame >= 991 && (!playWarningInput || frame <= 1252), warning.Visible);
            if (!playWarningInput && frame is 1348 or 1349)
            {
                // $84:CB02 prints 67 glyphs at four ticks each without Start.
                Assert.Equal(67, speechSounds);
                Assert.Equal(frame == 1349, carrier.TextState?.Phase == XSharp.Engine.Players.X1CapsuleDialogueTextControl.Phase.PageWait);
            }
            Assert.Equal(frame >= 1081 && (!playWarningInput || frame <= 1212) ? 36 : 0, warning.TextInsetRight);
            Assert.Equal(0, warning.TextInsetLeft);
            if (frame == 1130)
                Assert.Equal(0x886, carrier.TextState!.Value.CursorBase);
            if (frame == 1079)
                Assert.Equal(new Box(engine.Camera.Width / 2 - 88, (engine.Camera.Height - 224) / 2 + 32, 176, 80), warning.PanelBounds);
        }
        Assert.Equal((26, 8), (actor.Combat.Phase, actor.Combat.Step));
        Assert.True(player.IsCaptured);
        if (!playWarningInput)
            warning.Close();
        engine.Camera.SetOrigin((7331, 384), false);
        var samples = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "rescue.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        int clock = -1, emissions = 0;
        var releasedX = new int[31];
        var frameCounter = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        // Vile: align once before the rescue. A four-tick alignment alone
        // cannot distinguish $0B9C = 96 from 100.
        frameCounter.SetValue(engine, 5L);
        player.AlignX1LogicClock(105);
        engine.RNG.UpdateSeed(60292);
        foreach (var r in samples)
        {
            if (clock == r[1])
                continue;
            clock = r[1];
            frameCounter.SetValue(engine, engine.FrameCounter + 1);
            engine.RNG.NextValue();
            SpawnPending();
            var before = actor.Origin.RoundToFloor();
            actor.PreThink();
            Tick();
            var helper = Assert.Single(engine.Entities.OfType<Zero>());
            // $88:A5B7 writes VX at the start of the dash. $88:A5FB changes
            // the pose at the target without clearing the stored speed.
            Assert.Equal(r[0] == 1303, helper.Spawning);
            Assert.Equal(r[0] >= 1630, helper.Visible);
            Assert.Equal(r[0] < 1627 ? Vector.NULL_VECTOR : new Vector(4, 0), helper.Velocity);
            Assert.Equal((byte?)(r[0] == 1547 ? 0 : 4), actor.OriginalObjectPalette);
            if (r[0] == 1547)
            {
                var impactEffects = engine.Entities.Where(e => e.Spawning).OfType<IX1SmallPoolEffect>()
                    .OrderBy(e => e.NativeSlot).ToArray();
                Assert.Equal(3, impactEffects.Length);
                Assert.IsType<IntroArmorFragment>(impactEffects[0]);
                Assert.IsType<X1SmallExplosionEffect>(impactEffects[1]);
                Assert.IsType<IntroArmorFlash>(impactEffects[2]);
            }
            var emitted = engine.Entities.OfType<X1BossSmoke>().Where(e => e.Spawning).ToArray();
            if (r[0] >= 1548 && (clock & 7) == 0)
            {
                var puff = Assert.Single(emitted);
                var start = before + (17 + releasedX[puff.NativeSlot] / 256.0, -11);
                Assert.Equal(start, puff.Origin);
                Assert.Equal((engine.RNG.Value & 1) == 0, puff.DriftRight);
                SpawnPending();
                Assert.Equal(start + (puff.DriftRight ? 0.75 : -0.75, -2), puff.Origin);
                // The fixture retires each puff immediately after its first integration.
                releasedX[puff.NativeSlot] = (releasedX[puff.NativeSlot] + (puff.DriftRight ? 192 : -192)) & 255;
                puff.Kill();
                emissions++;
            }
            else
                Assert.Empty(emitted);
            Assert.Equal(r[0] < 1549 ? 0 : 1, music.Count);
            if (r[0] == 1549)
                Assert.Equal(49227, engine.RNG.Value);
            Assert.Equal(r[17], flight.Step);
            if (r[0] == 1674)
                Assert.Equal(7205, engine.CameraConstraintsBox.Left.Floor());
            foreach (var shot in shots.Where(s => !s.MarkedToRemove))
            {
                shot.PreThink();
                shot.DoFrame();
                shot.PostThink();
            }
            Assert.Equal((r[2], r[3]), (actor.Combat.Phase, actor.Combat.Step));
            Assert.True(actor.Health == (r[0] < 1547 ? 125 : 109), $"Rescue armor HP {actor.Health} at {r[0]}");
            Assert.Equal(actor.Origin, carrier.PassengerOrigin);
            Assert.Equal(new Vector(r[4] / 256.0, r[5] / 256.0), actor.Origin);
            Assert.Equal(new Vector(r[10] / 256.0, r[11] / 256.0), player.Origin);
            Assert.Equal(r[18] == 0, shots[0].MarkedToRemove);
            Assert.Equal(r[12] != 50, player.IsCaptured);
            var control = carrier.GetRescueControl(player);
            Assert.Equal(r[12] switch
            {
                46 => IntroPlayerControl.Phase.Stun, 48 => IntroPlayerControl.Phase.Grip,
                50 => IntroPlayerControl.Phase.Conversation, _ => throw new InvalidOperationException()
            }, control.Mode);
            Assert.Equal(r[0] switch { < 1547 => 1, 1547 or >= 1957 => 0, < 1594 => 2, _ => 4 }, control.Step);
            Assert.Equal(r[12] == 50, player.InputLocked);
            Assert.False(player.CanEnterNativePauseMenu);
            int tick = r[0] - 1548 - (r[0] >= 1566 ? 16 : 0);
            int up = tick is >= 0 and <= 21 ? 512 - 64 * tick : -64;
            Assert.Equal(new Vector(-138 / 256.0, -up / 256.0), player.ControllerVelocity);
            Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        }
        Assert.Equal(57, emissions);
        Assert.Equal(3002, engine.RNG.Value);
        Tick();
        Assert.Equal(22, flight.Step);
        Assert.True(actor.MarkedToRemove);
        Assert.False(player.IsCaptured);
        Assert.True(shots.TrueForAll(shot => shot.MarkedToRemove));
        Assert.Equal(8, pool.FreeCount);
        for (int tick = 1; tick <= 180; tick++)
        {
            Tick();
            Assert.Equal(tick < 180 ? 22 : 24, flight.Step);
            Assert.Equal(tick < 129 ? 1 : 2, music.Count);
        }
        Assert.Equal(new byte[] { 0x25, 0x26 }, music);
        Assert.Equal(24, flight.Step);
        SpawnPending();
        var closing = Assert.Single(engine.Entities.OfType<Dialogue>(), d => d.Active);
        Assert.Equal(8, closing.PageCount);
        Assert.False(closing.Visible);
        Assert.True(player.InputLocked);
        var zero = Assert.Single(engine.Entities.OfType<Zero>());
        Assert.True(zero.Visible);
        Assert.Equal(new Vector(4, 0), zero.Velocity);
        int anchor = engine.Camera.Left.Floor() + 192;
        for (int frame = 2201; frame <= 2692; frame++)
        {
            player.PushKeys(playWarningInput && frame is >= 2243 and <= 2651 ? Keys.START : Keys.NONE);
            Tick();
            closing.DoFrame();
            var control = carrier.GetRescueControl(player);
            Assert.Equal(IntroPlayerControl.Phase.Conversation, control.Mode);
            if (playWarningInput)
            {
                Assert.Equal(frame is >= 2292 and <= 2331 ? 36 : 0, closing.TextInsetLeft);
                Assert.Equal(frame is >= 2332 and <= 2602 ? 36 : 0, closing.TextInsetRight);
                Assert.Equal(frame switch { < 2292 => 0, 2292 => 2, < 2300 => 4, < 2383 => 6, _ => 8 }, control.Step);
                Assert.Equal(frame switch { < 2300 => 0, < 2307 => 2, < 2390 => 3, < 2398 => 2, _ => 0 }, control.Image);
            }
            else if (frame > 2600)
                Assert.Equal(6, control.Step);
            Assert.Equal(anchor, carrier.Origin.X.Floor());
            Assert.Equal(frame < 2292 ? Direction.RIGHT : Direction.LEFT, zero.Direction);
            if (frame == 2338 && playWarningInput)
                Assert.Equal(257, (int)zero.SpriteSheet.GetFrameSequence("Intro")[zero.CurrentAnimation.CurrentFrame].SourceBox.Left);
            Assert.True(closing.Active == (!playWarningInput || frame < 2692), $"Farewell at {frame}");
            Assert.Equal(frame >= 2202 && (!playWarningInput || frame <= 2650), closing.Visible);
            if (frame == 2290)
                Assert.Equal(new Box(engine.Camera.Width / 2 - 88, (engine.Camera.Height - 224) / 2 + 32, 176, 96), closing.PanelBounds);
        }
        Assert.Equal(playWarningInput ? 7 : 0, closing.PageIndex);
        if (!playWarningInput)
        {
            closing.Close();
            Tick();
        }
        Tick();
        var ground = zero.Origin;
        for (int frame = 2694; frame <= 2719; frame++)
        {
            // Moving the camera after the first hidden submission must not
            // delay handoff. A fresh test at camera top minus 32 would miss it.
            if (!playWarningInput && frame == 2719)
                engine.Camera.SetOrigin((engine.Camera.Origin.X, 376), false);
            Tick();
            Assert.True(player.InputLocked);
            Assert.False(carrier.MarkedToRemove);
            // $88:A6DA arms VY on the last ground pose. $88:A6F5 reads the
            // preceding submission flag before applying the next vertical step.
            Assert.Equal(new Vector(4, FixedSingle.FromSubpixels(frame < 2700 ? 0 : -2726)), zero.Velocity);
            Assert.Equal(ground.X, zero.Origin.X);
            Assert.Equal(frame < 2718, zero.Visible);
            Assert.Equal(frame == 2719, player.X1VictoryActive);
            int[] starts = [153, 119, 85, 51, 22, 6];
            Assert.Equal(starts[System.Math.Min(frame - 2694, 5)],
                (int)zero.SpriteSheet.GetFrameSequence("Intro")[zero.CurrentAnimation.CurrentFrame].SourceBox.Left);
            Assert.Equal(ground.Y - FixedSingle.FromSubpixels(System.Math.Max(0, frame - 2700) * 2726), zero.Origin.Y);
        }
        var exitView = engine.CameraConstraintsBox;
        var lastOrigin = carrier.Origin;
        for (int frame = 2720; frame <= 2921; frame++)
        {
            Tick();
            Assert.False(carrier.MarkedToRemove);
            Assert.Equal(lastOrigin, carrier.Origin);
            Assert.Null(carrier.GetRescueControl(player));
            Assert.Equal(exitView, engine.CameraConstraintsBox);
            Assert.Equal(1, completions);
        }
        Assert.True(player.X1VictoryActive);
        Assert.Equal(new Vector(-138 / 256.0, 64 / 256.0), player.ControllerVelocity);
        Assert.True(Assert.Single(engine.Entities.OfType<Zero>()).MarkedToRemove);
        Assert.DoesNotContain(engine.Entities.OfType<IntroRescueShot>(), shot => !shot.MarkedToRemove);
    }

    [Theory]
    [InlineData(false, false, false, -1)]
    [InlineData(false, false, false, -1, true)]
    [InlineData(true, false, false, -1)]
    [InlineData(true, true, false, -1)]
    [InlineData(true, true, true, -1)]
    [InlineData(true, false, false, 1)]
    [InlineData(true, false, false, 181)]
    [InlineData(true, false, false, 271)]
    public void RoadAttackerCarrierWaitsForPlayerThenCreatesLinkedVehicles(bool encounter, bool cancel, bool replaceBounds, int loseAnchorAfter, bool missingRoad = false)
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(0, 256, 7168, 224);
        ((Entity)engine.Camera).Origin = (7009, 384);
        var type = typeof(RoadAttackerCarrier);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        var player = Target();
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new XSharp.Engine.World.World(4, 32));
        // A lower road changes the passenger's touchdown, hence the release tick.
        int landingY = encounter ? 448 : 464;
        Moq.Mock.Get(engine).Protected().Setup<XSharp.Engine.World.Scene>("CreateScene", Moq.Protected.ItExpr.IsAny<int>())
            .Returns<int>(id => new Moq.Mock<XSharp.Engine.World.Scene>(id).Object);
        for (int x = 7424; !missingRoad && x < 7568; x += 16)
            engine.World.ForegroundLayout.AddMap((x, landingY), CollisionData.SOLID);
        player.Origin = (7007, 436);
        engine.Content.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        var fixture = LevelPackageTests.Fixture();
        // Use the shipped placement, isolating the carrier from unrelated map controllers.
        static string DirectoryOfTest([System.Runtime.CompilerServices.CallerFilePath] string source = "") =>
            Path.GetDirectoryName(source)!;
        using var file = File.OpenRead(Path.Combine(DirectoryOfTest(), "../XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel"));
        var placement = Assert.Single(LevelPackage.Read(file).Entries["entities/entities.json"].EnumerateArray(),
            e => e.GetProperty("ClassName").GetString() == "logic_road_attacker_carrier");
        fixture["entities/entities.json"].AsArray().Add(System.Text.Json.Nodes.JsonNode.Parse(placement.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        foreach (var apply in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            apply(engine);
        var carrier = Assert.IsType<RoadAttackerCarrier>(Assert.Single(engine.Entities.GetEntitiesByTargetName("intro_road_carrier")));
        carrier.Spawn();
        Get<EntitySet<Entity>>("spawnedEntities").Remove(carrier);
        FinishSpawn(carrier);
        void Advance()
        {
            carrier.PreThink();
            carrier.DoFrame();
            carrier.PostThink();
        }
        Advance();
        Assert.Equal(0, engine.CameraConstraintsBox.Left.Floor());
        player.Origin = (7008, 436);
        Advance();
        Assert.Equal(6976, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(7680, engine.CameraConstraintsBox.Right.Floor());
        Assert.Equal(256, engine.CameraConstraintsBox.Top.Floor());
        Assert.Equal(480, engine.CameraConstraintsBox.Bottom.Floor());
        for (int i = 0; i < 650; i++)
            Advance();
        var cars = engine.Entities.OfType<RoadAttacker>().ToArray();
        Assert.Equal(2, cars.Length);
        Assert.All(cars, car =>
        {
            Assert.Same(carrier, car.Carrier.Target);
            Assert.False(car.SpawnOnNear);
            Assert.False(car.Respawnable);
        });

        if (encounter)
        {
            // A full road skips the next request. Losing a delivery to
            // distance frees a slot but must not advance the boss encounter.
            for (int i = 0; i < 300; i++)
                Advance();
            Assert.Equal(2, engine.Entities.OfType<RoadAttacker>().Count());
            var lost = cars[0];
            lost.CreateResources();
            lost.NotifySpawn();
            lost.PostSpawn();
            player.Origin = (carrier.Origin.X - 384, 436);
            lost.PreThink();
            lost.DoFrame();
            Assert.True(lost.MarkedToRemove);
            player.Origin = (7318, 436);
            carrier.VehicleRetired();
            for (int i = 0; i < 300; i++)
                Advance();
            cars = engine.Entities.OfType<RoadAttacker>().Where(c => !c.MarkedToRemove).ToArray();
            Assert.Equal(2, cars.Length);
            Assert.DoesNotContain(lost, cars);
        }

        int arrivals = 0;
        var passenger = engine.Entities.Create<Camera>().Target;
        passenger.Alive = true;
        passenger.Origin = (7400, 436);
        void Signal(string input, Entity source) =>
            engine.EntityOutputs.FireInput(new EntityIOContext(carrier, source, source),
                "intro_road_carrier", input, "!activator");
        var events = new List<string>();
        carrier.BossArrival += _ =>
        {
            arrivals++;
            Assert.True(player.InputLocked);
            var arriving = Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>());
            Assert.Equal(244, (arriving.Origin.X.RawValue >> 8) & 255);
            Assert.Equal(38, (arriving.Origin.Y.RawValue >> 8) & 255);
            Get<EntitySet<Entity>>("spawnedEntities").Remove(arriving);
            FinishSpawn(arriving);
            Assert.True(arriving.Alive);
            Assert.False(arriving.Visible); // $83:CF78 leaves the first submission for the following dispatch.
            Assert.False(arriving.Animating);
            Assert.Equal(Direction.LEFT, arriving.Direction);
            Assert.Equal(Direction.RIGHT, arriving.DefaultDirection);
            Assert.Equal(0, arriving.CurrentAnimation.CurrentFrame);
            if (encounter)
                Signal("TrackEncounter", passenger);
        };
        carrier.ReadyToBoard += _ => events.Add("ready");
        carrier.Departed += _ => events.Add("departed");
        carrier.EncounterEnded += _ => events.Add("end");
        player.Origin = (7318, 436);
        if (!encounter)
            carrier.VehicleRetired();
        carrier.VehicleRetired();
        for (int i = 0; i < 70; i++)
            Advance();
        Assert.False(carrier.MarkedToRemove);
        Assert.Equal(6976, engine.CameraConstraintsBox.Left.Floor());
        foreach (var car in cars)
            car.Kill();
        player.Direction = Direction.LEFT;
        Advance();
        Advance();
        Assert.Equal(Direction.LEFT, player.Direction);
        engine.Camera.SetOrigin((7318, 384), false);
        engine.Camera.FocusOn = player;
        var trace = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "handoff-camera.csv"))
            .Skip(1).Select(line => Array.ConvertAll(line.Split(','), int.Parse)).ToArray();
        Assert.Equal(50, trace.Length);
        foreach (var row in trace)
        {
            Advance();
            engine.Camera.PostThink();
            engine.NotifyCameraUpdated();
            var bounds = engine.CameraConstraintsBox;
            Assert.Equal(Direction.RIGHT, player.Direction);
            Assert.True(engine.Camera.Left.Floor() == row[2],
                $"Clip {row[0]} frame {row[1]} expected left {row[2]}, got {engine.Camera.Left}");
            Assert.Equal(row[3], bounds.Left.Floor());
            Assert.Equal(row[4], bounds.Right.Floor() - engine.Camera.Width.Floor());
            Assert.True(player.InputLocked);
            if (cancel && row[0] == 6 && row[1] == 1)
            {
                var nextBounds = new Box(7100, 256, 480, 224);
                if (replaceBounds)
                {
                    engine.CameraConstraintsBox = nextBounds;
                    engine.NotifyCameraUpdated();
                    Assert.Equal(nextBounds, engine.CameraConstraintsBox);
                }
                carrier.Kill();
                Assert.False(player.InputLocked);
                Assert.Equal(replaceBounds ? nextBounds : new Box(6976, 256, 704, 224), engine.CameraConstraintsBox);
                return;
            }
        }
        Assert.True(player.InputLocked);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(7286, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(7286 + engine.Camera.Width.Floor(), engine.CameraConstraintsBox.Right.Floor());
        player.Origin = (7400, 436);
        int arrivalTicks = 0;
        // Simulate the previous occupant's fractional bytes remaining in $0EA8.
        engine.UseOriginalObjectSlots = true;
        var enemySlots = RoadAttackerCarrier.EnemySlots(engine);
        Assert.True(enemySlots.TryReserveUntilDeath(carrier, out _));
        Assert.True(enemySlots.Pool.TryAllocate(5000, out var oldSlot));
        Assert.Equal(0xEA8, oldSlot.Address);
        enemySlots.Pool.Release(5000, new Vector(FixedSingle.FromSubpixels(244), FixedSingle.FromSubpixels(38)));
        PreparePassenger();
        var entryEvents = new List<string>();
        var landingSounds = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += sound =>
        {
            if (sound.Command == 0x39)
                landingSounds.Add(sound);
        };
        int touchdown = -1;
        carrier.PassengerLanded += _ =>
        {
            touchdown = arrivalTicks;
            Assert.Empty(landingSounds);
            Assert.Empty(engine.Entities.OfType<RideArmorDust>());
            engine.RNG.UpdateSeed(53943); // Before $83:CD6C in the captured landing.
            Assert.True(player.InputLocked);
            Assert.Equal(landingY - 34, carrier.PassengerOrigin.Y.Floor());
            var actor = Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>());
            Assert.Equal(actor.Origin, carrier.PassengerOrigin);
            Assert.Equal(1, actor.CurrentAnimation.CurrentFrame);
            Assert.Equal(244, (actor.Origin.X.RawValue >> 8) & 255);
            // The lower floor adds three displacements of 5.75 px.
            Assert.Equal(encounter ? 38 : 102, (actor.Origin.Y.RawValue >> 8) & 255);
            Assert.Equal(13, enemySlots.Pool.FreeCount);
            entryEvents.Add("landed");
        };
        carrier.EncounterReady += _ =>
        {
            Assert.False(player.InputLocked);
            entryEvents.Add("ready");
        };
        bool fighting = false;
        var poses = new List<int>();
        for (int i = 0; i < 1600 && !carrier.MarkedToRemove; i++)
        {
            if (arrivals == 1 && player.InputLocked)
                arrivalTicks++;
            Advance();
            // $83:D667 consumes contact one update later. The first camera
            // tick masks the pulse, so the first offset is two ticks after contact.
            if (arrivals == 1 && player.InputLocked)
            {
                int age = touchdown < 0 ? -1 : arrivalTicks - touchdown;
                int expected = age is 2 or 4 or 6 or 8 ? 2 : 0;
                Assert.Equal(new Vector(0, expected), carrier.CameraShakeOffset);
            }
            if (!encounter && entryEvents.Count == 2)
            {
                var armor = Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>());
                Assert.False(armor.MarkedToRemove);
                Assert.IsAssignableFrom<XSharp.Engine.Entities.Enemies.Enemy>(armor);
                Assert.False(carrier.MarkedToRemove);
                fighting = true;
                armor.Kill();
                Advance();
                break;
            }
            if (arrivals == 1 && player.InputLocked)
            {
                var actor = Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>());
                int pose = actor.CurrentAnimation.CurrentFrame;
                if (poses.Count == 0 || poses[^1] != pose)
                    poses.Add(pose);
                var box = actor.CurrentAnimation.CurrentFrameBoundingBox;
                Assert.Equal(pose == 1 ? 43 : 34, (box.Bottom - box.Origin.Y).Floor());
            }
        }
        Assert.Equal(missingRoad ? 0 : 1, landingSounds.Count);
        var dust = engine.Entities.OfType<RideArmorDust>().OrderBy(p => p.NativeSlot).ToArray();
        Assert.Equal(missingRoad ? 0 : 2, dust.Length);
        if (!missingRoad)
        {
            Assert.Equal(26775, engine.RNG.Value);
            int x = carrier.BossOrigin.X.Floor();
            Assert.Equal(new Vector(x + 15, landingY - 2), dust[0].Origin);
            Assert.Equal(new Vector(x - 15, landingY - 2), dust[1].Origin);
        }
        Assert.Equal(!encounter && !missingRoad, fighting);
        Assert.Equal(missingRoad ? new[] { 0, 1 } : new[] { 0, 1, 5, 0, 2, 3, 4, 3, 2 }, poses);
        Assert.Equal(1, arrivals);
        Assert.True(Assert.Single(engine.Entities.OfType<RoadAttackerPassenger>()).MarkedToRemove);
        Assert.Equal(carrier.MarkedToRemove ? 15 : 14, enemySlots.Pool.FreeCount);
        if (missingRoad)
        {
            Assert.Empty(entryEvents);
            Assert.False(player.InputLocked);
            Assert.True(carrier.MarkedToRemove);
            Assert.Equal(6976, engine.CameraConstraintsBox.Left.Floor());
            Assert.Equal(7680, engine.CameraConstraintsBox.Right.Floor());
            return;
        }
        Assert.Equal(new[] { "landed", "ready" }, entryEvents);
        Assert.Equal(encounter ? 417 : 420, arrivalTicks);
        Assert.False(player.InputLocked);
        Assert.InRange(carrier.BossOrigin.X.Floor() - 7318 - 180, -9, 8);
        if (encounter)
        {
            Assert.False(carrier.MarkedToRemove);
            Assert.Equal(7400, carrier.Origin.X.Floor());
            // A map output can replace the tracked actor before the deferred
            // spawn pass. Keep the last position until the new actor is live.
            passenger.Kill();
            passenger = engine.Entities.Create<Camera>().Target;
            passenger.Origin = (7412, 436);
            passenger.Spawn();
            Signal("TrackEncounter", passenger);
            Advance();
            Assert.False(carrier.MarkedToRemove);
            Assert.Equal(7400, carrier.Origin.X.Floor());
            Get<EntitySet<Entity>>("spawnedEntities").Remove(passenger);
            FinishSpawn(passenger);
            Advance();
            Assert.Equal(7412, carrier.Origin.X.Floor());
            var escape = engine.Entities.Create<Camera>().Target;
            escape.Alive = true;
            int requests = 0, checkedCamera = 0, recallTicks = 0;
            var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Intro", "encounter-camera.csv");
            foreach (var line in File.ReadLines(path).Skip(1))
            {
                var row = Array.ConvertAll(line.Split(','), int.Parse);
                player.Origin = (row[2] + 0.75, 436);
                escape.Origin = (row[3] + 0.5, 400);
                if (row[1] == 1)
                {
                    if (++requests == 1)
                        engine.EntityOutputs.FireInput("intro_road_carrier", "CenterOnPlayer");
                    else
                    {
                        engine.EntityOutputs.FireInput("intro_road_carrier", "RecallCarrier");
                        if (loseAnchorAfter >= 0)
                        {
                            for (int i = 0; i < loseAnchorAfter; i++)
                                Advance();
                            passenger.Kill();
                            Advance();
                            Assert.True(carrier.MarkedToRemove);
                            Assert.False(player.InputLocked);
                            Assert.Equal(new Box(6976, 256, 704, 224), engine.CameraConstraintsBox);
                            Assert.DoesNotContain("departed", events);
                            Assert.DoesNotContain("end", events);
                            return;
                        }
                        for (; recallTicks < row[9]; recallTicks++)
                            Advance();
                        Signal("FrameEscape", escape);
                    }
                }
                Advance();
                if (requests == 2)
                    recallTicks++;
                engine.Camera.PostThink();
                engine.NotifyCameraUpdated();
                var bounds = engine.CameraConstraintsBox;
                Assert.True(engine.Camera.Left.Floor() == row[4],
                    $"Encounter frame {row[0]} expected left {row[4]}, got {engine.Camera.Left}");
                Assert.Equal(row[5], bounds.Left.Floor());
                Assert.Equal(row[6], bounds.Right.Floor() - engine.Camera.Width.Floor());
                checkedCamera++;
            }
            Assert.Equal(2, requests);
            Assert.Equal(68, checkedCamera);
            for (int i = recallTicks; i < 300; i++)
                Advance();
            Assert.Equal(new[] { "ready" }, events);
            // Clip 6: the first actor disappears on boarding. Its replacement
            // takes over after departure and can retire before the clear signal.
            engine.EntityOutputs.FireInput("intro_road_carrier", "ConfirmBoarding");
            passenger.Kill();
            for (int i = 0; i < 181; i++)
                Advance();
            Assert.False(carrier.MarkedToRemove);
            Assert.Equal(new[] { "ready", "departed" }, events);
            escape.Origin = (7443, 256);
            Signal("TrackEncounter", escape);
            Advance();
            Assert.Equal(7443, carrier.Origin.X.Floor());
            escape.Kill();
            Advance();
            Assert.False(carrier.MarkedToRemove);
            Assert.Equal(7443, carrier.Origin.X.Floor());
            engine.EntityOutputs.FireInput("intro_road_carrier", "ClearDeparture");
            Advance();
            Assert.Equal(new[] { "ready", "departed", "end" }, events);
        }
        else
            Assert.Empty(events);
        Assert.True(carrier.MarkedToRemove);
        Assert.Equal(6976, engine.CameraConstraintsBox.Left.Floor());
        Assert.Equal(7680, engine.CameraConstraintsBox.Right.Floor());
    }

    [Fact]
    public void RoadAttackerRequiresPlayerOnApproachSideAndSupportAtSixteenPixels()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var player = Target();
        var car = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(160, 176) }).Target;
        player.Origin = (160.75, 100);
        Assert.True(car.CanSpawnFromProximity());
        player.Origin = (161, 100);
        Assert.False(car.CanSpawnFromProximity());
        player.Origin = (100, 100);
        var unsupported = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(160, 175) }).Target;
        Assert.False(unsupported.CanSpawnFromProximity());
    }

    [Theory]
    [InlineData(1, 483, 100, true, false)]
    [InlineData(1, 484, 100, true, true)]
    [InlineData(1, 484, 100, false, false)]
    [InlineData(1, 100, 42, true, true)]
    [InlineData(69, 485, 100, true, true)]
    [InlineData(102, 516, 100, true, true)]
    public void RoadAttackerChecksDistanceAfterEachDeliveryUpdate(
        int tick, int carrierX, int carrierY, bool retire, bool removed)
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        Target().Origin = (100.75, 100);
        var anchor = (Entity)engine.Camera;
        anchor.Alive = true;
        anchor.Origin = (150, 100);
        var car = engine.Entities.Create<RoadAttacker>(new
        {
            Origin = new Vector(150.25, 80.5),
            Carrier = engine.Entities.GetReferenceTo(anchor)
        }).Target;
        car.Spawn();
        car.CreateResources();
        car.NotifySpawn();
        car.PostSpawn();
        car.KillOnOffscreen = retire;
        var body = Assert.Single(engine.Entities.OfType<RoadAttackerBody>());
        var clamp = Assert.Single(engine.Entities.OfType<RoadAttackerClamp>());
        for (int i = 1; i <= tick; i++)
        {
            Assert.False(car.MarkedToRemove);
            if (i == tick)
                anchor.Origin = (carrierX, carrierY);
            car.PreThink();
            car.DoFrame();
            car.PostThink();
        }
        Assert.Equal(removed, car.MarkedToRemove);
        Assert.Equal(removed, body.MarkedToRemove);
        Assert.False(clamp.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<RoadAttackerDebris>());
    }

    [Fact]
    public void RoadAttackerRidesMovingAnchorThenReleasesWithRecordedSpeed()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        var anchor = Target();
        var car = engine.Entities.Create<RoadAttacker>(new
        {
            Origin = new Vector(150.25, 80.5),
            Carrier = engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Sprite>(anchor)
        }).Target;
        car.Spawn();
        car.CreateResources();
        car.NotifySpawn();
        car.PostSpawn();
        car.KillOnOffscreen = false;
        for (int i = 1; i <= 102; i++)
        {
            anchor.Origin = (150 + i, 100);
            car.PreThink();
            car.DoFrame();
            car.PostThink();
            if (i == 68)
                Assert.Equal(new Vector(218.25, 120.5), car.Origin);
        }
        Assert.Equal(new Vector(220.25, 120.5), car.Origin);
        Assert.Equal(-570, car.Velocity.X.RawValue >> 8);
        Assert.Empty(engine.Entities.OfType<RoadAttackerShot>());
    }

    [X1RomFact]
    public void RoadAttackerSourceChecksPlayerSideGroundSlotCountAndWorldBottom()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal(Convert.FromHexString("A50538EDAD0BE2209030A910852A642922A09084C9349022"), rom.Read(0x81D5D9, 24));
        Assert.Equal(Convert.FromHexString("22D0A184C000F016C004B016"), rom.Read(0x81D5F1, 12));
        Assert.Equal(Convert.FromHexString("C98001B007A508C90003900C"), rom.Read(0x81D5A4, 12));
    }

    [Theory]
    [InlineData(483.9, 767, false)]
    [InlineData(484, 100, true)]
    [InlineData(100, 768, true)]
    [InlineData(100, -1, true)]
    public void RoadAttackerRetiresAtIntegerDistanceOrWorldBottom(double x, int y, bool removed)
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        Target().Origin = (100.75, 100);
        var car = engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(x, y) }).Target;
        car.Spawn();
        car.CreateResources();
        car.NotifySpawn();
        car.PostSpawn();
        car.KillOnOffscreen = true;
        car.PreThink();
        car.DoFrame();
        Assert.Equal(removed, car.MarkedToRemove);
    }

    [Fact]
    public void RoadAttackerCameraEventDefersRejectionUntilInitialization()
    {
        PrepareEventSpawning();
        Prepare(typeof(RoadAttacker));
        Floor();
        Target().Origin = (100, 160);
        engine.UseOriginalObjectSlots = true;
        RoadAttacker Car(int x) => engine.Entities.Create<RoadAttacker>(new
        {
            Origin = new Vector(x, 180),
            SpawnOnNear = true,
            SpawnOnCameraColumn = true
        }).Target;
        Car(160).Spawn();
        Car(240).Spawn();
        var third = Car(320);
        Assert.True(third.CanSpawnFromProximity());
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
        Assert.True(slots.TryReserveUntilDeath(third, out var slot));
        third.Spawn();
        Assert.True(third.Spawning);
        third.CreateResources();
        third.NotifySpawn();
        third.PostSpawn();
        Assert.True(third.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<RoadAttackerBody>());
        FinishRemoval(third);
        Assert.True(slots.Pool.TryAllocate(5000, out var reused));
        Assert.Equal(slot.Address, reused.Address);
    }

    [Fact]
    public void RoadAttackerRejectsThirdCarIncludingPendingSpawns()
    {
        Prepare(typeof(RoadAttacker));
        Floor();
        Target();
        RoadAttacker Car(int x) => engine.Entities.Create<RoadAttacker>(new { Origin = new Vector(x, 176) }).Target;
        var first = Car(160);
        var second = Car(240);
        var third = Car(320);
        Assert.True(first.CanSpawnFromProximity());
        first.Spawn();
        Assert.True(second.CanSpawnFromProximity());
        second.Spawn();
        Assert.False(third.CanSpawnFromProximity());
        first.Kill();
        Assert.True(third.CanSpawnFromProximity());
    }
}
