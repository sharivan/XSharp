using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Buffalo = XSharp.Bosses.X3.BlizzardBuffaloControl;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

namespace XSharp.Tests;

public sealed class X3BlizzardBuffaloControlTests
{
    private static readonly Buffalo.Input Room = new((0, 256), (60, 400));

    private static byte UnexpectedDraw() => throw new InvalidOperationException("Unexpected decision draw.");

    private static void Until(Buffalo body, Phase target, int budget = 350)
    {
        while (body.State != target && budget-- > 0)
            body.Advance(Room, UnexpectedDraw);
        Assert.Equal(target, body.State);
    }

    [Fact]
    public void EntryChecksTheRematchGateAndWaitsForResourcesBeforeSpawning()
    {
        var cleared = new Buffalo((160, 90));
        var result = cleared.Advance(Room with { AlreadyCleared = true }, UnexpectedDraw);
        Assert.Equal(Phase.Finished, cleared.State);
        Assert.True(result.Remove);
        Assert.False(result.LockPlayer);

        var body = new Buffalo((160, 90), rematch: true);
        body.Advance(Room with { AlreadyCleared = true, PlayerBusy = true }, UnexpectedDraw);
        Assert.Equal(Phase.Waiting, body.State);
        result = body.Advance(Room with { AlreadyCleared = true }, UnexpectedDraw);
        Assert.True(result.LockPlayer);
        Assert.True(result.RequestRematchSetup);
        body.Advance(Room with { Loading = true }, UnexpectedDraw);
        Assert.Equal(Phase.Loading, body.State);
        Assert.Equal(new Vector(160, 90), body.Origin);
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(new Vector(320, 415), body.Origin);
        Assert.Equal(new Vector(-2, 0), body.Velocity);
        Assert.Equal(Direction.LEFT, body.Facing);
        Assert.Equal(5, body.Selector);
        Assert.Equal(255, body.Remaining);
    }

    [Fact]
    public void EntranceUsesCameraPageAndReadsEndMarkersBeforeTheAnimationTick()
    {
        var body = new Buffalo((160, 90));
        body.Advance(Room with { PlayerBusy = true }, UnexpectedDraw);
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(new Vector(320, 399), body.Origin);
        Assert.True(body.Advance(Room, UnexpectedDraw).RequestHelper);
        Assert.Equal(new Vector(320, 399), body.Origin);
        for (int tick = 1; tick <= 64; tick++)
        {
            var result = body.Advance(Room, UnexpectedDraw);
            Assert.Equal(new Vector(320 - tick * 2, 399), body.Origin);
            Assert.Equal(new Vector(-2, 0), body.Velocity);
            Assert.Equal(tick % 5 == 0, result.RequestTrail);
            Assert.Equal(tick == 64 ? Phase.Braking : Phase.Entering, body.State);
        }
        Assert.Equal(6, body.Selector);
        Assert.Equal(5, body.Remaining);
        for (int tick = 0; tick < 12; tick++)
            body.Advance(Room, UnexpectedDraw);
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.Braking, body.State);
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(14, body.Selector);
        Assert.Equal(7, body.Remaining);
        for (int tick = 0; tick < 69; tick++)
            body.Advance(Room, UnexpectedDraw);
        Assert.True(body.EndMarker);
        Assert.Equal(Phase.Announcing, body.State);
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(Phase.Filling, body.State);
        Assert.Equal(2, body.Timer);

