using XSharp.Bosses.X1;
using Xunit;
using ActionKind = XSharp.Bosses.X1.SparkMandrillAction;
using Phase = XSharp.Bosses.X1.SparkMandrillState;

namespace XSharp.Tests;

public class X1SparkMandrillControlTests
{
    private static readonly SparkMandrillInput Idle = new(164);
    private static readonly SparkMandrillInput End = Idle with { AfterAdvance = 0x80 };

    private static SparkMandrillControl Enter(byte sample, bool refight = false)
    {
        var actor = new SparkMandrillControl(refight ? SparkMandrillEncounter.FortressRefight
            : SparkMandrillEncounter.PowerPlant, 100 << 8, 150 << 8);
        Assert.True(actor.Advance(Idle with { StageCleared = refight }).LockPlayer);
        Assert.Equal(59, actor.Timer);
        for (int i = 0; i < 58; i++)
            actor.Advance(Idle);
        Assert.Equal(31, actor.Brightness);
        Assert.Equal(Phase.FadeIn, actor.State);
        actor.Advance(Idle);
        Assert.Equal(Phase.Reveal, actor.State);
        Assert.Equal(6, actor.Animation);
        actor.Advance(Idle with { AfterAdvance = 1 });
        actor.Advance(Idle);
        Assert.Equal(30, actor.Brightness);
        actor.Advance(End);
        Assert.Equal(Phase.ArrivalFall, actor.State);
        actor.Advance(Idle with { Terrain = new(Floor: true, CorrectedY: 160 << 8) });
        Assert.Equal(5, actor.Animation);
        actor.Advance(End);
        Assert.Equal(4, actor.Animation);
        actor.Advance(End);
        Assert.Equal(Phase.FillHealth, actor.State);
        for (int i = 0; i < 63; i++)
            actor.Advance(Idle with { OddFrame = (i & 1) != 0 });
        Assert.Equal(31, actor.Health);
        actor.Advance(Idle with { OddFrame = true });
        Assert.Equal(32, actor.Health);
        for (int i = 0; i < 29; i++)
            Assert.False(actor.Advance(Idle).UsedRandom);
        var ready = actor.Advance(Idle with { RandomSample = sample });
        Assert.True(ready.UnlockPlayer);
        Assert.True(ready.UsedRandom);
        Assert.Equal((ActionKind) (sample & 3), actor.Action);
        return actor;
    }

    [Fact]
    public void ClearedStageSkipsOnlyTheRegularEncounter()
    {
        var actor = new SparkMandrillControl(SparkMandrillEncounter.PowerPlant, 0, 0);
        Assert.False(actor.Advance(Idle with { StageCleared = true }).LockPlayer);
        Assert.Equal(Phase.Removed, actor.State);
        Assert.Equal(Phase.DischargeStart, Enter(0xFC, refight: true).State);
    }

    [Theory]
    [InlineData(0, 0x33, 126)]
    [InlineData(1, 0x34, 74)]
    [InlineData(2, 0x33, 126)]
    [InlineData(3, 0x34, 74)]
    public void DischargeUsesOneMarkerAndUpToTwoSlots(int free, int probe, int expectedX)
    {
        var actor = Enter(0);
        actor.Advance(Idle with { DischargeProbe = (byte) probe });
        Assert.Equal(9, actor.Animation);
        Assert.Equal(0, actor.Advance(Idle).SparkCount);
        var marker = Idle with { AfterAdvance = 1, FreeProjectileSlots = (byte) free };
        var release = actor.Advance(marker);
        Assert.Equal(System.Math.Min(2, free), release.SparkCount);
        Assert.Equal(expectedX, release.SparkOriginX);
        Assert.Equal(184, release.SparkOriginY);
        Assert.Equal(10, release.VerticalShake);
        Assert.Equal(0, actor.Advance(marker).SparkCount);
        actor.Advance(End);
        Assert.Equal(Phase.Recovery, actor.State);
        for (int i = 0; i < 31; i++)
            Assert.False(actor.Advance(Idle).UsedRandom);
        Assert.True(actor.Advance(Idle with { RandomSample = 28 }).UsedRandom);
        Assert.Equal(Phase.DischargeStart, actor.State);
    }

    [Fact]
    public void ClimbWaitsForNegativeSpeedThenStepsOnlyOnPreviousEndMarkers()
    {
        var actor = Enter(1);
        actor.Advance(Idle);
        actor.Advance(Idle);
        Assert.Equal(0x6C3, actor.VelocityY);
        for (int i = 0; i < 27; i++)
            actor.Advance(End);
        Assert.Equal(3, actor.VelocityY);
        Assert.Equal(Phase.ClimbRise, actor.State);
        Assert.Equal(10, actor.Advance(End).VerticalShake);
        Assert.Equal(-61, actor.VelocityY);
        Assert.Equal(7, actor.Animation);
        actor.Advance(End);
        Assert.Equal(Phase.Traverse, actor.State);
        actor.Advance(End);
        Assert.Equal(100 << 8, actor.X);
        actor.Advance(Idle with { BeforeAdvance = 0x80 });
        Assert.Equal(128 << 8, actor.X);
        actor.Advance(new SparkMandrillInput(127));
        Assert.Equal(Phase.Drop, actor.State);
        Assert.Equal(0, actor.VelocityY);
        int oldY = actor.Y;
        actor.Advance(Idle);
        Assert.Equal(oldY + 0x40, actor.Y);
        Assert.Equal(30, actor.Advance(Idle with { Terrain = new(Floor: true) }).VerticalShake);
        Assert.Equal(Phase.Land, actor.State);
    }

