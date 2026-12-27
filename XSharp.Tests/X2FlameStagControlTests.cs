using XSharp.Bosses.X2;
using XSharp.Engine.Graphics;
using Xunit;

using static XSharp.Bosses.X2.FlameStagControl;

namespace XSharp.Tests;

public sealed class X2FlameStagControlTests
{
    private static readonly Input Room = new(100, 256, 0);

    private static Contact Air(Probe probe) => new(probe.X256, probe.Y256);
    private static Contact Ground(Probe probe) => new(100 << 8, 256 << 8, Wall: true, Floor: true);

    private static void Advance(FlameStagControl body, int count)
    {
        for (int i = 0; i < count; i++)
            body.Advance(Room, Air);
    }

    private static void Reach(FlameStagControl body, Behavior mode, Step phase)
    {
        for (int i = 0; i < 240 && (body.Mode != mode || body.Phase != phase); i++)
            body.Advance(Room, Air);
        Assert.Equal((mode, phase), (body.Mode, body.Phase));
    }

    private static FlameStagControl Enter(byte stage = 4)
    {
        var body = new FlameStagControl(stage);
        body.Advance(Room, Air);
        body.Advance(Room, Air);
        body.Advance(Room, Ground);
        Assert.Equal(Step.Land, body.Phase);
        return body;
    }

    private static FlameStagControl Decision(byte stage = 4)
    {
        var body = Enter(stage);
        Reach(body, Behavior.WallJump, Step.Air);
        body.Advance(Room, p => new(p.X256, 63 << 8, Wall: true));
        Reach(body, Behavior.WallJump, Step.Drop);
        body.Advance(Room, Ground);
        Reach(body, Behavior.Decide, Step.Start);
        return body;
    }

    [Fact]
    public void RematchWaitsForPlayerAndSkipsTheNormalClearGate()
    {
        var busy = Room with { PlayerBusy = true, AlreadyCleared = true };
        var first = new FlameStagControl(4);
        Assert.Equal(Signal.StageClear, first.Advance(busy, Air).Signals);
        Assert.Equal(Behavior.Removed, first.Mode);

        var rematch = new FlameStagControl(12);
        Assert.Equal(Signal.None, rematch.Advance(busy, Air).Signals);
        Assert.Equal(Step.Start, rematch.Phase);
        Assert.Equal(Signal.LockPlayer, rematch.Advance(busy with { PlayerBusy = false }, Air).Signals);
        Assert.Null(rematch.Advance(Room with { Loading = true }, Air).Spawn);
        Assert.Equal(Step.Load, rematch.Phase);
        Assert.Equal(Child.HeadFlame, rematch.Advance(Room, Air).Spawn.Value.Kind);
        Assert.True(rematch.Powered);
        Assert.Equal((100, 128, 0x700, 0), (rematch.X, rematch.Y, (int) rematch.Horizontal, (int) rematch.Upward));
    }

    [Fact]
    public void EntryAppliesGravityBeforeTheWallAndReboundsOnlyAfterTheMarker()
    {
        var body = new FlameStagControl(4);
        Assert.Equal(Signal.LockPlayer | Signal.SetupStage, body.Advance(Room, Air).Signals);
        body.Advance(Room, Air);
        body.Advance(Room, p => new(p.X256, p.Y256, Wall: true));
        Assert.Equal(107, body.X);
        Assert.Equal((128 << 8) + 64, body.Y256);
        Assert.Equal(-64, body.Upward);
        Assert.Equal(Pose.Wall, body.Animation);
        Advance(body, 14);
        Assert.True(body.Marker);
        Assert.Equal(Step.Wall, body.Phase);
        body.Advance(Room, Air);
        Assert.Equal(Step.Enter, body.Phase);
        Assert.Equal(-0x480, body.Horizontal);
        Assert.Equal(0, body.Upward);
        Assert.False(body.FacingRight);
        body.Advance(Room, Air);
        Assert.Equal((107 << 8) - 0x480, body.X256);
    }

