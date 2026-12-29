using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidS38JunkMotionTests
{
    [Fact]
    public void SecondEncounterMatchesTheCapturedLinkedChassis()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        var rows = File.ReadLines(Path.Combine(root, "pararoid-s38-second-junk.csv")).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        var map = File.ReadAllLines(Path.Combine(root, "pararoid-s38-second-junk-maps.txt"))
            .Select(Convert.FromHexString).ToArray();
        var chassis = new PararoidS38JunkMotion((FixedSingle.FromSubpixels(1032320), FixedSingle.FromSubpixels(520304)));
        Assert.True(rows.Length > 1000);
        foreach (var row in rows)
        {
            for (int update = 0; update < row[14]; update++)
                chassis.Advance(row[2], 1792, (byte) row[1], () => (ushort) row[12], point =>
            {
                int col = (point.X.Floor() - 3808) >> 4;
                int line = (point.Y.Floor() - 1776) >> 4;
                return (CollisionData) map[line][col];
            }, () => true, gravity: row[13]);
            int[] actual =
            [
                row[0], row[1], row[2], Raw(chassis.Origin.X), Raw(chassis.Origin.Y),
                Raw(chassis.Velocity.X), unchecked((ushort)-Raw(chassis.Velocity.Y)), chassis.NativeState,
                chassis.NativeAction, chassis.NativeStep, chassis.Pose, chassis.Facing == Direction.RIGHT ? 1 : 0, row[12], row[13], row[14]
            ];
            if (chassis.NativeState < 6 || chassis.NativeAction == 0)
                row[9] = 0;
            Assert.True(row.SequenceEqual(actual),
                $"Frame {row[0]} expected [{string.Join(", ", row)}], actual [{string.Join(", ", actual)}]");
        }
    }

    [Fact]
    public void MorphMothTraceMatchesTheChassisMotionAndSoundGates()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        var rows = File.ReadLines(Path.Combine(root, "pararoid-s38-junk.csv")).Skip(1)
            .Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(1336, rows.Length);
        var map = File.ReadAllLines(Path.Combine(root, "pararoid-s38-junk-maps.txt"))
            .Select(Convert.FromHexString).ToArray();
        var chassis = new PararoidS38JunkMotion((3022, 444));
        foreach (var row in rows)
        {
            int frame = row[0];
            byte cue = chassis.Advance(row[2], 256, (byte) row[1], () => (ushort) row[12], point =>
            {
                int col = (point.X.Floor() - 2784) >> 4;
                int line = (point.Y.Floor() - 240) >> 4;
                return (CollisionData) map[line][col];
            }, () => throw new InvalidOperationException("Unexpected projectile in the passive trace."));
            int[] actual =
            [
                frame, row[1], row[2], Raw(chassis.Origin.X), Raw(chassis.Origin.Y),
                Raw(chassis.Velocity.X), -Raw(chassis.Velocity.Y), chassis.NativeState, chassis.NativeAction,
                chassis.NativeStep, chassis.Pose, chassis.Facing == Direction.RIGHT ? 1 : 0, row[12], cue
            ];
            if (chassis.NativeState < 6 || chassis.NativeAction == 0)
                row[9] = 0; // The byte holds the shake direction until the first action selection.
            Assert.True(row.SequenceEqual(actual),
                $"Frame {frame} expected [{string.Join(", ", row)}], actual [{string.Join(", ", actual)}]");
        }
    }

    [Theory]
    [InlineData(823, 14, 1)]
    [InlineData(816, 4, 122)]
    [InlineData(820, 6, 138)]
    public void DestructionWaitsForTheActiveActionThenShedsEachPartSeparately(ushort draw, int action, int gate)
    {
        // test_x2_pararoid_release.py stages a single lethal shot on the
        // first update after the original opener draw, not on selection.
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Enemies");
        var map = File.ReadAllLines(Path.Combine(root, "pararoid-s38-junk-maps.txt"))
            .Select(Convert.FromHexString).ToArray();
        var chassis = new PararoidS38JunkMotion((3022, 444));
        int draws = 0;
        void Step(int playerX, byte tick) => chassis.Advance(playerX, 256, tick, () =>
        {
            draws++;
            return draw;
        }, point => (CollisionData) map[(point.Y.Floor() - 240) >> 4][(point.X.Floor() - 2784) >> 4],
            () => throw new InvalidOperationException("Unexpected projectile during release."));

        foreach (string line in File.ReadLines(Path.Combine(root, "pararoid-s38-junk.csv")).Skip(1))
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            Step(row[2], (byte) row[1]);
            if (chassis.Fighting)
                break;
        }
        Assert.Equal((774144, 104064), (Raw(chassis.Origin.X), Raw(chassis.Origin.Y)));
        Step(2890, 190);
        Assert.Equal(action, chassis.NativeAction);
        Step(2890, 191);
        chassis.RequestRelease();
        Assert.False(chassis.Dismantling);
        int origin = 0;
        for (int turn = 1; turn <= gate + 259; turn++)
        {
            Step(2890, unchecked((byte) (191 + turn)));
            int age = turn - gate;
            Assert.Equal(age >= 0, chassis.Dismantling);
            if (age < 0)
                continue;
            if (age == 0)
            {
                origin = Raw(chassis.Origin.Y);
                var expected = action switch { 4 => (3001, 160), 6 => (2914, 232), _ => (3024, 128) };
                Assert.Equal(expected, (chassis.Origin.X.Floor(), origin - 406 * 256));
            }
            Assert.Equal(age, chassis.ReleaseAge);
            Assert.Equal(origin + 128 * System.Math.Clamp(age - 90, 0, 168), Raw(chassis.Origin.Y));
            Assert.Equal(age == 130, chassis.ReleaseBody);
            Assert.Equal(age == 259, chassis.Retired);
        }
        Assert.Equal(action == 6 ? 2 : 1, draws);
    }

    [Theory]
    [InlineData(0, 406, 33)]
    [InlineData(2, 406, 33)]
    [InlineData(4, 406, 33)]
    [InlineData(6, 398, 34)]
    [InlineData(8, 398, 34)]
    public void ReleasedPartsFlashAndFallUntilTheWideCameraCutoff(byte subtype, int start, int expiry)
    {
        var part = new PararoidS38ComponentMotion(subtype, (3024, start));
        for (int visit = 1; visit <= expiry; visit++)
        {
            bool occupied = part.AdvanceFall((2816, 256), (byte)visit, out bool visible);
            int y = start * 256 + 32 * visit * (visit + 1);
            Assert.Equal((3024 * 256, y), (Raw(part.Origin.X), Raw(part.Origin.Y)));
            Assert.Equal(64 * visit, Raw(part.FallSpeed));
            Assert.Equal(visit < expiry, occupied);
            Assert.Equal((visit & 1) == 0 && (y >> 8) < 496, visible);
        }
        // A different camera changes retirement without changing gravity.
        var corner = new PararoidS38ComponentMotion(subtype, (3024, start));
        Assert.True(corner.AdvanceFall((2705, 256), 0, out bool submitted));
        Assert.False(submitted);
        Assert.False(corner.AdvanceFall((2704, 256), 1, out _));
    }

    private static int Raw(FixedSingle value)
    {
        return value.RawValue >> (FixedSingle.FIXED_BITS_COUNT - 8);
    }

    [Theory]
    [InlineData(true, 60, 0x13)]
    [InlineData(false, 1, 0)]
    public void ShootingOnlySoundsAndWaitsWhenAProjectileSlotIsAvailable(bool available, int delay, int expectedCue)
    {
        var chassis = new PararoidS38JunkMotion((180, 100));
        int attempts = 0;
        byte Step() => chassis.Advance(106, 0, 0, () => 3, _ => CollisionData.NONE, () =>
        {
            attempts++;
            return available;
        });
        for (int i = 0; i < 200 && !chassis.Fighting; i++)
            Step();
        Assert.True(chassis.Fighting);
        Assert.Equal(0, Step());
        Assert.Equal(12, chassis.NativeAction);
        Assert.Equal(expectedCue, Step());
        Assert.Equal(1, attempts);
        Assert.Equal(2, chassis.NativeStep);
        for (int i = 0; i < delay - 1; i++)
            Assert.Equal(0, Step());
        Assert.Equal(2, chassis.NativeStep);
        Assert.Equal(0, Step());
        Assert.Equal(4, chassis.NativeStep);
        Assert.Equal(0, Step());
        Assert.Equal(2, chassis.NativeAction);
        Assert.Equal(1, attempts);
    }
}

public sealed partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void OldRobotScrapHasItsOwnSmallSpriteAndBouncesAfterTouchingSolidTerrain()
    {
        Prepare(typeof(PararoidS38));
        Floor();
        var actions = Get<Dictionary<string, XSharp.Engine.Graphics.PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(X2ActorDispatcher), typeof(PararoidS38Scrap),
                                    typeof(SnesObjectPoolController) })
            actions[type.AssemblyQualifiedName!] = new(type)
            {
                Called = true
            };
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        engine.World.ForegroundLayout.AddMap((112, 96), CollisionData.SOLID);
        Assert.True(dispatcher.SpawnPararoidScrap((108, 100), Direction.RIGHT));
        CompleteSpawns();
        var shot = engine.Entities.OfType<PararoidS38Scrap>().Single();
        Assert.InRange(shot.CurrentAnimation.CurrentFrame, 54, 61);
        Assert.Equal((FixedSingle) 8, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 3.5, shot.Velocity.X);
        for (int i = 0; i < 3; i++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.Equal((FixedSingle) (-1.75), shot.Velocity.X);
        Assert.Equal((FixedSingle) 0, shot.ContactDamage);
    }
}
