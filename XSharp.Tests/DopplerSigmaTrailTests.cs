using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private NativeX3Buster PrepareX3TrailEmitter()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        PrepareX3BusterTrail();
        var owner = Target();
        NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = owner,
            WeaponId = (byte)3,
            Origin = new Vector(1852.25, 2635.5)
        });
        shot.Direction = Direction.RIGHT;
        Assert.True(engine.X3WeaponPool().TryReserveUntilDeath(shot, out _));
        return shot;
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 39)]
    [InlineData(0, 40)]
    [InlineData(0, 255)]
    [InlineData(16, 40)]
    [InlineData(39, 40)]
    [InlineData(40, 40)]
    public void X3BusterTrailSharesTheLastSmallSlotAndItsFractionalPosition(int occupied, int fraction)
    {
        var shot = PrepareX3TrailEmitter();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < occupied; i++) Assert.True(pool.TryAllocate(5000 + i, out _));
        if (occupied < 40)
        {
            Assert.True(pool.TryAllocate(5100, out _));
            pool.WriteRetainedByte(5100, 0x12, 8);
            pool.Release(5100, (fraction / 256.0, 173 / 256.0));
        }
        int advances = 0;
        engine.RNG.Advanced += (_, _) => advances++;
        var reference = engine.EmitX3BusterTrail(shot, 0, false, shot.Origin);
        if (occupied == 40)
        {
            Assert.Null(reference);
            Assert.Empty(engine.Entities.OfType<X3BusterTrailEffect>());
            Assert.Equal(0, advances);
            return;
        }

        X3BusterTrailEffect trail = reference;
        engine.CompleteGameplaySpawns();
        Assert.Equal(1, advances);
        Assert.Equal(1841 * 256 + 216 + fraction, trail.Origin.X.RawValue >> 8);
        Assert.Equal(2621 * 256 + 173, trail.Origin.Y.RawValue >> 8);
        Assert.Equal(0x1818 + 32 * occupied, trail.CameraEventSlotAddress);
        Assert.Equal((byte?)2, trail.ReleasedQueue);
        Assert.Equal(2, pool.ReadRetainedByte(trail.Index, 0x12));
        Assert.Equal(0x10D8, pool.ReadRetainedWord(trail.Index, 0x0C));
        Assert.Equal(occupied < 39, pool.HasFree);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3BusterTrailHonorsItsOwnLimitEvenWithFreeMixedSlots(bool compound)
    {
        var shot = PrepareX3TrailEmitter();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        int advances = 0;
        engine.RNG.Advanced += (_, _) => advances++;
        for (byte i = 0; i < 16; i++)
        {
            var trail = engine.EmitX3BusterTrail(shot, i, compound, shot.Origin).Target;
            engine.CompleteGameplaySpawns();
            Assert.Equal(0x1818 + 32 * i, trail.CameraEventSlotAddress);
            Assert.Equal((byte?)2, trail.ReleasedQueue);
            Assert.Equal(i + 1, advances);
        }
        Assert.True(pool.HasFree);
        Assert.Null(engine.EmitX3BusterTrail(shot, 16, compound, shot.Origin));
        Assert.Equal(16, advances);

        var prior = Assert.Single(engine.Entities.OfType<X3BusterTrailEffect>(), e => e.Ordinal == 7);
        var inherited = prior.Origin - prior.Origin.RoundToFloor();
        prior.Kill();
        Assert.True(pool.IsVacant(7));
        Assert.Equal(0, prior.CameraEventSlotAddress);
        var next = engine.EmitX3BusterTrail(shot, 17, compound, shot.Origin).Target;
        Assert.Equal(0x18F8, next.CameraEventSlotAddress);
        Assert.Equal(shot.Origin.RoundToFloor() + inherited, next.Origin);
        engine.CompleteGameplaySpawns();
        Assert.Equal(17, advances);
        Assert.True(next.Priority > engine.Entities.OfType<X3BusterTrailEffect>().Single(e => e.Ordinal == 8).Priority);
    }
}