    [Fact]
    public void FloorWinsTheCornerAndFullHealthRequiresOneMoreTwoTickInterval()
    {
        var body = Enter();
        Assert.Equal(Pose.Land, body.Animation);
        Advance(body, 30);
        Assert.True(body.Marker);
        Assert.Equal(Step.Land, body.Phase);
        body.Advance(Room, Air);
        Assert.Equal(Pose.Raise, body.Animation);
        Advance(body, 24);
        Assert.Equal(Step.Fill, body.Phase);
        Assert.Equal(60, body.Timer);
        Advance(body, 59);
        Assert.Equal(0, body.Health);
        Assert.Equal(Signal.HealthTick, body.Advance(Room, Air).Signals);
        Assert.Equal(1, body.Health);
        Advance(body, 62);
        Assert.Equal(32, body.Health);
        body.Advance(Room, Air);
        Assert.Equal(Behavior.Entry, body.Mode);
        Assert.Equal(Signal.UnlockPlayer, body.Advance(Room, Air).Signals);
        Assert.Equal(Behavior.WallJump, body.Mode);
        Advance(body, 7);
        Assert.True(body.Marker);
        Assert.Equal(Step.Jump, body.Phase);
        body.Advance(Room, Air);
        Assert.Equal(Step.Air, body.Phase);
        Assert.Equal(100, body.X);
        body.Advance(Room, Air);
        Assert.Equal(93, body.X);
        Assert.Equal(0x4C0, body.Upward);
    }

    [Theory]
    [InlineData(64, 191, Step.Turn, 0x600)]
    [InlineData(64, 192, Step.DropTurn, 0)]
    [InlineData(63, 190, Step.DropTurn, 0)]
    public void ClimbChecksBothHeightBoundariesAfterCorrection(int y, int playerY, Step step, int upward)
    {
        var body = Enter();
        Reach(body, Behavior.WallJump, Step.Air);
        body.Advance(Room with { PlayerY = playerY }, p => new(p.X256, y << 8, Wall: true));
        Assert.Equal(step, body.Phase);
        Advance(body, 15);
        Assert.Equal(upward, body.Upward);
        Assert.Equal(0x700, body.Horizontal);
        Assert.True(body.FacingRight);
    }

    [Theory]
    [InlineData(3, 55, false, false, false, Behavior.WallJump)]
    [InlineData(4, 55, false, false, false, Behavior.Dash)]
    [InlineData(11, 55, false, false, false, Behavior.Dash)]
    [InlineData(12, 55, false, false, false, Behavior.Volley)]
    [InlineData(1, 55, true, false, false, Behavior.WallJump)]
    [InlineData(2, 55, true, false, false, Behavior.Dash)]
    [InlineData(5, 55, true, false, false, Behavior.Volley)]
    [InlineData(7, 55, true, false, false, Behavior.Volley)]
    [InlineData(8, 55, true, false, false, Behavior.Grab)]
    [InlineData(4, 56, true, false, false, Behavior.WallJump)]
    [InlineData(5, 56, true, false, false, Behavior.WallRise)]
    [InlineData(12, 56, true, false, false, Behavior.Volley)]
    [InlineData(7, 56, true, true, false, Behavior.WallJump)]
    [InlineData(8, 56, true, true, false, Behavior.WallRise)]
    [InlineData(255, 56, true, true, true, Behavior.WallJump)]
    public void DecisionRowsOverrideInSourceOrder(int draw, int height, bool powered, bool offScreen,
        bool forced, Behavior expected)
    {
        Assert.Equal(expected, Choose((byte) draw, height, powered, offScreen, forced));
    }

