using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using Xunit;
using static XSharp.Bosses.X3.GravityBeetleControl;

namespace XSharp.Tests;

public class X3GravityBeetleControlTests
{
    private static readonly Input Left = new(Player: new Vector(16, 152));

    private static void Advance(GravityBeetleControl boss, int ticks)
    {
        for (int i = 0; i < ticks; i++)
            boss.Tick(Left);
    }

    private static GravityBeetleControl Enter()
    {
        var boss = new GravityBeetleControl(new Vector(192, 152)) { RandomSeed = 1 };
        boss.Tick(Left with { PlayerGrounded = true });
        return boss;
    }

    [Fact]
    public void EntryFacesBeforeRepositioningAndChecksTheFloorStrictlyBelowTheCameraThreshold()
    {
        var boss = new GravityBeetleControl(new Vector(8, 152));
        boss.Tick(Left);
        boss.Tick(Left with { PlayerGrounded = true, EntryBlocked = true });
        Assert.Equal(Phase.Waiting, boss.State);
        boss.Tick(Left with { PlayerGrounded = true, Camera = new Vector(256, 32) });
        Assert.True(boss.FacingRight);
        Assert.Equal(new Vector(464, 0), boss.Origin);
        Assert.Equal(new Vector(0, 3), boss.Velocity);
        Assert.Equal(4, boss.Script);

        Advance(boss, 7);
        Assert.Equal(Phase.EntryDelay, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Descending, boss.State);
        Assert.Equal(new Vector(464, 0), boss.Origin);
        Advance(boss, 60);
        var floor = Left with { Camera = new Vector(256, 31), Grounded = true };
        boss.Tick(floor);
        Assert.Equal(183, boss.Origin.Y.Floor());
        Assert.Equal(Phase.Descending, boss.State);
        boss.Tick(floor with { ResolvedOrigin = new Vector(464, 184) });
        Assert.Equal(Phase.EntryLanding, boss.State);
        Assert.Equal(new Vector(464, 184), boss.Origin);
        Assert.Equal(new Vector(0, 3), boss.Velocity);
        Advance(boss, 20);
        Assert.Equal(4, boss.Script);
        Advance(boss, 1);
        Assert.Equal(13, boss.Script);
        Assert.Equal(15, boss.FrameTicks);
        Assert.Equal(0, boss.Pose);
    }

    [Fact]
    public void HealthFillWaitsForTheLastPoseAndChecksFullHealthOnTheNextPulse()
    {
        var boss = Enter();
        Advance(boss, 8 + 61);
        boss.Tick(Left with { Grounded = true });
        Advance(boss, 20 + 87);
        Assert.False(boss.EndMarker);
        Advance(boss, 1);
        Assert.True(boss.EndMarker);
        Assert.Equal(Phase.EntrancePose, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Filling, boss.State);
        Assert.False(boss.Tick(Left).HealthPulse);
        Assert.True(boss.Tick(Left).HealthPulse);
        Assert.Equal(1, boss.Health);
        Advance(boss, 61);
        Assert.Equal(31, boss.Health);
        Assert.True(boss.Tick(Left).HealthPulse);
        Assert.Equal(32, boss.Health);
        Assert.False(boss.Tick(Left).ReleasePlayer);
        Assert.True(boss.Tick(Left).ReleasePlayer);
        Assert.Equal(Phase.Ready, boss.State);
        Assert.Equal(1, boss.LandingChecks);
    }

    private static GravityBeetleControl Fight()
    {
        var boss = Enter();
        Advance(boss, 8 + 61);
        boss.Tick(Left with { Grounded = true, ResolvedOrigin = new Vector(208, 152) });
        Advance(boss, 20 + 88 + 1 + 66);
        Assert.Equal(Phase.Ready, boss.State);
        return boss;
    }

