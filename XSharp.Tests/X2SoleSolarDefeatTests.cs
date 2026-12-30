using Moq;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SoleSolar BeginSolarDefeat(bool seeker, int tile = 0, bool charging = true)
    {
        PrepareMovieInventory(OriginalGame.X2);
        Mock.Get(Get<IRomLevelRuntime>("mmx")).SetupGet(runtime => runtime.ObjLoad).Returns(tile);
        var body = SpawnSolarWithLinks(tile: tile);
        PrepareSlidameDestruction();
        PrepareFacingSprite<ExplosionEffect>("Explosion", "Explosion", 1);
        PrepareDropSheet(typeof(SmallAmmoRecover));
        body.HomingBurst = seeker;
        for (int step = 1; step <= (charging ? 154 : 140); step++)
            RunSolarVisit(body);
        Assert.Equal(charging ? SoleSolarPhase.Charging : SoleSolarPhase.Open, body.Phase);
        engine.RNG.UpdateSeed(0x0D37);
        body.Health = 0;
        Assert.True(body.Broke);
        Assert.False(body.Visible);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(0x0D37, engine.RNG.Value);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
        RunSolarVisit(body);
        Assert.False(body.Visible);
        Assert.False(body.CheckTouchingEntities);
        Assert.False(body.MarkedToRemove);
        Assert.Equal(0x0D37, engine.RNG.Value);
        return body;
    }

    [Theory]
    [InlineData(false, 0, 0x0D37)]
    [InlineData(false, 1, 0x76D4)]
    [InlineData(true, 2, 0x2C64)]
    [InlineData(true, 3, 0x917A)]
    [InlineData(false, 4, 0x1C4A)]
    [InlineData(false, 5, 0xFD9B)]
    [InlineData(false, 6, 0xFD9B)]
    [InlineData(true, 6, 0xFD9B)]
    public void SoleSolarReservesTheBurstBeforeDrawingVelocities(bool seeker, int free, int finalSeed)
    {
        var body = BeginSolarDefeat(seeker, seeker ? 5 : 0);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var cues = new List<byte>();
        engine.NativeSoundRequested += request => cues.Add((byte)request.Command);
        Assert.Equal(39, pool.FreeCount);
        for (int n = 0; n < 39; n++)
            Assert.True(pool.TryAllocate(4000 + n, out _));
        for (int n = 0; n < free; n++)
        {
            pool.WriteRetainedWord(4000 + n, 0x0C, 0x1234);
            pool.Release(4000 + n, new Vector(FixedSingle.FromSubpixels((short)(33 + 2 * n)),
                FixedSingle.FromSubpixels((short)(117 + n))));
        }

        typeof(BaseEngine).GetProperty(nameof(engine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        StepSoleSolar(body, 1);
        Assert.Equal(0x0D37, engine.RNG.Value);
        Assert.Equal(new byte[] { 0x23 }, cues);
        Assert.Equal(0, pool.FreeCount);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(new byte[] { 0x23 }, cues);
        Assert.Equal(finalSeed, engine.RNG.Value);

        var debris = engine.Entities.OfType<X2EnemyDebris>().OrderBy(chip => chip.NativeSlotAddress).ToArray();
        Assert.Equal(System.Math.Min(5, free), debris.Length);
        (short X, short Up)[] velocities = [(512, 1408), (-640, 1408), (-640, 1152), (512, 1152), (512, 1152)];
        int[] frames = seeker ? [47, 50, 49, 48, 45] : [50, 49, 48, 45, 46];
        for (int n = 0; n < debris.Length; n++)
        {
            var chip = debris[n];
            Assert.Equal(0x1838 + n * 32, chip.NativeSlotAddress);
            Assert.Equal((seeker ? 0xB3 : 0xB2) - n, chip.FragmentSubtype);
            Assert.Equal(0, pool.ReadRetainedWord(chip.Index, 0x0C));
            Assert.Equal(SoleSolar.Data.Key, chip.SpriteSheetName);
            Assert.Equal((byte?)(seeker ? 4 : 6), chip.OriginalObjectPalette);
            Assert.Equal(frames[n], chip.OriginalState.AnimationFrame);
            Assert.Equal(frames[n], chip.CurrentAnimation.CurrentFrame);
            Assert.Equal(body.Direction, chip.Direction);
            Assert.False(chip.Visible);
            Assert.Equal(0xB18C + 5 * (frames[n] - 45), chip.OriginalState.AnimationScript);
            Assert.Equal(1, chip.OriginalState.AnimationRemaining);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(velocities[n].X),
                FixedSingle.FromSubpixels((short)-velocities[n].Up)), chip.Velocity);
            Assert.Equal(body.Origin.RoundToFloor() + new Vector(FixedSingle.FromSubpixels((short)(33 + 2 * n)),
                FixedSingle.FromSubpixels((short)(117 + n))), chip.Origin);
        }
        if (free == 6)
        {
            var explosion = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>());
            Assert.Equal(0x18D8, explosion.NativeSlotAddress);
            Assert.Equal(5, explosion.OriginalState.AnimationFrame);
            Assert.Equal(body.Origin.RoundToFloor() + new Vector(FixedSingle.FromSubpixels(43),
                FixedSingle.FromSubpixels(122)), explosion.Origin);
        }
        else
            Assert.Empty(engine.Entities.OfType<X2EnemyExplosion>());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SoleSolarMovesTheReusedChargeSlotUntilTheLastDescentVisit(bool seeker)
    {
        var body = BeginSolarDefeat(seeker);
        var start = body.Origin;
        RunSolarVisit(body);
        var chip = Assert.Single(engine.Entities.OfType<X2EnemyDebris>(), c => c.NativeSlotAddress == 0x1838);
        var stem = Assert.Single(engine.Entities.OfType<SoleSolarLink>(), c => !c.MarkedToRemove);
        for (int n = 1; n < 64; n++)
        {
            RunSolarVisit(body);
            Assert.False(chip.MarkedToRemove);
            Assert.False(stem.MarkedToRemove);
            Assert.Equal(start + (0, n), body.Origin);
            Assert.Equal(body.Origin + (0, 32), stem.Origin);
            Assert.Equal(start.X + 2, chip.Origin.X);
            Assert.Equal(n % 2 == 0, chip.Visible);
            Assert.Equal(0xFD9B, engine.RNG.Value);
            if (n == 1)
                Assert.Equal(start.Y - 5 + FixedSingle.FromSubpixels(176), chip.Origin.Y);
            if (n == 2)
                Assert.Equal(start.Y - 3 + FixedSingle.FromSubpixels(144), chip.Origin.Y);
        }
        Assert.Equal(start.Y + 69 + FixedSingle.FromSubpixels(128), chip.Origin.Y);
        var last = chip.Origin;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var order = new List<string>();
        stem.DeathEvent += _ => order.Add("stem");
        chip.DeathEvent += _ => order.Add("charge slot");
        body.DeathEvent += _ => order.Add("body");
        engine.RNG.Advanced += (_, _) =>
        {
            order.Add("drop");
            Assert.False(pool.TryGetOwner(0x1818, out _));
            Assert.False(pool.TryGetOwner(0x1838, out _));
            Assert.False(body.MarkedToRemove);
        };
        RunSolarVisit(body);
        Assert.Equal(new[] { "stem", "charge slot", "drop", "body" }, order);
        Assert.True(body.MarkedToRemove && stem.MarkedToRemove && chip.MarkedToRemove);
        Assert.Equal(last, chip.Origin);
        Assert.Equal(start + (0, 64), body.Origin);
        Assert.Equal(0xF893, engine.RNG.Value);
        Assert.Equal(4, engine.Entities.OfType<X2EnemyDebris>().Count(c => !c.MarkedToRemove));
    }

    [Theory]
    [InlineData(0xFFFE, 0xFFFD, 0, 4)]
    [InlineData(0xFFFE, 0xFFFD, 1, 4)]
    [InlineData(0xFFFE, 0xFFFD, 16, 0)]
    [InlineData(217, 0x02DB, 0, 0)]
    [InlineData(218, 0x02DC, 1, 3)]
    [InlineData(241, 0x02F3, 0, 3)]
    [InlineData(242, 0x02F4, 1, 4)]
    [InlineData(242, 0x02F4, 16, 0)]
    public void SoleSolarDrawsOnceAtTheFinalPositionBeforeSearchingForAnItemSlot(int seed, int result, int occupied, int kind)
    {
        var body = BeginSolarDefeat(false);
        var start = body.Origin;
        for (int visit = 0; visit < 64; visit++)
            RunSolarVisit(body);
        Assert.Equal(start + (0, 63), body.Origin);
        if (kind == 4) PrepareDropSheet(typeof(BigAmmoRecover));
        var items = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        for (int n = 0; n < occupied; n++)
            Assert.True(items.TryAllocate(5000 + n, out _));
        var fractions = new Vector(FixedSingle.FromSubpixels((short)(73 + occupied)),
            FixedSingle.FromSubpixels((short)(133 + occupied)));
        if (occupied < 16)
        {
            Assert.True(items.TryAllocate(6000, out _));
            items.Release(6000, fractions);
        }
        engine.RNG.UpdateSeed((ushort)seed);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        RunSolarVisit(body);
        Assert.True(body.MarkedToRemove);
        Assert.Equal(1, draws);
        Assert.Equal(result, engine.RNG.Value);
        if (kind == 0)
            Assert.Empty(engine.Entities.OfType<Item>());
        else
        {
            var item = Assert.Single(engine.Entities.OfType<Item>());
            Assert.Equal(kind == 3 ? typeof(SmallAmmoRecover) : typeof(BigAmmoRecover), item.GetType());
            Assert.Equal(0x1518 + occupied * 48, item.CameraEventSlotAddress);
            Assert.Equal(start.RoundToFloor() + (0, 64) + fractions, item.Origin);
        }
    }

    [Fact]
    public void SoleSolarWithoutAChargeDoesNotMoveOrReleaseTheFirstChip()
    {
        var body = BeginSolarDefeat(false, charging: false);
        RunSolarVisit(body);
        var chip = Assert.Single(engine.Entities.OfType<X2EnemyDebris>(), c => c.NativeSlotAddress == 0x1838);
        var start = chip.Origin;
        RunSolarVisit(body);
        Assert.Equal(start.X + 2, chip.Origin.X);
        Assert.Equal(start.Y - 6 + FixedSingle.FromSubpixels(176), chip.Origin.Y);
        RunSolarVisit(body);
        Assert.Equal(start.X + 4, chip.Origin.X);
        for (int visit = 3; visit <= 64; visit++)
            RunSolarVisit(body);
        Assert.True(body.MarkedToRemove);
        Assert.False(chip.MarkedToRemove);
        Assert.Equal(0xF893, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SoleSolarRechecksTheSlotOnEachTransferAndOnRelease(bool occupiedAtRelease)
    {
        var body = BeginSolarDefeat(true);
        RunSolarVisit(body);
        for (int n = 1; n < 63; n++)
            RunSolarVisit(body);
        var chip = Assert.Single(engine.Entities.OfType<X2EnemyDebris>(), c => c.NativeSlotAddress == 0x1838);
        chip.Kill();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.False(pool.TryGetOwner(0x1838, out _));
        X2EnemyFactories.EnsureDispatcher(engine).SpawnExplosion((9, 10));
        var replacement = Assert.Single(engine.Entities.OfType<X2EnemyExplosion>(), e => !e.MarkedToRemove);
        Assert.Equal(0x1838, replacement.NativeSlotAddress);
        CompleteSpawns();
        var fractions = replacement.Origin - replacement.Origin.RoundToFloor();
        RunSolarVisit(body);
        Assert.Equal(body.Origin.RoundToFloor() + fractions, replacement.Origin);
        if (!occupiedAtRelease)
            replacement.Kill();
        var last = replacement.Origin;
        RunSolarVisit(body);
        Assert.True(replacement.MarkedToRemove);
        Assert.False(pool.TryGetOwner(0x1838, out _));
        Assert.Equal(last, replacement.Origin);
        Assert.Equal(0xF893, engine.RNG.Value);
    }

    [Fact]
    public void SoleSolarRestoresTheChargeAddressAndDescentAcrossASnapshot()
    {
        var body = BeginSolarDefeat(false);
        RunSolarVisit(body);
        for (int n = 0; n < 23; n++)
            RunSolarVisit(body);
        var chip = Assert.Single(engine.Entities.OfType<X2EnemyDebris>(), c => c.NativeSlotAddress == 0x1838);
        var origin = chip.Origin;
        var state = chip.OriginalState;
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
        {
            writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }
        using var copy = new MemoryStream(saved.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        Assert.Equal(copy.Length, copy.Position);
        var restored = Assert.Single(engine.Entities.OfType<SoleSolar>());
        var linked = Assert.Single(engine.Entities.OfType<X2EnemyDebris>(), c => c.NativeSlotAddress == 0x1838);
        Assert.Equal(origin, linked.Origin);
        Assert.Equal(state, linked.OriginalState);
        for (int n = 24; n <= 63; n++)
        {
            RunSolarVisit(restored);
            Assert.False(restored.MarkedToRemove);
            Assert.False(linked.MarkedToRemove);
            Assert.Equal(restored.Origin.X + 2, linked.Origin.X);
        }
        RunSolarVisit(restored);
        Assert.True(restored.MarkedToRemove && linked.MarkedToRemove);
        Assert.Equal(0xF893, engine.RNG.Value);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void SoleSolarDefersOnlyLethalBusterContacts(bool seeker, bool charged)
    {
        PrepareMovieInventory(OriginalGame.X2);
        engine.PlayerBuster = BusterProfile.X2;
        PrepareBusterSheet();
        var body = SpawnSolarWithLinks();
        PrepareSlidameDestruction();
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        body.HomingBurst = seeker;
        for (int n = 1; n <= 153; n++)
            RunSolarVisit(body);
        var owner = engine.Player;
        var shot = charged ? engine.ShootCharged(owner, body.Origin).Target
            : engine.ShootSemiCharged(owner, body.Origin).Target;
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        if (charged)
        {
            var full = Assert.IsType<X2StoredBuster>(shot);
            full.Hit(body);
            Assert.Equal((FixedSingle)8, body.Health);
            full.CheckTouchingEntities = false;
            typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
        }
        // $00:CEAB advances the buster ahead of the enemy bank. The two
        // links still run their late visit after lethal damage to the body.
        typeof(BaseEngine).GetProperty(nameof(engine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        if (charged)
            StepSoleSolar(shot, 1);
        engine.RNG.UpdateSeed(0x0D37);
        shot.Hit(body);
        Assert.Equal(charged, body.Broke);
        Assert.Equal((FixedSingle)(charged ? 0 : 3), body.Health);
        Assert.False(body.MarkedToRemove);
        StepSoleSolar(body, 1);
        engine.AdvanceAfterCameraControllers(false);
        var links = engine.Entities.OfType<SoleSolarLink>().Where(c => c.Visible && !c.MarkedToRemove).ToArray();
        Assert.Equal(2, links.Length);
        Assert.Equal(35, Assert.Single(links, c => c.ReleasedQueue == 4).CurrentAnimation.CurrentFrame);
        Assert.Equal(39, Assert.Single(links, c => c.ReleasedQueue == 0).CurrentAnimation.CurrentFrame);
        Assert.Equal(charged, !body.Visible);
        var stem = Assert.Single(links, c => c.ReleasedQueue == 4);
        var anchor = stem.Origin;
        Assert.Equal(0x0D37, engine.RNG.Value);
        RunSolarVisit(body);
        Assert.Equal(charged, !body.Visible);
        Assert.Empty(engine.Entities.OfType<X2EnemyDebris>());
        RunSolarVisit(body);
        Assert.Equal(charged ? 5 : 0, engine.Entities.OfType<X2EnemyDebris>().Count());
        Assert.Equal(charged ? 0xFD9B : 0x0D37, engine.RNG.Value);
        if (charged)
        {
            Assert.Equal(anchor, stem.Origin);
            RunSolarVisit(body);
            Assert.Equal(anchor + (0, 1), stem.Origin);
        }
    }
}