    [Theory]
    [InlineData(16, Behavior.Dash)]
    [InlineData(15, Behavior.Grab)]
    public void HalfHealthSwitchIsStrictAndEvaluatedAtTheNextChoice(int hp, Behavior expected)
    {
        var body = Enter();
        Reach(body, Behavior.WallJump, Step.Air);
        body.Advance(Room, p => new(p.X256, 60 << 8, Wall: true));
        Reach(body, Behavior.WallJump, Step.Drop);
        body.Advance(Room with { AcceptedHit = new Hit((byte) hp, 0, false) }, Ground);
        Assert.False(body.Powered);
        Reach(body, Behavior.Decide, Step.Start);
        Assert.True(body.Advance(Room with { Random = 0xF8 }, Air).ConsumeRandom);
        Assert.Equal(expected, body.Mode);
    }

    [Theory]
    [InlineData(0, 16)]
    [InlineData(1, 24)]
    [InlineData(2, 32)]
    [InlineData(3, 40)]
    public void DashRetriesAllocationAndSkipsMovementOnItsLastTick(int random, int duration)
    {
        var body = Decision();
        body.Advance(Room with { Random = 4 }, Air);
        Assert.Null(body.Advance(Room with { AttackSlotsFull = true }, Air).Spawn);
        Assert.Equal(Step.Start, body.Phase);
        Assert.Equal(Child.DashFlame, body.Advance(Room, Air).Spawn.Value.Kind);
        Assert.Equal(20, body.Timer);
        Advance(body, 19);
        Assert.Equal(1, body.Timer);
        Assert.True(body.Advance(Room with { Random = (byte) random }, Air).ConsumeRandom);
        Assert.Equal(duration, body.Timer);
        Assert.Equal(0x400, body.Horizontal);
        Assert.Equal(new Request(Child.Trail, 78, 265, true), body.Advance(Room, Air).Spawn.Value);
        Advance(body, duration - 2);
        Assert.Equal(1, body.Timer);
        int x = body.X256;
        Assert.Equal((100 + 4 * (duration - 1)) << 8, x);
        body.Advance(Room, _ => throw new InvalidOperationException());
        Assert.Equal(x, body.X256);
        Assert.Equal(Behavior.WallJump, body.Mode);
        Assert.Equal(63, body.Recovery);
    }

    [Fact]
    public void RisingFlameAllocationFailureSkipsOnlyTheFirstAscent()
    {
        var body = Decision();
        body.Advance(Room with { PlayerY = 200, Random = 5 }, Air);
        Reach(body, Behavior.WallRise, Step.Air);
        body.Advance(Room, p => new(p.X256, 167 << 8, Wall: true));
        Advance(body, 14);
        Assert.Equal(Pose.Cling, body.Animation);
        Assert.Null(body.Advance(Room with { AttackSlotsFull = true }, Air).Spawn);
        Assert.Equal(Pose.Rise, body.Animation);
        Assert.Equal(167, body.Y);
        Assert.Null(body.Advance(Room, Air).Spawn);
        Assert.Equal(160, body.Y);
        Assert.Equal(Step.Rise, body.Phase);
        body.Advance(Room, Air);
        Assert.Equal(153, body.Y);
        Assert.Equal(Step.DropTurn, body.Phase);
    }