    [Fact]
    public void JumpAppliesGravityOnTakeoffThenChangesItOnlyAfterVerticalReversal()
    {
        var boss = Fight();
        Advance(boss, 31);
        Assert.Equal(new Vector(208, 152), boss.Origin);
        Assert.Equal(new Vector(-1, -4), boss.Velocity);
        Assert.False(boss.EndMarker);
        Advance(boss, 1);
        Assert.True(boss.EndMarker);
        Assert.Equal(Phase.Crouching, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Jumping, boss.State);
        Assert.Equal(6, boss.Pose);
        Assert.Equal(new Vector(-1, FixedSingle.FromSubpixels(-960)), boss.Velocity);
        Assert.Equal(new Vector(208, 152) + boss.Velocity, boss.Origin);
        Advance(boss, 15);
        Assert.Equal(new Vector(192, 122), boss.Origin);
        Assert.Equal(3, boss.Script);
        Assert.Equal(new Vector(-1, 0), boss.Velocity);
        boss.Tick(Left with { Wall = true });
        Assert.Equal(4, boss.Script);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), boss.Velocity);
        Advance(boss, 1);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(96)), boss.Velocity);
    }

    private static GravityBeetleControl Decide(ushort seed, int x = 128, int health = 32, bool right = false)
    {
        var boss = Fight();
        boss.Tick(Left with { Hit = health < 32 ? new ResolvedHit(1, 32 - health) : null });
        Advance(boss, 48);
        boss.Tick(Left with { Grounded = true, ResolvedOrigin = new Vector(x, 152) });
        Assert.Equal(Phase.Landing, boss.State);
        Advance(boss, 17);
        Assert.True(boss.EndMarker);
        boss.RandomSeed = seed;
        boss.Tick(Left with { Player = new Vector(x + (right ? 40 : -40), 152) });
        return boss;
    }

    [Fact]
    public void PlayerWaitCountsOnlyTheTerminalPoseThenRechecksReadiness()
    {
        var boss = Fight();
        boss.Tick(Left with { PlayerDelaysJump = true });
        Advance(boss, 87);
        Assert.True(boss.EndMarker);
        Advance(boss, 29);
        Assert.Equal(Phase.PlayerWait, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Ready, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Crouching, boss.State);
    }

    [Fact]
    public void LandingChecksRepeatOnlyTheDecisionAndUpdateTheSharedSeed()
    {
        var boss = Enter();
        boss.RandomSeed = 86;
        Advance(boss, 8 + 61);
        boss.Tick(Left with { Grounded = true });
        Advance(boss, 20 + 88 + 1 + 66);
        Assert.Equal(0x0157, (int) boss.RandomSeed);
        Assert.Equal(3, boss.LandingChecks);
        Advance(boss, 49);
        boss.Tick(Left with { Grounded = true, ResolvedOrigin = new Vector(128, 152) });
        Advance(boss, 19);
        Assert.Equal(Phase.Landing, boss.State);
        Assert.Equal(0, boss.Script);
        Assert.Equal(1, boss.LandingChecks);
        Assert.Equal(0x0157, (int) boss.RandomSeed);
        Advance(boss, 1);
        Assert.Equal(Phase.SingleThrow, boss.State);
        Assert.Equal(0x0D68, (int) boss.RandomSeed);
        Advance(boss, 72);
        var shot = boss.Tick(Left).Shot!.Value;
        Assert.Equal(ShotKind.Horizontal, shot.Kind);
        Assert.True(shot.Allocated);
        Assert.Equal(15, boss.Pose);
        for (int i = 74; i <= 139; i++)
            Assert.Null(boss.Tick(Left).Shot);
        Assert.Equal(Phase.Ready, boss.State);
    }

    [Theory]
    [InlineData(79, 15, Phase.SingleThrow)]
    [InlineData(80, 15, Phase.GravityField)]
    [InlineData(175, 15, Phase.GravityField)]
    [InlineData(176, 15, Phase.SingleThrow)]
    [InlineData(336, 15, Phase.GravityField)]
    [InlineData(128, 16, Phase.SingleThrow)]
    public void FieldDecisionChecksLowByteAndStrictHealthThreshold(int x, int health, Phase expected)
    {
        var boss = Decide(2, x, health);
        Assert.Equal(expected, boss.State);
        Assert.Equal(5, boss.Script); // The new attack starts on the next dispatch.
    }

    [Theory]
    [InlineData(false, -1)]
    [InlineData(true, 1)]
    public void TwoThrowsUseSeparateMarkerEdgesAndConsumeAFailedAllocation(bool right, int sign)
    {
        var boss = Decide(1, right: right);
        Assert.Equal(Phase.DoubleThrow, boss.State);
        Advance(boss, 71);
        Assert.False(boss.ReleaseMarker);
        Assert.Null(boss.Tick(Left).Shot);
        Assert.True(boss.ReleaseMarker);
        var shot = boss.Tick(Left with { ProjectilePoolFull = true }).Shot!.Value;
        Assert.False(shot.Allocated);
        Assert.Equal(ShotKind.Horizontal, shot.Kind);
        Assert.Equal(new Vector(128 + sign * 18, 141), shot.Origin);
        Assert.Equal(new Vector(sign * 3, 0), shot.Velocity);
        for (int i = 74; i <= 151; i++)
            Assert.Null(boss.Tick(Left).Shot);
        Assert.True(boss.ReleaseMarker);
        shot = boss.Tick(Left).Shot!.Value;
        Assert.True(shot.Allocated);
        Assert.Equal(ShotKind.Vertical, shot.Kind);
        Assert.Equal(new Vector(128 - sign * 14, 133), shot.Origin);
        Assert.Equal(new Vector(0, -3), shot.Velocity);
        Advance(boss, 53);
        Assert.True(boss.EndMarker);
        Advance(boss, 1);
        Assert.Equal(Phase.Ready, boss.State);
    }

    [Fact]
    public void FieldLatchSurvivesAllocationFailureAndStrengthensTheNextJump()
    {
        var boss = Decide(1, health: 15);
        Advance(boss, 66);
        Assert.True(boss.ReleaseMarker);
        var field = boss.Tick(Left with { ProjectilePoolFull = true }).Shot!.Value;
        Assert.Equal(ShotKind.Field, field.Kind);
        Assert.False(field.Allocated);
        Assert.Equal(new Vector(128, 120), field.Origin);
        Assert.Equal(new Vector(0, -2), field.Velocity);
        Assert.True(boss.FieldActive);
        Advance(boss, 66);
        Assert.Equal(Phase.Ready, boss.State);
        Advance(boss, 1);
        Assert.Equal(new Vector(-1, -6), boss.Velocity);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void DashPrioritizesTheWallAndWaitsForPaletteCompletion(bool wall)
    {
        var boss = Decide(0, health: 15);
        Assert.Equal(Phase.DashWindup, boss.State);
        Assert.Equal(0x0D, boss.Receiver);
        Advance(boss, 69);
        Assert.True(boss.EndMarker);
        Advance(boss, 1);
        Assert.Equal(Phase.Dashing, boss.State);
        Assert.Equal(new Vector(-4, 0), boss.Velocity);
        var output = boss.Tick(Left with { Wall = wall, DashContact = true });
        Assert.Equal(!wall, output.Shot.HasValue);
        if (!wall)
            Assert.Equal(ShotKind.DashContact, output.Shot!.Value.Kind);
        Assert.Equal(new Vector(124, 152), boss.Origin);
        Assert.Equal(Phase.DashStop, boss.State);
        Advance(boss, 72);
        Assert.Equal(Phase.RestoringPalette, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.RestoringPalette, boss.State);
        boss.Tick(Left with { PaletteRestored = true });
        Assert.Equal(Phase.Ready, boss.State);
        Assert.Equal(0x14, boss.Receiver);
        Assert.Equal(new Vector(-4, 0), boss.Velocity);
    }

    [Fact]
    public void ResolvedWeaknessStunsForThirtyGroundedUpdatesAndFatalHitsStopTheBody()
    {
        var boss = Fight();
        boss.Tick(Left with { Hit = new ResolvedHit(0x14, 5) });
        Assert.Equal(Phase.Stunned, boss.State);
        Assert.Equal(27, boss.Health);
        Assert.Equal(12, boss.Script);
        Assert.Equal(1, boss.Receiver);
        Advance(boss, 29);
        Assert.Equal(Phase.Stunned, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Ready, boss.State);
        Assert.Equal(90, boss.RecoveryTicks);
        Advance(boss, 90);
        Assert.Equal(0x14, boss.Receiver);
        Assert.True(boss.Tick(Left with { Hit = new ResolvedHit(2, 27) }).Defeated);
        Assert.Equal(Phase.Defeated, boss.State);
        var position = boss.Origin;
        Assert.False(boss.Tick(Left).Defeated);
        Assert.Equal(position, boss.Origin);
    }
}
