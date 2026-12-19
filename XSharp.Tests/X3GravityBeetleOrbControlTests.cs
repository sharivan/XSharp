using XSharp.Math.Fixed.Geometry;
using Orb = XSharp.Bosses.X3.GravityBeetleOrbControl;
using Xunit;

namespace XSharp.Tests;

public sealed class X3GravityBeetleOrbControlTests
{
    private static readonly Vector Camera = new(6656, 256);
    private static readonly Vector Center = new(6784, 366);

    private static Orb.Contact Clear(Vector proposed, Vector velocity, int radius) => new(proposed);

    private static Orb.Contact Unexpected(Vector proposed, Vector velocity, int radius) =>
        throw new System.InvalidOperationException("Unexpected terrain probe.");

    [Fact]
    public void InitializationDoesNotMoveAndTheSmallScriptLoopsInTwelveUpdates()
    {
        var orb = new Orb(Center, (-3, 0), false);
        Assert.Equal(Center, orb.Origin);
        Assert.Equal((2, 2, 2, 4), (orb.Health, orb.Receiver, orb.ContactDamage, orb.Radius));
        Assert.False(orb.Visible || orb.Retiring || orb.Retired);
        int[] frames = [0, 0, 1, 1, 0, 0, 2, 2, 0, 0, 3, 3];
        foreach (int expected in frames)
        {
            Assert.Equal(expected, orb.Frame);
            orb.Advance(Camera, Clear);
            Assert.True(orb.Visible);
            Assert.Equal(0, orb.Cue);
        }
        Assert.Equal(Center + (-36, 0), orb.Origin);
        Assert.Equal((0, 0), (orb.Frame, orb.AnimationAge));
    }

    [Fact]
    public void CorrectionUsesTheIncomingRadiusAndASecondBounceWaitsFourWholeUpdates()
    {
        var orb = new Orb(Center, (-3, 0), false);
        orb.Advance(Camera, (proposed, velocity, radius) =>
        {
            Assert.Equal(Center + (-3, 0), proposed);
            Assert.Equal(new Vector(-3, 0), velocity);
            Assert.Equal(4, radius);
            return new(Center + (-2, 0), 2);
        });
        Assert.Equal(Center + (-2, 0), orb.Origin);
        Assert.Equal(new Vector(3, -3), orb.Velocity);
        Assert.False(orb.FacingRight);
        Assert.Equal((1, 4, 8, 4, 4), (orb.Bounces, orb.Cooldown, orb.Radius, orb.ContactDamage, orb.Frame));
        Assert.Equal(0x70, orb.Cue);
        for (int i = 1; i <= 4; i++)
        {
            orb.Advance(Camera, Unexpected);
            Assert.Equal(Center + (-2 + 3 * i, -3 * i), orb.Origin);
            Assert.Equal(4 - i, orb.Cooldown);
            Assert.Equal(0, orb.Cue);
        }
        orb.Advance(Camera, (proposed, velocity, radius) =>
        {
            Assert.Equal(Center + (13, -15), proposed);
            Assert.Equal(new Vector(3, -3), velocity);
            Assert.Equal(8, radius);
            return new(Center + (12, -14), 1 | 8);
        });
        Assert.Equal(Center + (12, -14), orb.Origin);
        Assert.Equal(new Vector(3, 3), orb.Velocity);
        Assert.Equal((2, 12, 8, 8, 1), (orb.Bounces, orb.Radius, orb.ContactDamage, orb.Frame, orb.AnimationAge));
        Assert.Equal((2, 2), (orb.Health, orb.Receiver));
        Assert.Equal(0x70, orb.Cue);
    }

    [Theory]
    [InlineData(false, -3)]
    [InlineData(true, 3)]
    public void VerticalReleaseAddsHorizontalMotionFromTheInheritedFacing(bool right, int dx)
    {
        var orb = new Orb(Center, (0, -3), right);
        orb.Advance(Camera, (at, _, _) => new(at, 8));
        Assert.Equal(Center + (0, -3), orb.Origin);
        Assert.Equal(new Vector(dx, 3), orb.Velocity);
        for (int i = 0; i < 4; i++)
            orb.Advance(Camera, Unexpected);
        orb.Advance(Camera, (at, _, _) => new(at, 4));
        Assert.Equal(new Vector(dx, -3), orb.Velocity);
    }

