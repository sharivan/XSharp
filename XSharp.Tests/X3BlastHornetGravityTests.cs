using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Transition = XSharp.Bosses.X3.BlastHornetGravityControl.Transition;

namespace XSharp.Tests;

public sealed class X3BlastHornetGravityTests
{
    private static readonly Vector Position = new(8080.25, 2188.5);
    private static readonly Vector Speed = new(-1.5, -2.25);

    private static Vector? NoProbe(Vector _) => throw new InvalidOperationException("Unexpected floor probe.");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyTheOrdinaryReceiverAcceptsTheFirstBinding(bool charged)
    {
        var gravity = new BlastHornetGravityControl();
        Assert.False(gravity.TryBind(1, charged));
        Assert.False(gravity.Active);
        Assert.True(gravity.TryBind(0x12, charged));
        Assert.False(gravity.TryBind(0x12, !charged));

        var first = gravity.Advance(Position, Speed, 32, 0, true, NoProbe);
        Assert.True(first.StartPose);
        Assert.False(first.TickAnimation);
        Assert.Equal(Position, first.Position);
        Assert.Equal(Speed, first.Velocity);
        Assert.Equal(charged ? 0 : 119, gravity.FlashTicks);
        Assert.Equal(charged ? 0 : 0x21, (int)first.Cue);
    }

    [Fact]
    public void OrdinaryFieldPulsesFourTimesThenWaitsForRelease()
    {
        var gravity = new BlastHornetGravityControl();
        Assert.True(gravity.TryBind(0x12, false));
        Vector position = Position;
        int health = 32;
        for (int tick = 1; tick <= 179; tick++)
        {
            var result = gravity.Advance(position, Speed, health, tick, true, NoProbe);
            Assert.Equal(Transition.Hold, result.Transition);
            Assert.False(result.TickAnimation);
            Assert.Equal(tick == 1, result.StartPose);
            Assert.Equal(System.Math.Max(0, 120 - tick), gravity.FlashTicks);
            bool pulse = tick is 22 or 54 or 86 or 118;
            Assert.Equal(tick == 1 || pulse ? 0x21 : 0, (int)result.Cue);
            Assert.Equal(health - (pulse ? 1 : 0), result.Health);
            Assert.False(gravity.TryBind(0x12, false));
            health = result.Health;
            position = result.Position;
        }
        Assert.Equal(28, health);
        var ending = gravity.Advance(position, Speed, health, 180, false, NoProbe);
        Assert.Equal(Transition.Hold, ending.Transition);
        Assert.Equal(position, ending.Position);
        var resumed = gravity.Advance(position, Speed, health, 181, false, NoProbe);
        Assert.Equal(Transition.Resume, resumed.Transition);
        Assert.Equal(120, gravity.FlashTicks);
        Assert.Equal(28, resumed.Health);
        Assert.Equal(Speed, resumed.Velocity);
        Assert.False(gravity.Active);
        Assert.True(gravity.TryBind(0x12, true));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ALastPulseCanDefeatBeforeTheExpiredFieldReleases(bool named)
    {
        var gravity = new BlastHornetGravityControl();
        gravity.TryBind(0x12, false);
        for (int i = 1; i < 22; i++)
            gravity.Advance(Position, Speed, 1, i, true, NoProbe);

        var restored = BossSnapshot.Restore(gravity, named);
        var result = restored.Advance(Position, Speed, 1, 22, false, NoProbe);
        Assert.Equal(gravity.Advance(Position, Speed, 1, 22, false, NoProbe), result);
        Assert.Equal(Transition.Defeat, result.Transition);
        Assert.Equal(0, result.Health);
        Assert.Equal(0x21, (int)result.Cue);
        Assert.True(result.TickAnimation);
        Assert.False(restored.Active);
    }

    [Theory]
    [InlineData(6, 0, Transition.Defeat)]
    [InlineData(7, 1, Transition.Resume)]
    [InlineData(32, 26, Transition.Resume)]
    public void ChargedReleaseRetainsHorizontalSpeedAndDamagesOnlyAtCorrectedFloor(
        int health, int remaining, Transition transition)
    {
        var gravity = new BlastHornetGravityControl();
        gravity.TryBind(0x12, true);
        gravity.Advance(Position, Speed, health, 0, true, NoProbe);
        Vector position = Position;
        foreach (int clock in new[] { 1, 2, 3, 4 })
        {
            var shake = gravity.Advance(position, Speed, health, clock, true, NoProbe);
            Assert.Equal(position + (clock < 3 ? -1 : 1, 0), shake.Position);
            Assert.Equal(health, shake.Health);
            Assert.Equal(0, gravity.FlashTicks);
            position = shake.Position;
        }
        // The global bit clears while the charged source still occupies its slot.
        var last = gravity.Advance(position, Speed, health, 5, true, NoProbe, chargedFlag: false);
        Assert.Equal(119, gravity.FlashTicks);
        Assert.Equal(0x21, (int)last.Cue);
        Assert.Equal(Position - (1, 0), last.Position);
        var release = gravity.Advance(last.Position, Speed, health, 6, false, NoProbe);
        Assert.Equal(Transition.Hold, release.Transition);
        Assert.Equal(last.Position, release.Position);
        Assert.Equal(118, gravity.FlashTicks);

        var falling = gravity.Advance(release.Position, Speed, health, 7, false, _ => null);
        Assert.Equal(release.Position + (0, 8), falling.Position);
        Assert.Equal(new Vector(-1.5, 8), falling.Velocity);
        Assert.True(falling.TickAnimation);
        Assert.Equal(health, falling.Health);
        Assert.True(gravity.Active);

        var restored = BossSnapshot.Restore(gravity);
        Vector? Land(Vector point)
        {
            Assert.Equal(release.Position + (0, 16), point);
            return point - (0, 5);
        }
        var hit = restored.Advance(falling.Position, falling.Velocity, health, 8, false, Land);
        Assert.Equal(gravity.Advance(falling.Position, falling.Velocity, health, 8, false, Land), hit);
        Assert.Equal(transition, hit.Transition);
        Assert.Equal(remaining, hit.Health);
        Assert.Equal(new Vector(8079.25, 2199.5), hit.Position);
        Assert.Equal(remaining == 0 ? 0 : 0x21, (int)hit.Cue);
        Assert.False(restored.Active);
    }
}
