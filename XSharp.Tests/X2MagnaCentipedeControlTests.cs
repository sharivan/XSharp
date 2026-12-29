using XSharp.Bosses.X2;
using Xunit;
using State = XSharp.Bosses.X2.MagnaCentipedeState;

namespace XSharp.Tests;

public sealed class X2MagnaCentipedeControlTests
{
    private static void Tick(MagnaCentipedeControl body, int count)
    {
        for (int i = 0; i < count; i++) body.Advance(default);
    }

    private static MagnaCentipedeControl Fighting(int stage = 5)
    {
        var body = new MagnaCentipedeControl();
        body.Begin(900, 356, stage, false);
        Tick(body, 31 + 60);
        body.Advance(new(Marker: 0x80));
        Tick(body, 66);
        Assert.Equal(State.Idle, body.State);
        return body;
    }

    private static void Choose(MagnaCentipedeControl body, byte value)
    {
        int draws = 0;
        Tick(body, 20); // Idle setup plus 19 countdown updates.
        Assert.Equal(1, body.AttackWait);
        body.Advance(default, () => { draws++; return value; });
        Assert.Equal(1, draws);
    }

    [Fact]
    public void RematchBypassesTheDefeatedFlagAndEntryIncludesTheLastUnitScale()
    {
        var body = new MagnaCentipedeControl();
        Assert.True(body.Begin(900, 356, 5, true).SkipEncounter);
        Assert.Equal(State.Retired, body.State);
        Assert.False(body.Advance(default).Transform);

        var start = body.Begin(900, 356, 12, true);
        Assert.True(start.Transform);
        Assert.Equal(0x808, start.TransformScaleX);
        Assert.Equal(0xAD8, start.TransformScaleY);
        Assert.Equal(0x42, body.Assembly);
        Tick(body, 29);
        var last = body.Advance(default);
        Assert.True(last.Transform);
        Assert.Equal(256, last.TransformScaleX);
        Assert.Equal(256, last.TransformScaleY);
        var ready = body.Advance(default);
        Assert.False(ready.Transform);
        Assert.True(ready.SpawnTail);
        Assert.Equal(0x3F, body.Assembly);
        Assert.Equal(60, body.Delay);
        Tick(body, 59);
        Assert.Equal(0, body.Animation);
        Assert.True(body.Advance(default).SetAnimation);
        Assert.Equal(8, body.Animation);
        Assert.True(body.Advance(new(Marker: 0x40)).AdvanceAnimation);
        body.Advance(new(Marker: 0x80));
        Assert.Equal(9, body.Animation);
        for (int hp = 1; hp <= 32; hp++)
        {
            Assert.False(body.Advance(default).FillGauge);
            Assert.True(body.Advance(default).FillGauge);
            Assert.Equal(hp, body.Health);
        }
        Assert.False(body.Advance(default).BeginFight);
        Assert.True(body.Advance(default).BeginFight);
        Assert.Equal(20, body.AttackWait);
        Assert.Equal(60, body.JumpWait);
    }

    [Fact]
    public void VolleyUsesTheCueAndGivesTheEndMarkerPriority()
    {
        var body = Fighting();
        Choose(body, 0xF0);
        Assert.Equal(State.Volley, body.State);
        body.Advance(new(PlayerX: 900));
        Assert.True(body.FacingRight);
        Assert.Equal(6, body.Animation);
        Assert.Equal(0, body.Advance(default).ProjectileCount);
        var fired = body.Advance(new(Marker: 0x40));
        Assert.Equal(3, fired.ProjectileCount);
        Assert.Equal(0x7B, fired.Sound.GetValueOrDefault());
        Assert.Equal(0, body.Advance(new(Marker: 0xC0)).ProjectileCount);
        Assert.Equal(State.Idle, body.State);
    }

    [Theory]
    [InlineData(5, 0)]
    [InlineData(12, 0)]
    [InlineData(5, 31)]
    public void AcceptedHitRequestsOneImpactAlongsideTheVolleyCue(int stage, byte remainingHealth)
    {
        var body = Fighting(stage);
        Choose(body, 0xF0);
        Assert.False(body.Advance(default).HitSound);

        var hit = body.Advance(new(Marker: 0x40, HitHealth: remainingHealth));
        Assert.True(hit.HitSound);
        Assert.Equal(0x7B, hit.Sound.GetValueOrDefault());
        Assert.Equal(3, hit.ProjectileCount);
        Assert.Equal((int) remainingHealth, body.Health);
        Assert.Equal(remainingHealth == 0, hit.BeginDefeat);
        Assert.Equal(remainingHealth == 0 ? State.Defeat : State.Recoil, body.State);
        Assert.Equal(remainingHealth == 0 ? 0 : 89, body.HitWait);
        Assert.False(body.Advance(default).HitSound);
    }

