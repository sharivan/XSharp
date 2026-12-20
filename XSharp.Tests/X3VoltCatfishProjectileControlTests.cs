using XSharp.Bosses.X3;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Child = XSharp.Bosses.X3.VoltCatfishProjectileControl;
using Kind = XSharp.Bosses.X3.VoltCatfishProjectile;
using Signal = XSharp.Bosses.X3.VoltCatfishSignal;
using Xunit;

namespace XSharp.Tests;

public class X3VoltCatfishProjectileControlTests
{
    private static CollisionData Empty(int x, int y) => default;
    private static CollisionData Wall(int x, int y) => x >= 112 ? (CollisionData)0x33 : default;

    private static Child Spawn(Kind kind, int index = 0) =>
        new(kind, index, new Vector(64, 152), true, () => throw new InvalidOperationException());

    [Fact]
    public void SingleTurnsUpAtWallAndRetiresOnCeilingWithStoredXSpeed()
    {
        var body = new VoltCatfishControl();
        var shot = Spawn(Kind.Single);
        Assert.Equal(new Vector(88, 168), shot.Origin);
        Assert.Equal(2, shot.Pose);
        for (int i = 0; i < 6; i++)
            Assert.Equal(Signal.None, shot.Advance(default, body, Wall));
        Assert.Equal(Child.Phase.Rising, shot.State);
        Assert.Equal(new Vector(105, 168), shot.Origin);
        Assert.Equal(new Vector(3, -3), shot.Velocity);
        Assert.Equal(5, shot.Pose);
        shot.Advance(default, body, (_, y) => y < 160 ? (CollisionData)0x33 : default);
        Assert.Equal(new Vector(105, 166), shot.Origin);
        Assert.True(shot.Retiring);
        shot.Advance(default, body, Empty);
        Assert.True(shot.Retired);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(2, -1)]
    public void VolleyLevelsAfterFortyTicksAndSecondWaveReportsTwoSeparateSignals(int index, int dy)
    {
        var shot = Spawn(Kind.SecondVolley, index);
        var body = new VoltCatfishControl();
        for (int i = 0; i < 39; i++) shot.Advance(default, body, Empty);
        Assert.Equal(new Vector(3, dy), shot.Velocity);
        shot.Advance(default, body, Empty);
        Assert.Equal(new Vector(208, 128 + 40 * dy), shot.Origin);
        Assert.Equal(new Vector(3, 0), shot.Velocity);
        Assert.Equal(Signal.First, shot.Advance(default, body, (x, _) => x >= 216 ? (CollisionData)0x33 : default));
        Assert.Equal(Child.Phase.AtWall, shot.State);
        Assert.Equal(Signal.Second, shot.Advance(default, body, Empty));
        Assert.True(shot.Retiring);
        Assert.Equal(Signal.None, shot.Advance(default, body, Empty));
    }

    [Fact]
    public void FirstVolleyWaitsForPullThenDelaysTenTicksBeforeReturningAndReleasingFinisher()
    {
        var room = new VoltCatfishInput(default, 64) { RandomBit = true, FreeProjectileSlots = 1 };
        var body = new VoltCatfishControl();
        for (int i = 0; i < 400 && body.Projectile != Kind.FirstVolley; i++)
            body.Step(room with { FloorY = body.Velocity.Y >= 0 && body.Origin.Y.Floor() >= 151 ? 152 : null });
        Assert.Equal(Kind.FirstVolley, body.Projectile);
        var shot = new Child(body.Projectile, body.ProjectileIndex(0), body.Origin, body.FacingRight, () => 0);
        Signal signal = Signal.None;
        for (int i = 0; i < 20 && signal == Signal.None; i++)
            signal = shot.Advance(default, body, Wall);
        Assert.Equal(Signal.First, signal);
        body.Step(room with { Signals = signal });
        for (int i = 0; i < 32 && body.Phase != VoltCatfishPhase.WaitForPull; i++)
        {
            body.Step(room);
            Assert.Equal(Signal.None, shot.Advance(default, body, Empty));
        }
        Assert.Equal(Child.Phase.AtWall, shot.State);
        body.Step(room with { Signals = Signal.Second });
        shot.Advance(default, body, Empty);
        Assert.Equal(2, shot.Script);
        Assert.Equal(10, shot.Timer);
        Assert.Equal(-3, shot.Velocity.X.Floor());
        var wall = shot.Origin;
        shot = BossSnapshot.Restore(shot);
        for (int i = 0; i < 10; i++) shot.Advance(default, body, Empty);
        Assert.Equal(wall, shot.Origin);
        Assert.Equal(Signal.None, shot.Advance(default, body, Empty));
        Assert.Equal(wall + (-3, 1), shot.Origin);
        for (int i = 0; i < 20 && !shot.Retiring; i++)
            signal = shot.Advance(default, body, Empty);
        Assert.Equal(Signal.Finish, signal);
        Assert.InRange((shot.Origin.X - body.Origin.X).Floor(), 5, 7);
        body.Step(room with { Signals = signal });
        Assert.Equal(Kind.Finisher, body.Projectile);
        var bolt = Spawn(Kind.Finisher, 1);
        Assert.Equal(new Vector(72, 136), bolt.Origin);
        while (body.AnimationAge < 12)
        {
            bolt.Advance(default, body, Empty);
            body.Step(room);
        }
        Assert.Equal(4, bolt.Script);
        bolt.Advance(default, body, Empty);
        Assert.Equal(5, bolt.Script);
        Assert.Equal(new Vector(0, -3), bolt.Velocity);
        bolt.Advance(default, body, Empty);
        Assert.Equal(new Vector(72, 133), bolt.Origin);
    }

    [Fact]
    public void PulseReadsThreeLowBytesAndRunsBothAnimationPasses()
    {
        var draws = new Queue<int>([0xF8, 64, 128]);
        var shot = new Child(Kind.Pulse, 0, new Vector(128, 152), false, draws.Dequeue);
        Assert.Empty(draws);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-1216), FixedSingle.FromSubpixels(-1152)), shot.Velocity);
        int contacts = 0;
        var body = new VoltCatfishControl();
        shot.Advance(default, body, Empty, _ => contacts++);
        Assert.Equal(new Vector(-4.75, -4.25), shot.Velocity);
        Assert.Equal(new Vector(123.25, 123.75), shot.Origin);
        Assert.Equal(35, shot.Pose);
        Assert.Equal(1, contacts);
        shot.Advance(default, body, Empty, _ => contacts++);
        Assert.Equal(3, contacts);
        Assert.Equal(37, shot.Pose);
    }

    [Theory]
    [InlineData(0, 88)]
    [InlineData(1, 168)]
    public void ChargeColumnsFollowOwnerAndUseTheirOwnWeaponHealth(int index, int x)
    {
        var body = new VoltCatfishControl(new Vector(128, 148));
        var shot = Spawn(Kind.ChargePair, index);
        for (int i = 0; i < 10; i++) shot.Advance(default, body, Empty);
        Assert.Equal(new Vector(x, 148), shot.Origin);
        Assert.Equal(30, shot.Pose);
        Assert.Equal(8, shot.Script);
        shot.Advance(default, body, Empty, weapon: _ => 16);
        Assert.Equal(9, shot.Script);
        Assert.Equal(31, shot.Pose);
        Assert.Equal(16, shot.Health);
        shot.Advance(default, body, Empty, weapon: _ => 16);
        Assert.True(shot.Retiring);
    }
}
