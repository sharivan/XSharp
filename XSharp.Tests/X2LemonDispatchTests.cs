using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static IEnumerable<int[]> ReadX2LemonRows(string fixture) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", fixture)).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray());

    private void DispatchX2Lemon(Entity shot)
    {
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
    }

    [Fact]
    public void X2LemonDispatchMatchesOriginalNormalAndDashFlightThroughTheProductionFactory()
    {
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        Assert.True(engine.TrySelectWeapon(null!));
        var slots = engine.X2WeaponPool().Pool;
        var rows = ReadX2LemonRows("buster-flight-gap.csv").Where(row => row[3] is 0 or 6);
        int count = 0;
        foreach (var flight in rows.GroupBy(row => row[0]))
        {
            // Supply just the launch point and the original camera. Keep the
            // observed flight in the test map by translating both together.
            var launch = flight.First();
            Vector Position(int[] row) => new(FixedSingle.FromSubpixels(row[6]) - launch[17],
                FixedSingle.FromSubpixels(row[7]) - launch[18]);
            var muzzle = Position(launch);
            Assert.True(slots.TryAllocate(1000, out _));
            slots.Release(1000, muzzle);
            player.SetFiringPose(PlayerState.STAND, launch[5] == 0 ? Direction.LEFT : Direction.RIGHT, 0);
            player.shots++;
            var shot = Assert.IsType<BusterLemon>(engine.ShootLemon(player, muzzle, launch[3] == 6).Target);
            shot.NotifySpawn();
            shot.PostSpawn();
            shot.CheckTouchingEntities = false;
            foreach (var row in flight)
            {
                // Camera.LeftTop clamps translated negative scroll to the map.
                // Set the actual viewport offset directly for leftward travel.
                var scroll = new Vector(row[17] - launch[17], row[18] - launch[18]);
                engine.Camera.SetOrigin(scroll + (128, 128), clamp: false);
                Assert.Equal(scroll, engine.Camera.LeftTop);
                DispatchX2Lemon(shot);
                Assert.False(shot.MarkedToRemove, $"Early cull on flight {launch[0]} at {row[1]}");
                Assert.Equal(Position(row), shot.Origin);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), 0), shot.Velocity);
                count++;
            }
            shot.Kill();
            Assert.Equal(0, player.shots);
        }
        Assert.Equal(225, count);
    }

    private sealed class X2LemonReceiver : Enemy
    {
        public Box Bounds { get; init; }
        protected override Box GetHitbox() => Bounds;
        public override bool PlayNativeDamageSound(Sprite attacker, FixedSingle damage) => true;
    }

    [Theory]
    [InlineData(1052, 4, 2, 5803.5, -4.5)]
    [InlineData(1331, 0, 1, 5807.75, -4.25)]
    public void X2LemonDispatchReachesTheHeadAndBodyOnTheRecordedContactVisit(
        int launchFrame, int fallAge, int contactVisit, double contactX, double speed)
    {
        // X2 USA Gap Jumps, $0D98 head and $0D58 body. Coordinates, health
        // and terminal $10D8 flight samples from x2-enemy-component-source.json.
        var launch = ReadX2LemonRows("buster-placement-gap.csv").Single(row => row[0] == launchFrame);
        var flight = ReadX2LemonRows("buster-flight-gap.csv").Where(row => row[0] == launchFrame).ToArray();
        Assert.Equal(contactVisit, flight.Length);
        int left = flight[0][17];
        var player = PrepareX2Launch(BaseEngine.SpeedBurnerWeaponId);
        Assert.True(engine.TrySelectWeapon(null!));
        var slots = engine.X2WeaponPool().Pool;
        Assert.True(slots.TryAllocate(1000, out _));
        slots.Release(1000, (FixedSingle.FromSubpixels(launch[7]), FixedSingle.FromSubpixels(launch[8])));
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
        actions[typeof(X2LemonImpact).AssemblyQualifiedName!] = new(typeof(X2LemonImpact)) { Called = true };
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        var originalSpark = ReadX2LemonRows("buster-impact-sparks-gap.csv")
            .Single(row => row[1] == launchFrame + contactVisit + 1);
        Assert.True(effects.TryAllocate(1000, out _));
        effects.Release(1000, (FixedSingle.FromSubpixels(originalSpark[3]), FixedSingle.FromSubpixels(originalSpark[4])));
        var receiver = new X2LemonReceiver
        {
            Bounds = fallAge != 0
                ? new Box((5799.9453125 - left, 93.3828125), (-3, -16), (3, 16))
                : new Box((5783.48046875 - left, 115.88671875), (-20, -13), (20, 13)),
            Health = fallAge != 0 ? 3 : 2
        };
        player.SetFiringPose(fallAge != 0 ? PlayerState.FALL : PlayerState.JUMP, Direction.LEFT, 0);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(Player).GetField("x1FallGunAge", flags)!.SetValue(player, (byte)fallAge);
        Assert.Equal((byte)launch[3], player.CaptureX2GunPose());
        player.ShootLemon();
        var shot = Assert.Single(engine.Entities.OfType<BusterLemon>());
        typeof(Player).GetField("armMotionIntegrated", flags)!.SetValue(player, true);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player,
            new Vector(FixedSingle.FromSubpixels(launch[5]) - left, FixedSingle.FromSubpixels(launch[6])));
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.CheckTouchingEntities = false;
        foreach (var row in flight)
        {
            DispatchX2Lemon(shot);
            Assert.False(shot.CanHit(receiver));
            Assert.Equal(FixedSingle.FromSubpixels(row[6]) - left, shot.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(row[7]), shot.Origin.Y);
        }
        DispatchX2Lemon(shot);
        Assert.Equal(new Vector(contactX - left, launch[8] / 256.0), shot.Origin);
        Assert.Equal(new Vector(speed, 0), shot.Velocity);
        Assert.True(shot.CanHit(receiver));
        var lastPosition = shot.Origin;
        shot.NotifyHit(receiver, shot.Damage);
        Assert.False(shot.CanHit(receiver));
        Assert.Equal(lastPosition, shot.Origin);
        Assert.Equal(6, shot.X2OriginalState!.Value.Routine);
        Assert.Empty(engine.Entities.OfType<X2LemonImpact>());
        Assert.True(slots.TryGetOwnedSlot(shot.Index, out _));
        DispatchX2Lemon(shot);
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(0, player.shots);
        Assert.True(slots.TryAllocate(1001, out var reused));
        Assert.Equal(lastPosition, reused.ApplyFractions(lastPosition.RoundToFloor()));

        var spark = Assert.Single(engine.Entities.OfType<X2LemonImpact>());
        spark.NotifySpawn();
        spark.PostSpawn();
        Assert.Equal(originalSpark[5], spark.SourceShot);
        Assert.True(effects.TryGetOwnedSlot(spark.Index, out var sparkSlot));
        Assert.Equal(200 + (sparkSlot.Address - 0x1818) / 32, spark.ControllerPriority);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(originalSpark[3]) - left,
            FixedSingle.FromSubpixels(originalSpark[4])), spark.Origin);
        foreach (var row in ReadX2LemonRows("buster-impact-sparks-gap.csv").Where(row => row[0] == originalSpark[0]))
        {
            Assert.False(spark.MarkedToRemove);
            Assert.Equal(row[6], spark.OriginalAnimation.Remaining);
            Assert.Equal(row[7], spark.OriginalAnimation.Flags);
            Assert.Equal(row[8], spark.OriginalAnimation.Frame);
            Assert.Equal(row[9], spark.OriginalAnimation.Address);
            DispatchX2Lemon(spark);
        }
        Assert.True(spark.MarkedToRemove);
        Assert.Equal(40, effects.FreeCount);
    }
}