    [Fact]
    public void FifthBounceDisablesProbesWithoutRestartingTheLargeScript()
    {
        var orb = new Orb(Center, (3, 0), true);
        int[] frames = [4, 8, 10, 11, 8];
        for (int hit = 0; hit < frames.Length; hit++)
        {
            if (hit > 0)
                for (int skip = 0; skip < 4; skip++)
                    orb.Advance(Camera, Unexpected);
            orb.Advance(Camera, (at, velocity, _) => new(at, velocity.X > 0 ? 1 : 2));
            Assert.Equal(hit + 1, orb.Bounces);
            Assert.Equal(frames[hit], orb.Frame);
            Assert.Equal(0x70, orb.Cue);
        }
        var last = orb.Origin;
        for (int i = 0; i < 10; i++)
            orb.Advance(Camera, Unexpected);
        Assert.Equal(last + (-30, -30), orb.Origin);
        Assert.Equal((5, 4, 12, 8), (orb.Bounces, orb.Cooldown, orb.Radius, orb.ContactDamage));
        Assert.False(orb.Retiring);
        Assert.Equal(0, orb.Cue);
    }

    [Theory]
    [InlineData(-32, -32, true)]
    [InlineData(287, 255, true)]
    [InlineData(-33, 0, false)]
    [InlineData(288, 0, false)]
    [InlineData(0, -33, false)]
    [InlineData(0, 256, false)]
    public void OnlyVisibleDefeatExplodesOnTheFollowingDispatch(int x, int y, bool visible)
    {
        var orb = new Orb(Camera + (x - 3, y), (3, 0), true);
        orb.Advance(Camera, Clear, parentDefeated: true);
        Assert.Equal(Camera + (x, y), orb.Origin);
        Assert.Equal(visible, orb.Visible);
        Assert.True(orb.Retiring && !orb.Retired && !orb.Explode);
        var resumed = BossSnapshot.Restore(orb);
        resumed.Advance(Camera, Unexpected);
        Assert.Equal(visible, resumed.Explode);
        Assert.True(resumed.Retired && !resumed.Visible && !resumed.Retiring);
        Assert.Equal(0, resumed.ContactDamage);
        resumed.Advance(Camera, Unexpected, parentDefeated: true);
        Assert.False(resumed.Explode);
    }

    [Fact]
    public void LeavingTheCameraWithoutDefeatQueuesSilentRemoval()
    {
        var orb = new Orb(Camera + (284, 60), (3, 0), true);
        orb.Advance(Camera, Clear);
        Assert.True(orb.Visible && !orb.Retiring);
        orb.Advance(Camera, Clear);
        Assert.True(orb.Retiring && !orb.Visible);
        orb.Advance(Camera, Unexpected, parentDefeated: true);
        Assert.True(orb.Retired && !orb.Explode);
    }

    [Fact]
    public void MidCooldownSnapshotPreservesMotionAndTheRemainingBounces()
    {
        static object Observe(Orb o) => new
        {
            o.Origin, o.Velocity, o.FacingRight, o.Bounces, o.Cooldown, o.Selector, o.Frame,
            o.AnimationAge, o.Cue, o.Radius, o.ContactDamage, o.Visible, o.Retiring, o.Retired, o.Explode
        };
        static Orb.Contact Probe(Vector at, Vector speed, int radius) => new(at, speed.Y > 0 ? 4 : 8);

        var orb = new Orb(Center, (0, -3), false);
        for (int i = 0; i < 3; i++)
            orb.Advance(Camera, Probe);
        Assert.Equal((1, 2), (orb.Bounces, orb.Cooldown));
        var resumed = BossSnapshot.Restore(orb);
        for (int i = 0; i < 24; i++)
        {
            orb.Advance(Camera, Probe);
            resumed.Advance(Camera, Probe);
            Assert.Equal(Observe(orb), Observe(resumed));
        }
        Assert.Equal(5, resumed.Bounces);
    }
}
