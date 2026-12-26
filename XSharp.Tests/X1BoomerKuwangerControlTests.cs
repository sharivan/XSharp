using XSharp.Bosses.X1;
using Xunit;

namespace XSharp.Tests;

public sealed class X1BoomerKuwangerControlTests
{
    private static readonly KuwangerInput Room = new(1100, 128, 1024);

    private static KuwangerEvent Tick(BoomerKuwangerControl control, KuwangerInput room, ushort roll = 0) =>
        control.Advance(room, () => roll);

    private static void Run(BoomerKuwangerControl control, KuwangerInput room, int count)
    {
        for (int i = 0; i < count; i++)
            Tick(control, room);
    }

    private static BoomerKuwangerControl Ready()
    {
        var control = new BoomerKuwangerControl(1200, 24);
        Run(control, Room, 60 + 1 + 28 + 45 + 28 + 48);
        Run(control, Room with { OddFrame = true }, 32);
        Run(control, Room, 30);
        Assert.Equal(KuwangerPhase.StartDash, control.Phase);
        return control;
    }

    [Theory]
    [InlineData(false, 28, 19, 42)]
    [InlineData(true, 27, 15, 28)]
    public void CatchDuringRecoilRestoresTheHornAtTheSamePoseAge(bool extended, int away, int restored, int pose)
    {
        var body = AfterShortDash(7);
        Run(body, Room, 59);
        Tick(body, Room with { Damage = 1, ExtendedHurt = extended });
        Run(body, Room, 3);
        Assert.Equal(away, body.Animation);
        for (int i = 0; i < 200 && !body.HornCaught; i++)
            body.AdvanceHorn(Room.PlayerX, Room.PlayerY);
        Assert.True(body.HornCaught);
        Tick(body, Room);
        Assert.Equal((restored, 4), (body.Animation, body.AnimationAge));
        Assert.Equal(pose, KuwangerAnimation.Pose(body.Animation, body.AnimationAge));
    }

    [Fact]
    public void WeaponPassSeesMovementBeforeResolvingTheHit()
    {
        var body = Ready();
        Tick(body, Room);
        Run(body, Room, 6);
        Assert.Equal(KuwangerPhase.Dash, body.Phase);
        int before = body.X;
        var events = body.Advance(Room, () => 0, input =>
        {
            Assert.Equal(before - 4, body.X);
            return input with { Damage = 3, HitFromRight = true, ExtendedHurt = true };
        });
        Assert.Equal(KuwangerEvent.Hit, events);
        Assert.Equal((29, 24, 59), (body.Health, body.Timer, body.Invulnerability));
        Assert.True(body.FacingRight);
    }

    [Fact]
    public void HiddenWarpSuppressesTheWeaponPassUntilAnEligibleWeaponIsEquipped()
    {
        var body = AfterShortDash(8);
        Run(body, Room, 9);
        Assert.True(body.Hidden);
        int visits = 0;
        KuwangerInput Check(KuwangerInput input) { visits++; return input with { Damage = 3 }; }
        body.Advance(Room, () => 0, Check);
        Assert.Equal(0, visits);
        Assert.False(body.CanTouch);
        var hit = body.Advance(Room with { CanHitHidden = true }, () => 0, Check);
        Assert.Equal((1, 29), (visits, body.Health));
        Assert.Equal(KuwangerEvent.Hit, hit);
        Assert.False(body.CanTouch);
    }

    [Fact]
    public void AdmissionCountsInitialUpdateAndDistinguishesFortressFromClearedTower()
    {
        var control = new BoomerKuwangerControl(1200, 24);
        var cleared = Room with { Cleared = true };
        Assert.Equal(KuwangerEvent.SkipClearedRoom | KuwangerEvent.Retire, Tick(control, cleared));
        Assert.Equal(KuwangerPhase.Gone, control.Phase);

        control = new BoomerKuwangerControl(1200, 24);
        Assert.Equal(KuwangerEvent.LockPlayer, Tick(control, cleared with { Fortress = true }));
        Run(control, Room, 58);
        Assert.Equal(1, control.Timer);
        Tick(control, Room);
        Assert.Equal(KuwangerPhase.Arrival, control.Phase);
        Tick(control, Room);
        Assert.Equal((1040, 24, 4096, -4096, 24), (control.X, control.Y, control.Horizontal, control.Upward, control.Animation));
        Run(control, Room, 6);
        Assert.Equal(1136, control.X);
        Tick(control, Room);
        Assert.Equal((1056, 6), (control.X, control.Timer));
        Run(control, Room, 21);
        Assert.Equal((1136, KuwangerPhase.Descent), (control.X, control.Phase));
        Run(control, Room, 45);
        Assert.Equal((152, KuwangerPhase.FinalSweep), (control.Y, control.Phase));
        Run(control, Room, 28 + 48);
        Assert.Equal((1232, 152, 0, 48), (control.X, control.Y, control.Health, control.AnimationAge));
        Tick(control, Room);
        Assert.Equal(0, control.Health);
        Run(control, Room with { OddFrame = true }, 32);
        Assert.Equal((32, 30), (control.Health, control.Timer));
        Run(control, Room, 29);
        Assert.Equal(KuwangerEvent.UnlockPlayer, Tick(control, Room));
    }