    [Theory]
    [InlineData(0x34, 0, 0)]
    [InlineData(0, 0x34, 0)]
    [InlineData(0, 0, 0x34)]
    public void AnySolidRushProbeUsesTheStationaryPunch(int near, int middle, int far)
    {
        var actor = Enter(2);
        actor.Advance(Idle with { Ahead34 = (byte) near, Ahead50 = (byte) middle, Ahead56 = (byte) far });
        Assert.Equal(16, actor.Animation);
        Assert.Equal(Phase.DashBlocked, actor.State);
        actor.Advance(Idle);
        Assert.Equal(30, actor.Advance(Idle with { AfterAdvance = 1 }).HorizontalShake);
        Assert.Equal(100 << 8, actor.X);
        var stagger = Idle with { PlayerCanStagger = true };
        for (int i = 0; i < 29; i++)
            Assert.Equal(32, actor.Advance(stagger).StaggerDuration);
        Assert.Equal(0, actor.Advance(stagger).StaggerDuration);
        Assert.Equal(Phase.Recovery, actor.State);
    }

    [Theory]
    [InlineData(0, false, Phase.DashRun)]
    [InlineData(1, false, Phase.RecoilStart)]
    [InlineData(3, false, Phase.RecoilStart)]
    [InlineData(4, false, Phase.DashRun)]
    [InlineData(2, true, Phase.Impact)]
    public void RushHitUsesThePostMovementState(int column, bool wall, Phase expected)
    {
        var actor = Enter(2);
        actor.Advance(Idle with { Ahead34 = 0x33, Ahead50 = 0x33, Ahead56 = 0x33 });
        Assert.Equal(10, actor.Animation);
        actor.Advance(Idle);
        Assert.Equal(100 << 8, actor.X);
        var hit = actor.Advance(End with { AcceptedDamage = 1, WeaponColumn = (byte) column, Terrain = new(Wall: wall) });
        Assert.Equal(104 << 8, actor.X);
        Assert.Equal(expected, actor.State);
        Assert.True(hit.CheckPunchContact && hit.CheckBodyContact);
        Assert.Equal(59, actor.HitTimer);
        Assert.Equal(5, actor.ReceiverRow);
        Assert.Equal(31, actor.Health);
        if (expected != Phase.RecoilStart)
            return;
        actor.Advance(Idle);
        Assert.Equal(-0x3E0, actor.VelocityX);
        Assert.Equal(31, actor.Timer);
        Assert.Equal((104 << 8) - 0x3E0, actor.X);
        for (int i = 0; i < 31; i++)
            actor.Advance(Idle);
        Assert.Equal(0, actor.VelocityX);
        Assert.Equal(42 << 8, actor.X);
        Assert.Equal(Phase.LeapStart, actor.State);
    }

    [Theory]
    [InlineData(0x0E)]
    [InlineData(0x17)]
    public void FrozenLeapCountsFallAgainstHoldAndRequiresLanding(int column)
    {
        var actor = Enter(3);
        actor.Advance(new SparkMandrillInput(36));
        Assert.Equal(-256, actor.VelocityX);
        Assert.Equal(0x70D, actor.VelocityY);
        actor.Advance(End);
        actor.Advance(Idle with { AcceptedDamage = 3, WeaponColumn = (byte) column });
        Assert.Equal(99 << 8, actor.X);
        Assert.Equal((160 << 8) - 0x6CD, actor.Y);
        Assert.Equal(Phase.FreezeStart, actor.State);
        actor.Advance(Idle);
        Assert.Equal(18, actor.Animation);
        Assert.Equal(0, actor.VelocityX);
        Assert.Equal(0, actor.VelocityY);
        for (int i = 0; i < 60; i++)
            actor.Advance(Idle);
        Assert.Equal(Phase.FreezeFall, actor.State);
        Assert.Equal(0, actor.Timer);
        Assert.Equal(10, actor.ReceiverRow);
        actor.Advance(Idle with { Terrain = new(Floor: true, CorrectedY: 160 << 8) });
        Assert.Equal(Phase.Frozen, actor.State);
        actor.Advance(Idle);
        Assert.Equal(Phase.Thaw, actor.State);
        Assert.Equal(16, actor.Advance(End with { FreeEffectSlots = 17 }).IceFragmentCount);
        Assert.Equal(30, actor.Timer);
        for (int i = 0; i < 29; i++)
            actor.Advance(Idle);
        Assert.Equal(Phase.ThawRecovery, actor.State);
        actor.Advance(Idle with { RandomSample = 24 });
        Assert.Equal(Phase.DischargeStart, actor.State);
    }