public sealed partial class DopplerSigmaLayerTests
{
    // The shortened entry preserves the first two palette animations. The
    // full route has two more ($33/4E and $33/4D) and Cap's stale fractions.
    private static void RestoreLiftSlots(BaseEngine game)
    {
        PreviousSlot(game, 4, 0, 0);
        var weapons = game.X3WeaponPool().Pool;
        Assert.True(weapons.TryAllocate(5000, out var gun));
        Assert.Equal(0x10D8, gun.Address);
        weapons.Release(5000, (0.5, 0));
        var small = SnesObjectPoolController.GetOrCreate(game, 0x1818, 32, 40).Pool;
        Assert.True(small.IsActive(0) && small.IsActive(1));
        Assert.True(small.TryAllocateAt(5000, 2, out _));
        Assert.True(small.TryAllocateAt(5001, 3, out _));
        (int X, int Y)[] fractions = [(32, 88), (128, 88), (160, 208), (64, 64), (224, 64), (224, 128), (64, 192), (128, 0)];
        for (int i = 0; i < fractions.Length; i++)
        {
            Assert.True(small.TryAllocateAt(5010, 4 + i, out _));
            small.Release(5010, (fractions[i].X / 256.0, fractions[i].Y / 256.0));
        }
    }

    [FinalRoom]
    [InlineData(false)]
    [InlineData(true)]
    public void LiftContactSubmitsEightTrailsAndReusesTheImpactSlot(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var body = CapturedFight(stage, 3);
        if (slots) RestoreLiftSlots(game);
        for (int t = 1; t <= 219; t++)
        {
            if (t == 190) body.Health = 1;
            stage.Tick(WallRoute(t, 20));
            if (t < 185) continue;
            var trails = game.Entities.OfType<X3BusterTrailEffect>().Where(e => e.Alive && !e.MarkedToRemove).OrderBy(e => e.Ordinal).ToArray();
            int start = t == 219 ? 1 : 0;
            int count = System.Math.Clamp((t - 185) / 4, 0, 8) - start;
            Assert.Equal(Enumerable.Range(start, count).Select(i => (byte)i), trails.Select(e => e.Ordinal));
            if (t == 219) continue;
            var buster = Assert.Single(game.Entities.OfType<NativeX3Buster>(), e => e.Alive && !e.MarkedToRemove && e.WeaponId == 3);
            Assert.Equal((byte?)0, buster.ReleasedQueue);
            Assert.True(game.Player.Priority < buster.Priority);
            Assert.Equal((1852 + 8 * System.Math.Max(0, t-189)) * 256 + (slots ? 128 : 0), Raw(buster.Origin).X);
            foreach (var trail in trails)
            {
                Assert.Equal((byte?)2, trail.ReleasedQueue);
                Assert.True(game.Player.Priority < trail.Priority && trail.Priority < buster.Priority);
                ushort address = trail.Ordinal switch
                {
                    0 => 0x1898,
                    7 => 0x18B8,
                    _ => (ushort)(0x18B8 + 32 * trail.Ordinal)
                };
                Assert.Equal(slots ? address : 0, trail.CameraEventSlotAddress);
            }
            if (t is >= 191 and <= 212)
            {
                var impact = Assert.Single(game.Entities.OfType<X3SmallExplosionEffect>(), e => e.Alive && !e.MarkedToRemove);
                Assert.Equal(slots ? 0x18B8 : 0, impact.CameraEventSlotAddress);
                Assert.True(trails.All(e => e.Priority < impact.Priority) && impact.Priority < buster.Priority);
            }
            if (t == 189)
                Assert.Equal((1841 * 256 + (slots ? 248 : 216), 2621 * 256 + (slots ? 88 : 0)), Raw(trails[0].Origin));
            if (t == 193)
                Assert.Equal((1873 * 256 + (slots ? 376 : 216), 2641 * 256 + (slots ? 208 : 0)), Raw(trails[1].Origin));
            if (t == 217 && slots)
            {
                Assert.Equal((2066 * 256 + 88, 2635 * 256 + 88), Raw(trails[7].Origin));
                Assert.Equal(new byte[] { 0, 7, 1, 2, 3, 4, 5, 6 }, trails.OrderByDescending(e => e.Priority).Select(e => e.Ordinal));
            }
        }
    }
}