    [Fact]
    public void VolleyWaitsForTheLastTrailAtBothShotBoundaries()
    {
        var body = Decision();
        body.Advance(Room with { Random = 12 }, Air);
        var waiting = Room with { TrailActive = true };
        Assert.Null(body.Advance(waiting, Air).Spawn);
        Assert.Equal(Child.FirstShot, body.Advance(Room, Air).Spawn.Value.Kind);
        Advance(body, 24);
        Assert.Equal(Step.Gap, body.Phase);
        Assert.Equal(30, body.Timer);
        Advance(body, 29);
        Assert.Null(body.Advance(waiting, Air).Spawn);
        Assert.Equal(1, body.Timer);
        Assert.Equal(Child.SecondShot, body.Advance(Room, Air).Spawn.Value.Kind);
        Assert.Equal(0, body.AnimationAge);
        Advance(body, 20);
        Assert.Equal(40, body.Timer);
        Advance(body, 40);
        Assert.Equal(Behavior.Decide, body.Mode);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(17)]
    public void AcceptedWeaknessHitStartsRecoilOnTheFollowingUpdate(int weapon)
    {
        var body = Decision();
        body.Advance(Room with { AcceptedHit = new Hit(21, (byte) weapon, true) }, Air);
        Assert.Equal(Behavior.Recoil, body.Mode);
        Assert.Equal(59, body.Flash);
        Assert.Equal(14, body.WeaponDamageRow);
        Assert.False(body.SuppressHeadFlame);
        body.Advance(Room, Air);
        Assert.True(body.SuppressHeadFlame);
        Assert.Equal(5, body.WeaponDamageRow);
        Assert.Equal(101, body.X);
        Assert.Equal(0x1E1, body.Upward);
        Assert.Equal(59, body.ForceJump);
        body.Advance(Room, Ground);
        Assert.Equal(0, body.Upward);
        Assert.Equal(Step.Land, body.Phase);
        Advance(body, 14);
        Assert.Equal(Behavior.Volley, body.Mode);
        Assert.False(body.SuppressHeadFlame);
        Assert.Equal(0, body.ForceJump);
    }

    [Fact]
    public void GrabUsesPreviousContactAndTheIntermediateSwingMarkerThenResumesFromSave()
    {
        var body = Decision(12);
        var target = Room with { PlayerX = 200, Random = 8, Frame = 1 };
        body.Advance(target, Air);
        Assert.Equal(Child.GrabFlame, body.Advance(target, Air).Spawn.Value.Kind);
        Advance(body, 39);
        body.Advance(target, Air);
        Assert.Equal(0x440, body.Horizontal);
        body.Advance(target with { AcceptedContact = true }, Air);
        Assert.Equal(Step.Rush, body.Phase);
        body.Advance(target, Air);
        Assert.Equal(Step.Catch, body.Phase);
        Assert.Equal(0, body.ContactDamage);
        Advance(body, 6);
        Assert.False(body.Marker);
        Assert.Equal(7, body.AnimationAge);
        Assert.Equal(Signal.GrabPlayer, body.Advance(target, Air).Signals);
        Advance(body, 15);
        Assert.Equal(Step.Hold, body.Phase);
        Assert.Equal(0, body.Timer);

        var restored = BossSnapshot.Restore(body);
        Assert.Equal(12, restored.Stage);

        Output Both(Input frame, Func<Probe, Contact> probe)
        {
            var result = body.Advance(frame, probe);
            Assert.Equal(result, restored.Advance(frame, probe));
            Assert.Equal((body.Mode, body.Phase, body.X256, body.Y256, body.Upward, body.Horizontal),
                (restored.Mode, restored.Phase, restored.X256, restored.Y256, restored.Upward, restored.Horizontal));
            Assert.Equal((body.Animation, body.AnimationAge, body.Timer),
                (restored.Animation, restored.AnimationAge, restored.Timer));
            return result;
        }

        Assert.Equal(249, Both(target, Air).PlayerY);
        Assert.Equal(Step.Carry, body.Phase);
        Assert.Equal(0xC80, body.Upward);
        Both(target, p => new(p.X256, 23 << 8));
        Assert.Equal(Step.Apex, body.Phase);
        Assert.Equal(-0x400, body.Upward);
        for (int i = 0; i < 11; i++)
            Both(target with { AcceptedContact = true }, Air);
        Assert.Equal(Step.Slam, body.Phase);
        var attachment = Both(target, Air);
        Assert.True(attachment.Signals.HasFlag(Signal.AttachPlayer));
        Assert.Equal(body.X - 6, attachment.PlayerX);
        Assert.Equal(body.Y + 44, attachment.PlayerY);
        var slam = Both(target with { SolidBelowGrab = true }, Ground);
        Assert.True(slam.Signals.HasFlag(Signal.SlamDamage));
        Assert.Equal(5, slam.RequestedPlayerDamage);
        Assert.False(slam.Signals.HasFlag(Signal.AttachPlayer));
        Assert.Equal(Step.Land, body.Phase);
        for (int i = 0; i < 12; i++)
            Both(target, Air);
        Assert.Equal(Step.Bounce, body.Phase);
        Both(target, p => new(p.X256, p.Y256, Wall: true));
        Assert.Equal(Step.Drop, body.Phase);
        Both(target, Ground);
        Assert.Equal(Behavior.Decide, body.Mode);
    }

