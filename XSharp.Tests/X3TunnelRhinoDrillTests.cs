using XSharp.Math.Fixed;
using Xunit;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using static XSharp.Bosses.X3.TunnelRhinoControl;

namespace XSharp.Tests;

public sealed class X3TunnelRhinoDrillTests
{
    private static Drill Spawn(DrillKind kind, int number, bool right)
    {
        var drill = new Drill(kind, number, (128.5, 128.25), right);
        Assert.Equal(DrillEffect.None, drill.Tick());
        Assert.False(drill.Initialized);
        Assert.Equal(new Vector(128, 128), drill.Origin);
        Assert.Equal(DrillEffect.None, drill.Tick());
        Assert.True(drill.Initialized);
        return drill;
    }

    private static Vector Subpixels(int x, int y) => (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));

    [Theory]
    [InlineData(1, false, -40, -8, -512, 0)]
    [InlineData(1, true, 40, -8, 512, 0)]
    [InlineData(2, true, 14, -24, 361, -361)]
    [InlineData(3, true, -18, -24, -361, -361)]
    public void SpreadClearsDiagonalFacingAndCorrectsBeforeWeaponChecks(int number, bool right, int x, int y, int vx, int vy)
    {
        var drill = Spawn(DrillKind.Spread, number, right);
        Assert.Equal(right && number == 1, drill.FacingRight);
        Assert.Equal(new Vector(128 + x, 128 + y), drill.Origin);
        Assert.Equal(Subpixels(vx, vy), drill.Velocity);
        Assert.Equal((16, 4, 13), (drill.Health, drill.ContactDamage, drill.Receiver));
        var attempted = drill.Origin + drill.Velocity;
        int calls = 0;
        drill.Tick(new DrillInput
        {
            ProbeTerrain = current =>
            {
                Assert.Equal(0, calls++);
                Assert.Equal(attempted, current.Origin);
                return new Terrain(false, false, (0, 2), true);
            },
            ResolveHit = current =>
            {
                Assert.Equal(1, calls++);
                Assert.Equal(attempted + (0, 2), current.Origin);
                Assert.Equal(Subpixels(vx >> 2, -((-vy) >> 2)), current.Velocity);
                return false;
            }
        });
        Assert.Equal(2, calls);
        for (int age = 2; age <= 18; age++)
        {
            Assert.Equal(11 + number, drill.Selector);
            Assert.Equal(age % 9, drill.SelectorAge);
            Assert.Equal(26 + 3 * (number - 1) + age % 9 / 3, drill.Pose);
            drill.Tick();
        }
    }

    [Theory]
    [InlineData(1, true, 1, 16, 96)]
    [InlineData(2, false, -1, 16, 96)]
    [InlineData(3, false, 0, 0, 160)]
    public void LineKeepsVerticalRegisterWhileWaitingThenRestartsScriptAndAccelerates(
        int number, bool right, int dy, int steps, int delay)
    {
        var drill = Spawn(DrillKind.Line, number, right);
        int sign = right ? 1 : -1;
        Assert.Equal((18, 4, 13), (drill.Health, drill.ContactDamage, drill.Receiver));
        for (int i = 0; i < steps + delay; i++)
        {
            Assert.Equal(15, drill.Selector);
            Assert.Equal(35 + (i + 1) % 6 / 3, drill.Pose);
            Assert.Equal(new Vector(0, dy), drill.Velocity);
            Assert.Equal(new Vector(128 + sign * 46, 120 + dy * System.Math.Min(i, steps)), drill.Origin);
            if (i == 8 || i == steps + 8)
                drill = BossSnapshot.Restore(drill);
            drill.Tick(new DrillInput { ProbeTerrain = _ => throw new InvalidOperationException() });
        }

        Assert.Equal(Vector.NULL_VECTOR, drill.Velocity);
        Assert.Equal((12, 1, 26), (drill.Selector, drill.SelectorAge, drill.Pose));
        for (int i = 1; i <= 17; i++)
        {
            drill.Tick();
            Assert.Equal(Subpixels(sign * 64 * System.Math.Min(i, 16), 0), drill.Velocity);
        }
        drill.Tick(new DrillInput { Wall = true });
        Assert.Equal(Subpixels(right ? 80 : -176, 0), drill.Velocity);
        Assert.Equal(DrillEffect.Pulse, drill.Tick());
        Assert.True(drill.PulseRequested);
    }

    [Fact]
    public void EmbeddedPulsePrecedesDestructionAndReleaseCannotRepeatAcrossSave()
    {
        var drill = Spawn(DrillKind.Spread, 3, false);
        drill.Tick(new DrillInput { Terrain = true });
        Assert.False(drill.PulseRequested);
        Assert.Equal(DrillEffect.Pulse, drill.Tick());
        for (int i = 1; i < 32; i++)
        {
            if (i == 19)
                drill = BossSnapshot.Restore(drill);
            Assert.Equal(DrillEffect.None, drill.Tick());
            Assert.False(drill.PulseRequested);
        }
        var previous = drill.Origin;
        var effect = drill.Tick(new DrillInput
        {
            ResolveHit = current =>
            {
                Assert.True(current.PulseRequested);
                Assert.Equal(previous + Subpixels(-91, -90), current.Origin);
                return true;
            }
        });
        Assert.Equal(DrillEffect.Release, effect);
        Assert.True(drill.PulseRequested);
        Assert.True(drill.Removed);
        drill = BossSnapshot.Restore(drill);
        Assert.Equal(DrillEffect.None, drill.Tick());
        Assert.False(drill.PulseRequested);
    }

    [Theory]
    [InlineData(false, DrillEffect.Release)]
    [InlineData(true, DrillEffect.Retire)]
    public void OffscreenAndDefeatSkipPulseButOnlyOffscreenReleasesCount(bool defeat, DrillEffect expected)
    {
        var drill = Spawn(DrillKind.Spread, 1, true);
        drill.Tick(new DrillInput { Wall = true });
        var before = drill.Origin;
        Assert.Equal(expected, drill.Tick(new DrillInput { OwnerDefeated = defeat, Offscreen = true }));
        Assert.Equal(defeat ? before : before + Subpixels(128, 0), drill.Origin);
        Assert.False(drill.PulseRequested);
        Assert.Equal(DrillEffect.None, drill.Tick());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void CarryUsesCorrectedPositionAndGroundTakesPrecedenceOverWall(bool grounded)
    {
        var drill = Spawn(DrillKind.Carry, 0, false);
        Assert.Equal(0, drill.ContactDamage);
        var effect = drill.Tick(new DrillInput
        {
            ProbeTerrain = current =>
            {
                Assert.Equal(new Vector(127, 124.25), current.Origin);
                return new Terrain(grounded, true, (1, 2));
            },
            ResolveHit = _ => throw new InvalidOperationException()
        });
        Assert.Equal(new Vector(128, 126.25), drill.Origin);
        Assert.Equal(grounded ? DrillEffect.Retire : DrillEffect.MovePlayer, effect);
        Assert.Equal(Subpixels(grounded ? -256 : 0, -960), drill.Velocity);
        if (grounded)
            return;
        drill = BossSnapshot.Restore(drill);
        Assert.Equal(DrillEffect.MovePlayer, drill.Tick());
        Assert.Equal(new Vector(128, 122.75), drill.Origin);
        Assert.Equal(DrillEffect.Retire, drill.Tick(new DrillInput { Ground = true }));
    }
}