        for (int tick = 1; tick <= 65; tick++)
        {
            var result = body.Advance(Room, UnexpectedDraw);
            Assert.Equal(tick / 2, body.Health);
            Assert.Equal(tick % 2 == 0 ? 0x15 : 0, (int) result.Cue);
            Assert.False(result.UnlockPlayer);
        }
        Assert.True(body.Advance(Room, UnexpectedDraw).UnlockPlayer);
        Assert.Equal(Phase.WaitingForAction, body.State);
        Assert.Equal(30, body.Timer);
        Assert.Equal(1, body.ContactDamage);
        body.Advance(Room with { SuspendWait = true }, UnexpectedDraw);
        Assert.Equal(30, body.Timer);
        Assert.Equal(0, body.ContactDamage);
        Assert.Equal(14, body.Selector);
        body.Advance(Room with { SuspendWait = true }, UnexpectedDraw);
        Assert.Equal(0, body.Selector);
        Assert.Equal(30, body.Timer);
        for (int tick = 0; tick < 30; tick++)
            body.Advance(Room, UnexpectedDraw);
        Assert.Equal(Phase.Choosing, body.State);
        Assert.Equal(3, body.ContactDamage);
    }

    private static Buffalo FirstCharge()
    {
        var body = new Buffalo((160, 90));
        Until(body, Phase.Choosing);
        body.Advance(Room, () => 1);
        Assert.Equal(Phase.PreparingCharge, body.State);
        Assert.Equal(120, body.Timer);
        Assert.Equal(new Vector(-3, 0), body.Velocity);
        Until(body, Phase.Charging);
        return body;
    }

    [Fact]
    public void FirstChargeCountsMotionOnlyAndWaitsTwoTicksAfterTimeout()
    {
        var body = FirstCharge();
        var start = body.Origin;
        for (int tick = 1; tick <= 120; tick++)
        {
            var result = body.Advance(Room, UnexpectedDraw);
            Assert.True(result.ProbeTerrain);
            Assert.Equal(start + (-3 * tick, 0), body.Origin);
            Assert.Equal(tick < 120 ? Phase.Charging : Phase.ChargePause, body.State);
        }
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(1, body.Timer);
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(Phase.ChargeRecovery, body.State);
        Assert.Equal(6, body.Selector);
        Assert.Equal(5, body.Remaining);
        Assert.Equal(new Vector(-3, 0), body.Velocity);
        Assert.Equal(start + (-360, 0), body.Origin);
    }

    private static Buffalo AfterWall()
    {
        var body = FirstCharge();
        var result = body.Advance(Room with { SideContact = true, ResolvedOrigin = (150, 399) }, UnexpectedDraw);
        Assert.Equal(new Vector(150, 399), body.Origin);
        Assert.Equal(0x49, result.Cue);
        Assert.True(result.Shake);
        Assert.Equal(60, body.Timer);
        Until(body, Phase.Choosing);
        return body;
    }

    [Theory]
    [InlineData(0, Phase.PreparingGrab)]
    [InlineData(1, Phase.PreparingCharge)]
    [InlineData(2, Phase.StartingVolley)]
    [InlineData(3, Phase.PreparingCharge)]
    public void HighPlayerYBitUsesFourWayTableWithAnExtraDrawOnlyForTimedCharge(byte sample, Phase expected)
    {
        var body = AfterWall();
        int draws = 0;
        body.Advance(Room, () => { draws++; return sample; });
        Assert.Equal(expected, body.State);
        Assert.Equal(sample == 1 ? 2 : 1, draws);
        Assert.Equal(sample == 3, body.UntilWall);
    }

    [Fact]
    public void ClearPlayerYBitAndWallSelectTurnWithoutRandomness()
    {
        var body = AfterWall();
        body.Advance(Room with { Player = (50, 383) }, UnexpectedDraw);
        Assert.Equal(Phase.PreparingCharge, body.State);
        Assert.Equal(Direction.RIGHT, body.Facing);
        Assert.Equal(new Vector(3, 0), body.Velocity);
        Assert.Equal(30, body.Timer);
    }

    [Fact]
    public void ThreeMarkerAttemptsPreserveSlotFailuresAndResumeFromNamedSnapshot()
    {
        var body = AfterWall();
        body.Advance(Room, () => 2);
        body.Advance(Room, UnexpectedDraw);
        Assert.Equal(10, body.Selector);
        Assert.Equal(3, body.ShotsRemaining);
        for (int tick = 0; tick < 37; tick++)
            Assert.Null(body.Advance(Room, UnexpectedDraw).Shot);
        Assert.True(body.ReleaseMarker);
        var restored = BossSnapshot.Restore(body);
        var shots = new List<Buffalo.Projectile>();
        for (int tick = 0; tick < 220 && body.State != Phase.WaitingForAction; tick++)
        {
            var input = Room with { ProjectileSlotAvailable = body.ShotsRemaining != 2 };
            var result = body.Advance(input, UnexpectedDraw);
            Assert.Equal(result, restored.Advance(input, UnexpectedDraw));
            Assert.Equal((body.State, body.Frame, body.Remaining, body.ShotsRemaining),
                (restored.State, restored.Frame, restored.Remaining, restored.ShotsRemaining));
            if (result.Shot is { } shot)
                shots.Add(shot);
        }
        Assert.Equal(Phase.WaitingForAction, body.State);
        Assert.Equal(3, shots.Count);
        Assert.Equal(new[] { -32, 0, 32 }, shots.Select(shot => shot.AimOffset));
        Assert.Equal(new[] { true, false, true }, shots.Select(shot => shot.Allocated));
        Assert.All(shots, shot => Assert.Equal(new Vector(118, 379), shot.Origin));
        Assert.Equal(2, body.LiveShards);
        body.RetireShard();
        Until(body, Phase.Choosing);
        body.Advance(Room, UnexpectedDraw);
        Assert.True(body.UntilWall);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GrabRunSkipsCaptureButStillProbesTerrainWhenPlayerIsDefeated(bool wall)
    {
        var body = AfterWall();
        body.Advance(Room, () => 0);
        Until(body, Phase.GrabRun);
        var moved = body.Origin + body.Velocity;
        var corrected = new Vector(149, 399);
        var result = body.Advance(Room with
        {
            PlayerDefeated = true,
            GrabContact = true,
            SideContact = wall,
            ResolvedOrigin = wall ? corrected : null
        }, UnexpectedDraw);
        Assert.False(result.Capture);
        Assert.Null(result.HeldPlayer);
        Assert.True(result.ProbeTerrain);
        Assert.Equal(wall ? corrected : moved, body.Origin);
        Assert.Equal(wall ? Phase.GrabRecovery : Phase.GrabRun, body.State);
        Assert.Equal(wall ? 9 : 8, body.Selector);
    }

    [Fact]
    public void GrabPrecedesTheWallProbeAndReleasesThePlayerOnImpact()
    {
        var body = AfterWall();
        body.Advance(Room, () => 0);
        Until(body, Phase.GrabRun);
        var result = body.Advance(Room with { GrabContact = true, SideContact = true }, UnexpectedDraw);
        Assert.True(result.Capture);
        Assert.False(result.ProbeTerrain);
        Assert.Equal(Phase.Carrying, body.State);
        Assert.True(result.TurnPlayer);
        Assert.Equal(Direction.RIGHT, body.Facing);
        Assert.Equal((Vector?) (body.Origin + (24, -6)), result.HeldPlayer);
        result = body.Advance(Room with { SideContact = true }, UnexpectedDraw);
        Assert.True(result.Release);
        Assert.Equal(Phase.Slam, body.State);
        Assert.Equal(5, body.ContactDamage);
        for (int tick = 0; tick < 4; tick++)
            body.Advance(Room, UnexpectedDraw);
        Assert.Equal(Phase.GrabRecovery, body.State);
        Assert.Equal(3, body.ContactDamage);
    }

    [Theory]
    [InlineData(16, true)]
    [InlineData(17, false)]
    public void LowHealthChoiceChecksTheSeventeenHpBoundary(int hp, bool special)
    {
        var body = AfterWall();
        body.Advance(Room with { Hit = new(hp, 0) }, () => 0);
        Until(body, Phase.GrabRun);
        body.Advance(Room with { SideContact = true }, UnexpectedDraw);
        Until(body, Phase.Choosing);
        var result = body.Advance(Room, () => 1);
        if (!special)
        {
            Assert.Equal(Phase.PreparingCharge, body.State);
            Assert.Equal(120, body.Timer);
            return;
        }
        Assert.Equal(Phase.PreparingBeam, body.State);
        Assert.Equal(0x71, result.Cue);
        Assert.Equal(0x0D, body.Receiver);
        Until(body, Phase.PreparingBeam);
        for (int tick = 0; tick < 43; tick++)
            body.Advance(Room, UnexpectedDraw);
        Assert.True(body.EndMarker);
        var beam = body.Advance(Room with { ProjectileSlotAvailable = false }, UnexpectedDraw);
        Assert.True(beam.Shot is { Beam: true, Allocated: false });
        Assert.Equal(Phase.Beam, body.State);
        Assert.Equal(180, body.Timer);
        Until(body, Phase.WaitingForAction);
        Assert.Equal(0x13, body.Receiver);
        Assert.Equal(30, body.Timer);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InjectedStaggerPreservesOnlyTheUnexpiredBeamCommand(bool expiring)
    {
        var body = AfterWall();
        body.Advance(Room with { Hit = new(16, 0) }, () => 0);
        Until(body, Phase.GrabRun);
        body.Advance(Room with { SideContact = true }, UnexpectedDraw);
        Until(body, Phase.Choosing);
        body.Advance(Room, () => 1);
        Until(body, Phase.Beam);
        Assert.True(body.HoldsBeam);
        Assert.Null(XSharp.Bosses.X3.BlizzardBuffaloContact.ResolveHit(body.Health, body.Receiver, 8));
        if (expiring)
            for (int i = 0; i < 179; i++) body.Advance(Room, UnexpectedDraw);

        body.Advance(Room with { Hit = new(13, 8) }, UnexpectedDraw);
        Assert.Equal(Phase.Stagger, body.State);
        Assert.Equal(!expiring, body.HoldsBeam);
        var copy = BossSnapshot.Restore(body);
        for (int i = 1; i <= 30; i++)
        {
            copy.Advance(Room, UnexpectedDraw);
            Assert.Equal(!expiring && i < 30, copy.HoldsBeam);
        }
        Assert.Equal(Phase.WaitingForAction, copy.State);
    }

    [Fact]
    public void AcceptedWeaknessInterruptsMovementAndDefeatEndsBodyDispatch()
    {
        var body = FirstCharge();
        var result = body.Advance(Room with { Hit = new(13, 8) }, UnexpectedDraw);
        Assert.Equal(0x21, result.DamageCue);
        Assert.Equal(Phase.Stagger, body.State);
        Assert.Equal(30, body.Timer);
        Assert.Equal(1, body.Receiver);
        var start = body.Origin;
        for (int tick = 0; tick < 30; tick++)
            body.Advance(Room, UnexpectedDraw);
        Assert.Equal(start + (12, 0), body.Origin);
        Assert.Equal(90, body.FlashTicks);
        Assert.Equal(Phase.WaitingForAction, body.State);
        result = body.Advance(Room with { Hit = new(0, 0) }, UnexpectedDraw);
        Assert.True(result.StartDefeat);
        Assert.Equal(Phase.Defeated, body.State);
        Assert.Equal(13, body.Selector);
    }
}