    [Theory]
    [InlineData(4, Signal.StageClear)]
    [InlineData(12, Signal.RematchClear)]
    public void DefeatRequiresGroundedActorsAndTheEffectHandshake(int stage, Signal completion)
    {
        var body = Decision((byte) stage);
        body.Advance(Room with { AcceptedHit = new Hit(0, 8, false) }, Air);
        Assert.Equal(Behavior.Defeat, body.Mode);
        Assert.Equal(Signal.Freeze, body.Advance(Room, Air).Signals);
        Advance(body, 59);
        Assert.Equal(1, body.Timer);
        Assert.Equal(Signal.BeginEffect, body.Advance(Room, Air).Signals);

        var landed = Room with { PlayerGrounded = true };
        Assert.Equal(Signal.None, body.Advance(Room, Ground).Signals);
        Assert.Equal(Signal.None, body.Advance(landed, Air).Signals);
        Assert.Equal(Signal.RequestExplosion, body.Advance(landed, Ground).Signals);
        body.Advance(landed with { DefeatEffectStatus = 4 }, Ground);
        Assert.Equal(Step.WaitForCue, body.Phase);
        Assert.Equal(Signal.PlayDefeat, body.Advance(landed with { DefeatEffectStatus = 5 }, Ground).Signals);
        body.Advance(landed with { DefeatEffectStatus = 0x80 }, Ground);
        for (int i = 0; i < 60; i++)
            body.Advance(landed, Ground);
        Assert.Equal(Step.Finish, body.Phase);
        Assert.Equal(completion, body.Advance(landed, Ground).Signals);
        Assert.Equal(Behavior.Removed, body.Mode);
        Assert.Equal(Signal.None, body.Advance(landed, Ground).Signals);
    }

    [Theory]
    [InlineData(4, Signal.StageClear)]
    [InlineData(12, Signal.RematchClear)]
    public void StagSeesTheFinalPaletteOnTheFollowingVisitAndPollsAfterSixtyDecrements(int stage, Signal clear)
    {
        var body = Decision((byte) stage);
        body.Advance(Room with { AcceptedHit = new Hit(0, 8, false) }, Air);
        body.Advance(Room, Air);
        Advance(body, 60);
        var landed = Room with { PlayerGrounded = true };
        Assert.Equal(Signal.RequestExplosion, body.Advance(landed, Ground).Signals);
        for (int elapsed = 1; elapsed <= 582; elapsed++)
        {
            var result = body.Advance(landed with { DefeatEffectStatus = X2DefeatPalette.Status(elapsed - 1) }, Ground);
            Assert.Equal(elapsed switch { 489 => Signal.PlayDefeat, 582 => clear, _ => Signal.None }, result.Signals);
            if (elapsed == 520) Assert.Equal(Step.WaitForEnd, body.Phase);
            if (elapsed is >= 521 and <= 580)
            {
                Assert.Equal(Step.Fade, body.Phase);
                Assert.Equal(581 - elapsed, body.Timer);
            }
            if (elapsed == 581) Assert.Equal(Step.Finish, body.Phase);
        }
        Assert.Equal(Behavior.Removed, body.Mode);
    }
}
