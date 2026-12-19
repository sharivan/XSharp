using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Bee = XSharp.Bosses.X3.BlastHornetBeeControl;
using Phase = XSharp.Bosses.X3.BlastHornetBeeControl.Phase;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BlastHornetBeeControlTests
{
    private static readonly Vector Parent = new(8100, 2150);
    private static readonly Vector Player = new(7980, 2190);

    private static void Step(Bee bee, bool locked = true, bool expired = false, bool visible = true) =>
        bee.Advance(Parent, Player, Box.EMPTY_BOX, expired, locked, wasVisible: visible);

    private static Bee Launch(bool right = false, bool locked = true)
    {
        var bee = new Bee(Parent, right);
        for (int i = 0; i < 3; i++)
            Step(bee, locked, !locked);
        Assert.Equal((Phase.Emerging, 3, 8), (bee.State, bee.Selector, bee.Frame));
        Step(bee, locked, !locked);
        Assert.Equal((Phase.Orbit, 4, 7), (bee.State, bee.Selector, bee.Frame));
        Step(bee, locked, !locked);
        Assert.Equal((Phase.Launched, 20, 300), (bee.State, bee.Timer, bee.LifeRemaining));
        return bee;
    }

    private static Bee Homing()
    {
        var bee = Launch();
        for (int i = 0; i < 20; i++)
            Step(bee);
        Assert.Equal((Phase.Homing, 4, 300), (bee.State, bee.Timer, bee.LifeRemaining));
        return bee;
    }

    [Theory]
    [InlineData(false, -26, 17, 49)]
    [InlineData(true, 17, 19, 81)]
    public void FirstOrbitReplacesSpawnAndWrapsWithTheMovingParent(bool right, int dx, int dy, int index)
    {
        var bee = new Bee(new Vector(8100.75, 2150.25), right);
        Assert.Equal(Parent + (dx, dy), bee.Origin);
        Assert.Equal((index, 3, 15), (bee.OrbitIndex, bee.Selector, bee.Frame));
        Assert.Equal((6, 3, 2), (bee.Health, bee.Receiver, bee.ContactDamage));
        var copy = BossSnapshot.Restore(bee);
        var x = new int[128];
        var y = new int[128];
        for (int tick = 1; tick <= 128; tick++)
        {
            var body = Parent + (tick, -tick);
            bee.Advance(body, Player, Box.EMPTY_BOX, false, false);
            copy.Advance(body, Player, Box.EMPTY_BOX, false, false);
            int sampled = (index + tick - 1) & 127;
            x[sampled] = (bee.Origin.X - body.X).Floor();
            y[sampled] = (bee.Origin.Y - body.Y).Floor();
            Assert.Equal(bee.OrbitIndex is >= 32 and < 96, bee.FacingRight);
            Assert.Equal((bee.Origin, bee.OrbitIndex, bee.FacingRight, bee.Frame),
                (copy.Origin, copy.OrbitIndex, copy.FacingRight, copy.Frame));
        }
        for (int i = 0; i < 128; i++)
        {
            Assert.Equal(x[(66 - i) & 127], x[i]);
            Assert.Equal(x[(i + 32) & 127], y[i]);
        }
        Assert.Equal((-2, -34, -5, 27), (x[0], x[33], x[64], x[97]));
        Assert.Equal((Phase.Orbit, index), (bee.State, bee.OrbitIndex));
        Assert.Equal(Parent + (128 + dx, -128 + dy), bee.Origin);
    }

    [Theory]
    [InlineData(false, -20, 22, 11, 409, 307)]
    [InlineData(true, 22, 13, 3, 307, -409)]
    public void ReleaseSamplesTheIncrementedYIndex(bool right, int dx, int dy, int angle, int vx, int vy)
    {
        var bee = Launch(right);
        Assert.Equal(Parent + (dx, dy), bee.Origin);
        Assert.Equal(angle, bee.Angle);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(vy)), bee.Velocity);
    }

    [Fact]
    public void ExpiryLaunchesButOnlyLockedUpdatesCountTowardHoming()
    {
        var bee = Launch(locked: false);
        var start = bee.Origin;
        for (int i = 0; i < 32; i++)
            Step(bee, locked: false, expired: true);
        Assert.NotEqual(start, bee.Origin);
        Assert.Equal((Phase.Launched, 20, 300), (bee.State, bee.Timer, bee.LifeRemaining));
        for (int i = 0; i < 19; i++)
            Step(bee, expired: true);
        Assert.Equal((Phase.Launched, 1), (bee.State, bee.Timer));
        Step(bee, expired: true);
        Assert.Equal((Phase.Homing, 4), (bee.State, bee.Timer));
    }

    [Theory]
    [InlineData(80, 60, 11, 20)]
    [InlineData(-80, -60, 12, 4)]
    [InlineData(0, -100, 10, 4)]
    public void SteeringUsesTheMovedPositionAndTurnsOneStepOrWaits(int dx, int dy, int angle, int timer)
    {
        var bee = Homing();
        for (int i = 0; i < 3; i++)
            Step(bee);
        var copy = BossSnapshot.Restore(bee);
        Vector next = bee.Origin + bee.Velocity;
        foreach (var b in new[] { bee, copy })
        {
            b.Advance(Parent, next.RoundToFloor() + (dx, dy), Box.EMPTY_BOX, false, true);
            Assert.Equal(next, b.Origin);
            Assert.Equal((angle, timer, 296), (b.Angle, b.Timer, b.LifeRemaining));
        }
        for (int i = 0; i < 64; i++)
        {
            Step(bee);
            Step(copy);
            Assert.Equal((bee.Origin, bee.Velocity, bee.Angle, bee.FacingRight, bee.Timer, bee.LifeRemaining, bee.Frame),
                (copy.Origin, copy.Velocity, copy.Angle, copy.FacingRight, copy.Timer, copy.LifeRemaining, copy.Frame));
        }
    }

    [Fact]
    public void ContactAtInclusiveEdgePrecedesVisibilityAndBothMarkersPrecedeReturn()
    {
        var bee = Homing();
        var at = bee.Origin;
        var edge = new Box(at.X.Floor() + 6, at.Y.Floor() - 1, 2, 2);
        bee.Advance(Parent, Player, edge, false, true, wasVisible: false);
        Assert.Equal((Phase.Contact, 5, 15, 300), (bee.State, bee.Selector, bee.Frame, bee.LifeRemaining));
        for (int i = 0; i < 10; i++)
            Step(bee);
        Assert.Equal((5, 15, 2), (bee.Selector, bee.Frame, bee.Remaining));
        Step(bee);
        Assert.Equal((6, 17), (bee.Selector, bee.Frame));
        for (int i = 0; i < 33; i++)
            Step(bee);
        Assert.Equal((6, 24, 2), (bee.Selector, bee.Frame, bee.Remaining));
        Assert.Equal(at, bee.Origin);
        Step(bee);
        Assert.True(bee.Retiring);
        Assert.False(bee.Returned);
        var copy = BossSnapshot.Restore(bee);
        Step(copy);
        Assert.True(copy.Retired && copy.Returned);
        Step(copy);
        Assert.True(copy.Retired && !copy.Returned);
    }

    [Fact]
    public void TimeoutStopsForOneDispatchThenLeavesUntilOffscreen()
    {
        var bee = Homing();
        for (int i = 0; i < 299; i++)
            Step(bee);
        Assert.Equal((Phase.Homing, 1), (bee.State, bee.LifeRemaining));
        var at = bee.Origin;
        Step(bee);
        Assert.Equal((Phase.Leaving, at), (bee.State, bee.Origin));
        Step(bee, visible: false);
        Assert.True(bee.Retiring);
        Assert.Equal(at + bee.Velocity, bee.Origin);
        Step(bee);
        Assert.True(bee.Returned);
    }

    [Fact]
    public void UnlockedFlightRetiresBeforeMotionOnVisibilityLoss()
    {
        var bee = Launch(locked: false);
        var at = bee.Origin;
        Step(bee, locked: false, expired: true, visible: false);
        Assert.True(bee.Retiring);
        Assert.Equal(at, bee.Origin);
        Step(bee);
        Assert.True(bee.Retired && bee.Returned);
    }

    [Theory]
    [InlineData(1, 5, 2)]
    [InlineData(6, 0, 0)]
    public void PositiveWeaponResultRetiresEvenOnSurvival(int damage, int hp, int contact)
    {
        var bee = Launch();
        bee.Hit(0);
        Assert.False(bee.Retiring);
        bee.Hit(damage);
        Assert.True(bee.Retiring);
        Assert.Equal((hp, contact), (bee.Health, bee.ContactDamage));
        Step(bee);
        Assert.True(bee.Retired && bee.Returned);
        Assert.Equal(0, bee.ContactDamage);
    }

    [Fact]
    public void DefeatDoesNotReturnABeeToTheDeadParent()
    {
        var bee = Homing();
        bee.Advance(Parent, Player, Box.EMPTY_BOX, false, true, parentDefeated: true);
        Assert.True(bee.Retired && !bee.Returned);
        Assert.Equal(0, bee.ContactDamage);
    }
}