    [Theory]
    [InlineData(127, 5, 32)]
    [InlineData(127, 6, 8)]
    [InlineData(128, 5, 8)]
    [InlineData(128, 6, 33)]
    public void DashUsesBothDistanceAndRandomCutoffs(int distance, int roll, int expected)
    {
        var control = Ready();
        var input = Room with { PlayerX = control.X - distance };
        Tick(control, input, (ushort) roll);
        Assert.Equal((13, -1024, expected), (control.Animation, control.Horizontal, control.Timer));
        Run(control, input, 5);
        Assert.Equal(KuwangerEvent.RequestTrail, Tick(control, input));
        Assert.Equal(1232, control.X);
        Tick(control, input);
        Assert.Equal((1228, expected - 1), (control.X, control.Timer));
        Tick(control, input with { WallX = 1226 });
        Assert.Equal((1226, 20, KuwangerPhase.Rest), (control.X, control.Timer, control.Phase));
    }

    private static BoomerKuwangerControl AfterShortDash(ushort choice)
    {
        var control = Ready();
        Run(control, Room, 1 + 6 + 8 + 19);
        Assert.Equal((1200, 1), (control.X, control.Timer));
        Tick(control, Room, choice);
        return control;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ThrowHasOneAllocationOpportunityAndASeparateReturnClock(bool free)
    {
        var control = AfterShortDash(7);
        var input = Room with { HornSlotFree = free };
        Tick(control, input);
        Assert.Equal(21, control.Animation);
        Run(control, input, 37);
        Assert.False(control.HornAway);
        Assert.Equal(free ? KuwangerEvent.SpawnHorn : KuwangerEvent.None, Tick(control, input));
        Assert.Equal(free, control.HornAway);
        Assert.Equal(KuwangerEvent.None, Tick(control, Room));
        Run(control, Room, 19);
        Assert.Equal(KuwangerPhase.ThrowRecovery, control.Phase);
        Assert.Equal(free ? 25 : 0, control.Animation);
        Assert.Equal(free, control.HornAway);
        if (!free)
            return;

        control.AdvanceHorn(1100, 128);
        Assert.Equal((1200 << 8, 128 << 8, -1024, 0, 40),
            (control.HornX, control.HornY, control.HornHorizontal, control.HornUpward, control.Outbound));
        for (int i = 0; i < 40; i++)
            control.AdvanceHorn(1100, 128);
        Assert.Equal((1040 << 8, 0, (byte) 24), (control.HornX, control.Outbound, control.Heading));
        var restored = control.Snapshot();
        control.AdvanceHorn(1100, 128);
        Assert.Equal((byte) 23, control.Heading);
        Assert.Equal((byte) 24, restored.Heading);
        restored.AdvanceHorn(1200, 200);
        Assert.Equal((control.HornX, control.HornY, control.Heading), (restored.HornX, restored.HornY, restored.Heading));
        for (int i = 0; i < 200; i++)
            control.AdvanceHorn(1100, 128);
        Assert.True(control.HornAway);
        Tick(control, Room);
        Assert.False(control.HornAway);
        Assert.Equal(0, control.Animation);
    }

    [Fact]
    public void WarpUsesFadeCountdownAndSnapsOnlyAfterMoving()
    {
        var control = AfterShortDash(8);
        Tick(control, Room, 0);
        Assert.Equal((1128, -2048, 20), (control.WarpTarget, control.Horizontal, control.Animation));
        Run(control, Room, 7);
        Assert.False(control.Hidden);
        Tick(control, Room);
        Assert.True(control.Hidden);
        Assert.Equal(19, control.Flicker);
        Run(control, Room, 19);
        Assert.Equal(KuwangerPhase.FadeOut, control.Phase);
        Tick(control, Room);
        Assert.Equal((KuwangerPhase.Warp, 1200), (control.Phase, control.X));
        Run(control, Room, 8);
        Assert.Equal(1136, control.X);
        Tick(control, Room);
        Assert.Equal((1128, 19, KuwangerPhase.FadeIn), (control.X, control.Flicker, control.Phase));
        Run(control, Room, 20);
        Assert.False(control.Hidden);
        Assert.Equal((8, KuwangerPhase.WarpRecovery), (control.Timer, control.Phase));
    }

    [Fact]
    public void GrabChecksBothReachLimitsAndWaitsForCeiling()
    {
        var control = Ready();
        var near = Room with { PlayerX = control.X - 32, Grounded = true };
        Tick(control, near);
        Tick(control, near);
        Assert.Equal(KuwangerPhase.WindUp, control.Phase);
        near = near with { PlayerX = control.X - 31 };
        Tick(control, near);
        Assert.Equal(KuwangerPhase.StartGrab, control.Phase);
        Tick(control, near);
        Run(control, near, 4);
        var miss = control.Snapshot();
        Tick(miss, near with { PlayerX = control.X - 40 });
        Assert.Equal(KuwangerPhase.Toss, miss.Phase);
        Assert.Equal(KuwangerEvent.GrabPlayer | KuwangerEvent.PinPlayer,
            Tick(control, near with { PlayerX = control.X - 39 }));
        Assert.Equal(1200, control.PinX);
        Run(control, near, 20);
        Assert.Equal(5, control.AnimationAge);
        Run(control, near, 13);
        Assert.Equal(KuwangerEvent.PinPlayer | KuwangerEvent.LiftPlayer, Tick(control, near));
        Assert.Equal(KuwangerEvent.CeilingHit, Tick(control, near with { AtCeiling = true }));
        Assert.Equal(KuwangerEvent.None, Tick(control, near with { AtCeiling = true }));
    }

    [Fact]
    public void Column1BDefeatsDuringImmunityWithoutRestartingHurt()
    {
        var control = Ready();
        Assert.Equal(KuwangerEvent.Hit, Tick(control, Room with { Damage = 1 }));
        Assert.Equal((31, 16, 59), (control.Health, control.Timer, control.Invulnerability));

        // An ordinary lethal amount remains blocked. Row $05 returns $7F only for column $1B.
        Assert.Equal(KuwangerEvent.None, Tick(control, Room with { Damage = 32 }));
        Assert.Equal((31, 15, 58), (control.Health, control.Timer, control.Invulnerability));

        var lethal = Room with { Damage = 0x7F, ExtendedHurt = true };
        Assert.Equal(KuwangerEvent.StartDefeat, Tick(control, lethal));
        Assert.Equal(KuwangerPhase.Defeat, control.Phase);
        Assert.Equal((0, 14, 57), (control.Health, control.Timer, control.Invulnerability));
        Assert.Equal(0, control.AnimationAge);
        Assert.Equal(27, KuwangerAnimation.Pose(control.Animation, control.AnimationAge));
        for (int age = 1; age <= 3; age++)
        {
            Assert.Equal(KuwangerEvent.None, Tick(control, lethal));
            Assert.Equal(age, control.AnimationAge);
            Assert.Equal(age < 3 ? 27 : 28, KuwangerAnimation.Pose(control.Animation, control.AnimationAge));
        }
        Assert.Equal(KuwangerEvent.Retire, Tick(control, lethal with { DefeatFinished = true }));
        Assert.Equal(3, control.AnimationAge);
    }

    [Fact]
    public void Column1BStillRequiresHiddenWeaponAccessAndTriggersHurtWhenExposed()
    {
        var control = AfterShortDash(8);
        Tick(control, Room);
        Run(control, Room, 8);
        Assert.True(control.Hidden);

        var lethal = Room with { Damage = 0x7F };
        Assert.Equal(KuwangerEvent.None, Tick(control, lethal));
        Assert.Equal(32, control.Health);
        Assert.Equal(KuwangerEvent.Hit | KuwangerEvent.StartDefeat,
            Tick(control, lethal with { CanHitHidden = true }));
        Assert.Equal((0, 59), (control.Health, control.Invulnerability));
    }

    [Fact]
    public void HurtCountsTheHitForImmunityAndRequestsDefeatOnlyOnce()
    {
        var control = Ready();
        var hit = Room with { Damage = 16, HitFromRight = true };
        Assert.Equal(KuwangerEvent.Hit, Tick(control, hit));
        Assert.Equal((16, 16, 59), (control.Health, control.Timer, control.Invulnerability));
        Run(control, hit, 15);
        Assert.Equal((1202, 16, 1), (control.X, control.Health, control.Timer));
        var draws = new Queue<ushort>([5, 7]);
        control.Advance(Room, draws.Dequeue);
        Assert.Empty(draws);
        Assert.Equal((1200, 13, KuwangerPhase.StartWarp), (control.X, control.Repeats, control.Phase));

        control = Ready();
        Assert.Equal(KuwangerEvent.Hit | KuwangerEvent.StartDefeat, Tick(control, hit with { Damage = 32 }));
        Assert.Equal(KuwangerEvent.None, Tick(control, hit));
        Assert.Equal(KuwangerEvent.Retire, Tick(control, hit with { DefeatFinished = true }));
        Assert.Equal(KuwangerPhase.Gone, control.Phase);
    }
}