    [Theory]
    [InlineData(16, State.Volley)]
    [InlineData(15, State.Grab)]
    public void TailVolleyWaitsForItsChildrenAndTheNextDecisionUsesCurrentHealth(byte hp, State next)
    {
        var body = Fighting();
        Choose(body, 1);
        Assert.Equal(State.TailVolley, body.State);
        body.Advance(default);
        body.Advance(new(Marker: 0x80));
        Assert.Equal(11, body.Animation);
        var shot = body.Advance(new(Marker: 0x80, HitHealth: hp));
        Assert.Equal(4, shot.TailPartCount);
        Assert.True(body.TailHidden);
        Assert.Equal(12, body.Animation);
        Assert.Equal(89, body.HitWait);
        Tick(body, 89);
        Assert.Equal(0, body.HitWait);
        Assert.Equal(6, body.Phase);
        body.Advance(new(TailVolleyComplete: true));
        Assert.False(body.TailHidden);
        Assert.Equal(13, body.Animation);
        body.Advance(new(Marker: 0x80));
        Choose(body, 0);
        Assert.Equal(next, body.State);
    }

    [Theory]
    [InlineData(432, State.Jump, 0x400)]
    [InlineData(433, State.Flip, 0x200)]
    public void JumpWinsTheTimerTieAndUsesThePageRelativeVerticalThreshold(int playerY, State next, int vx)
    {
        var body = Fighting();
        for (int i = 0; i < 2; i++)
        {
            Choose(body, 0);
            body.Advance(default);
            body.Advance(new(Marker: 0x80));
        }
        Tick(body, 20);
        Assert.Equal(1, body.JumpWait);
        body.Advance(new(PlayerY: playerY));
        Assert.Equal(next, body.State);
        Assert.Equal(1, body.AttackWait);
        body.Advance(new(PlayerX: 901));
        Assert.Equal(1, body.Animation);
        body.Advance(new(Marker: 0x80));
        Assert.Equal(vx, body.SpeedX);
        Assert.Equal(0x800, body.Upward);
        Assert.Equal(900, body.X);
        body.Advance(default);
        Assert.Equal(0x7A0, body.Upward);
        Assert.Equal(900 * 256 + vx, body.X256);
        Assert.Equal(356 * 256 - 0x7A0, body.Y256);
        if (next == State.Flip)
        {
            body.Advance(new(Marker: 0x80));
            Assert.True(body.Inverted);
        }
        else
        {
            Tick(body, 20);
            Assert.Equal(State.Jump, body.State);
            body.Advance(default);
        }
        Assert.Equal(State.Landing, body.State);
        body.Advance(default);
        var y = body.Y256;
        var landed = body.Advance(new(Ground: !body.Inverted, Ceiling: body.Inverted));
        Assert.Equal(9, landed.Sound.GetValueOrDefault());
        Assert.Equal(4, body.Animation);
        Assert.Equal(y, body.Y256);
        body.Advance(new(Marker: 0x80));
        Assert.Equal(State.Idle, body.State);
    }

    [Theory]
    [InlineData(0x1B)]
    [InlineData(0x20)]
    public void TailBreakWaitsThroughTheLastHitTickThenBlocksFurtherTailAttacks(byte weapon)
    {
        var body = Fighting();
        body.Advance(new(HitHealth: 29, Weapon: weapon));
        Assert.Equal(State.TailBreak, body.State);
        Assert.Equal(119, body.HitWait);
        Tick(body, 119);
        Assert.False(body.TailBroken);
        Assert.True(body.Advance(default).BreakTail);
        Assert.True(body.TailBroken);
        body.Advance(default);
        body.Advance(new(Ground: true));
        body.Advance(new(Marker: 0x80));
        Tick(body, 21); // No random callback needed once the tail is lost.
        Assert.Equal(State.Volley, body.State);
    }

    private static MagnaCentipedeControl Pulling()
    {
        var body = Fighting();
        Choose(body, 2);
        body.Advance(default);
        body.Advance(new(Marker: 0x80));
        Assert.Equal(0x13, body.Animation);
        Assert.True(body.Advance(new(Marker: 0x80)).SpawnPull);
        Assert.Equal(924, body.PullX);
        Assert.Equal(313, body.PullY);
        return body;
    }

    [Fact]
    public void GrabArrivalPrecedesTimeoutAndStruggleCanReleaseBeforeDrain()
    {
        var body = Pulling();
        Tick(body, 119);
        Assert.Equal(1, body.Delay);
        Assert.True(body.Advance(new(CaptiveArrived: true)).Capture);
        Assert.Equal(1, body.EscapeTarget);
        Assert.True(body.Advance(new(Struggle: true)).Release);
        Assert.False(body.Captive);
        Assert.Equal(0, body.DrainCount);
        Assert.Equal(15, body.Animation);

        body = Pulling();
        Tick(body, 119);
        var timeout = body.Advance(default);
        Assert.True(timeout.AdvanceAfterSet);
        Assert.False(body.Captive);
        Assert.Equal(15, body.Animation);
    }

    [Fact]
    public void LosingTheCaptiveBeforeDrainCancelsTheAttack()
    {
        var body = Pulling();
        body.Advance(new(CaptiveArrived: true));
        Tick(body, 59);
        body.NotifyThrowReleased();
        body.Advance(default);
        Assert.Equal(0, body.DrainCount);
        Assert.Equal(10, body.Phase);
        Assert.Equal(15, body.Animation);
        body.Advance(new(Marker: 0x80));
        Assert.Equal(State.Idle, body.State);
    }