    [Fact]
    public void GroundedFreezeDoesNotRestartAndDefeatAwaitsTheSharedService()
    {
        var actor = Enter(0);
        var ice = Idle with { AcceptedDamage = 1, WeaponColumn = 14 };
        actor.Advance(ice);
        actor.Advance(Idle);
        Assert.Equal(9, actor.Animation);
        Assert.Equal(Phase.Frozen, actor.State);
        actor.Advance(ice);
        Assert.Equal(59, actor.Timer);
        for (int i = 0; i < 59; i++)
            actor.Advance(Idle);
        Assert.Equal(Phase.Frozen, actor.State);
        actor.Advance(Idle);
        Assert.Equal(3, actor.Advance(End with { FreeEffectSlots = 3 }).IceFragmentCount);
        Assert.False(actor.Advance(Idle with { AcceptedDamage = 30 }).CheckBodyContact);
        Assert.Equal(Phase.Defeat, actor.State);
        Assert.Equal(17, actor.Animation);
        actor.Advance(End);
        Assert.Equal(Phase.Defeat, actor.State);
        actor.Advance(Idle with { DefeatFinished = true });
        Assert.Equal(Phase.Removed, actor.State);
    }

    [Theory]
    [InlineData(ActionKind.Discharge, 6, 12, 28)]
    [InlineData(ActionKind.Climb, 6, 22, 26)]
    [InlineData(ActionKind.Dash, 16, 20, 26)]
    [InlineData(ActionKind.Leap, 4, 10, 16)]
    [InlineData(ActionKind.Recoil, 8, 16, 24)]
    [InlineData(ActionKind.Freeze, 8, 16, 24)]
    public void SelectionUsesDescendingWeightsAndOnlyFiveLowBits(ActionKind action, int dash, int climb, int discharge)
    {
        for (int sample = 0; sample < 256; sample++)
        {
            int n = sample & 31;
            ActionKind expected = n >= discharge ? ActionKind.Discharge : n >= climb ? ActionKind.Climb
                : n >= dash ? ActionKind.Dash : ActionKind.Leap;
            Assert.Equal(expected, SparkMandrillControl.NextAction(action, (byte) sample));
        }
    }

    [Fact]
    public void MidLeapSnapshotContinuesIndependentlyThroughLanding()
    {
        var actor = Enter(3);
        actor.Advance(Idle);
        actor.Advance(End);
        actor.Advance(Idle);
        var copy = actor.Snapshot();
        var landing = Idle with { Terrain = new(Floor: true, CorrectedY: 160 << 8) };
        var step = actor.Advance(landing);
        Assert.Equal(Phase.LeapFlight, copy.State);
        Assert.Equal(step, copy.Advance(landing));
        Assert.Equal(actor.X, copy.X);
        Assert.Equal(actor.Y, copy.Y);
        Assert.Equal(actor.VelocityY, copy.VelocityY);
        Assert.Equal(actor.Animation, copy.Animation);
        Assert.Equal(Phase.Land, copy.State);
        Assert.Equal(actor.Advance(End), copy.Advance(End));
        Assert.Equal(Phase.Recovery, copy.State);
    }

    [Theory]
    [InlineData(false, 0x33, -4, 4)]
    [InlineData(true, 0x34, 4, -4)]
    public void SparksTurnOnTerrainAndExpireBeforeContactOnTheLastStep(bool right, int probe, int dx, int dy)
    {
        var spark = new SparkMandrillSparkControl(100 << 8, 120 << 8, right);
        Assert.False(spark.Advance(true));
        Assert.Equal(120, spark.Lifetime);
        Assert.True(spark.Advance(true, new(Wall: true), eightBelow: (byte) probe));
        Assert.Equal((100 + dx) << 8, spark.X);
        Assert.Equal(120 << 8, spark.Y);
        Assert.Equal(SparkMandrillSparkState.Vertical, spark.State);
        Assert.True(spark.Advance(true, new(Ceiling: true), eightRight: (byte) probe));
        Assert.Equal((120 + dy) << 8, spark.Y);
        Assert.Equal(dy << 8, spark.VelocityX);
        for (int i = 0; i < 117; i++)
            Assert.True(spark.Advance(true));
        Assert.Equal(1, spark.Lifetime);
        Assert.False(spark.Advance(true));
        Assert.Equal(SparkMandrillSparkState.Retired, spark.State);
    }

    [Fact]
    public void ParentDeathRetiresSparkBeforeMovement()
    {
        var spark = new SparkMandrillSparkControl(100, 200, true);
        spark.Advance(true);
        Assert.False(spark.Advance(false));
        Assert.Equal(100, spark.X);
        Assert.Equal(120, spark.Lifetime);
        Assert.False(spark.Advance(true));
    }
}