    [Fact]
    public void DrainHonorsTheLastStruggleBoundaryThenPulsesAndRequestsTheThrow()
    {
        var body = Pulling();
        body.Advance(new(CaptiveArrived: true));
        Tick(body, 59);
        Assert.False(body.Advance(new(Struggle: true)).Release);
        Assert.Equal(1, body.DrainCount);
        Assert.Equal(17, body.Animation);
        Tick(body, 6);
        Assert.Equal(96, body.Pulse);
        Assert.Equal(0x73, body.Advance(default).Sound.GetValueOrDefault());
        Assert.Equal(112, body.Pulse);
        body.Advance(default);
        Assert.Equal(96, body.Pulse);
        Tick(body, 52);
        Assert.Equal(20, body.Animation);
        Assert.True(body.Advance(new(Marker: 0x40)).SpawnThrow);
        Assert.True(body.Captive);
        body.NotifyThrowReleased();
        Assert.False(body.Captive);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void TeleportResumesBeforeTheTwoDirectionDrawsAndChecksRetryOnlyAfterShrink(byte retry, bool repeat)
    {
        var body = Fighting();
        body.Advance(new(HitHealth: 31));
        Assert.Equal(State.Recoil, body.State);
        body.Advance(default);
        body.Advance(new(Marker: 0x80));
        body.Advance(default);
        body.Advance(new(Ground: true));
        body.Advance(new(Marker: 0x80));
        Tick(body, 2);
        Assert.Equal(State.Teleport, body.State);
        Assert.False(body.WeaponGateClosed);
        Tick(body, 29);
        Assert.True(body.WeaponGateClosed);
        Assert.Equal(1, body.Delay);
        Assert.Equal(0x71, body.Advance(default).Sound.GetValueOrDefault());
        Tick(body, 59);
        var restored = BossSnapshot.Restore(body);

        foreach (var c in new[] { body, restored })
        {
            var draws = new Queue<byte>(new byte[] { 2, 0, retry });
            var last = c.Advance(new(CameraLeft: 256, CameraTop: 512), draws.Dequeue);
            Assert.Equal(2026, last.TransformScaleX);
            Assert.True(c.Hidden);
            Assert.Single(draws);
            Assert.Equal(384, c.X);
            Assert.Equal(624, c.Y);
            Assert.Equal(-1024, c.SpeedX);
            Assert.Equal(1024, c.Upward);
            c.Advance(default);
            Assert.Equal(380, c.X);
            Assert.Equal(620, c.Y);
            c.Advance(new(Ceiling: true));
            Assert.True(c.Inverted);
            Assert.False(c.Hidden);
            Tick(c, 30);
            Assert.Equal(256, c.ScaleX);
            c.Advance(default, draws.Dequeue);
            Assert.Empty(draws);
            Assert.Equal(repeat ? State.Teleport : State.Idle, c.State);
            Assert.Equal(1, repeat ? c.Delay : c.AttackWait);
        }
    }

    [Theory]
    [InlineData(5)]
    [InlineData(12)]
    public void DefeatRequiresTheHostSequenceAndCommitsTheCorrectRouteOnlyOnce(int stage)
    {
        var body = Fighting(stage);
        Assert.True(body.Advance(new(HitHealth: 0) { HitFacingRight = stage == 5 }).BeginDefeat);
        Assert.Equal(State.Defeat, body.State);
        Assert.Equal(stage == 5, body.FacingRight);
        Assert.False(body.Inverted);
        Assert.Equal(0x12, body.Animation);
        Assert.False(body.Advance(default).CompleteStage);
        var result = body.Advance(new(DefeatComplete: true));
        Assert.Equal(stage == 5, result.CompleteStage);
        Assert.Equal(stage == 12, result.CompleteRematch);
        Assert.Equal(State.Retired, body.State);
        var repeated = body.Advance(new(DefeatComplete: true));
        Assert.False(repeated.CompleteStage || repeated.CompleteRematch);
    }

    [Theory]
    [InlineData(31, 4, 23)]
    [InlineData(24, 0, 23)]
    [InlineData(24, 1, 23)]
    [InlineData(24, 3, 22)]
    public void ContactPassUsesTheNewPositionBeforeTheHitTimerTicks(byte before, byte weapon, byte after)
    {
        var body = Fighting();
        body.Advance(new(HitHealth: before));
        body.Advance(new(PlayerX: 901));
        var hit = body.Advance(default, resolveContacts: () =>
        {
            Assert.Equal(899, body.X);
            Assert.Equal((356 << 8) - 0x2D1, body.Y256);
            Assert.Equal(88, body.HitWait);
            return (after, weapon);
        });
        Assert.True(hit.HitSound);
        // Stage 05, $04:ACFD sets 90 before the same visit decrements the timer.
        Assert.Equal(89, body.HitWait);
        Assert.Equal(after, body.Health);
        Assert.Equal(State.Recoil, body.State);
    }
}
