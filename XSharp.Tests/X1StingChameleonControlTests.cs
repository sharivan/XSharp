using Xunit;
using Boss = XSharp.Bosses.X1.StingChameleonControl;
using Phase = XSharp.Bosses.X1.StingChameleonControl.Phase;

namespace XSharp.Tests;

public sealed class X1StingChameleonControlTests
{
    private static readonly Boss.Input Player = new(128, 192);
    private static byte Unexpected() => throw new InvalidOperationException("Unexpected RNG draw.");

    private static Boss.Result Advance(Boss boss, int count, Boss.Input? input = null)
    {
        Boss.Result result = default;
        for (int i = 0; i < count; i++)
            result = boss.Step(input ?? Player, Unexpected);
        return result;
    }

    private static Boss Ready(int x = 128, bool refight = false)
    {
        var boss = new Boss(x, 64);
        Advance(boss, 240, Player with { Refight = refight });
        Advance(boss, 1, Player with { Grounded = true, ResolvedY = 192 << 8 });
        Advance(boss, 16 + 172 + 63 + 16 + 1);
        Assert.Equal(Phase.Choose, boss.State);
        return boss;
    }

    [Fact]
    public void AdmissionAndHealthFillConsumeTheFirstTickAndPauseThePose()
    {
        var cleared = new Boss(128, 64);
        Assert.False(Advance(cleared, 1, Player with { AlreadyCleared = true }).LockPlayer);
        Assert.Equal(Phase.Removed, cleared.State);

        var boss = new Boss(128, 64);
        var first = Player with { AlreadyCleared = true, Refight = true };
        Assert.True(Advance(boss, 1, first).LockPlayer);
        Assert.Equal(59, boss.Timer);
        Advance(boss, 58);
        Assert.Equal(Phase.Delay, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.Hover, boss.State);
        Assert.Equal(3, boss.Script);
        Advance(boss, 30);
        Assert.Equal(-128, boss.Upward);
        Assert.Equal(64 << 8, boss.RawY);
        Advance(boss, 59);
        Assert.Equal((93 << 8) + 128, boss.RawY);
        Advance(boss, 1);
        Assert.Equal(Phase.Appear, boss.State);
        Assert.Equal(94, boss.Y);
        Advance(boss, 90);
        Assert.Equal(Phase.EntryFall, boss.State);
        Assert.Equal(17, boss.Script);
        Advance(boss, 1);
        Assert.Equal(-64, boss.Upward);
        Assert.Equal((94 << 8) + 64, boss.RawY);
        Advance(boss, 1, Player with { Grounded = true });
        Assert.Equal(6, boss.Script);
        Advance(boss, 16 + 171);
        Assert.Equal(Phase.Pose, boss.State);
        Assert.Equal(5, boss.Script);
        Advance(boss, 1);
        Assert.Equal(Phase.Fill, boss.State);
        Advance(boss, 62);
        Assert.Equal(31, boss.Health);
        Assert.Equal(172, boss.ScriptTicks);
        Advance(boss, 1);
        Assert.Equal(32, boss.Health);
        Advance(boss, 16);
        Assert.Equal(Phase.Release, boss.State);
        Assert.Equal(30, boss.Timer);
        Assert.True(Advance(boss, 1).ReleasePlayer);
        Assert.Equal(29, boss.Timer);
        Assert.Equal(0, boss.Script);
    }

    [Theory]
    [InlineData(128, 3, 640, 1856, 64)]
    [InlineData(129, 3, -648, 1856, 64)]
    [InlineData(128, 4, 512, 1427, 48)]
    [InlineData(129, 4, -520, 1427, 48)]
    public void JumpUsesInclusiveRoomCenterAndTestsVelocityAfterGravity(
        int x, byte draw, int vx, int vy, int gravity)
    {
        var boss = Ready(x);
        boss.Step(Player, () => draw);
        Assert.Equal(vx, boss.Horizontal);
        Assert.Equal(vy, boss.Upward);
        Assert.Equal(gravity, boss.Gravity);
        Assert.Equal(x <= 128, boss.FacingRight);
        Assert.Equal(1, boss.Script);
        Advance(boss, 29);
        Assert.Equal(draw < 4 ? Phase.VolleyJump : Phase.RainJump, boss.State);
        Assert.Equal(vy - 29 * gravity, boss.Upward);
        Advance(boss, 1);
        Assert.Equal(draw < 4 ? Phase.Hang : Phase.StartRain, boss.State);
        Assert.Equal((x << 8) + vx * 30, boss.RawX);
        Assert.Equal((192 << 8) - vy * 30 + gravity * 465, boss.RawY);
        Assert.Equal(vy - 30 * gravity, boss.Upward);
    }

    private static Boss StartVolley()
    {
        var boss = Ready();
        boss.Step(Player, () => 3);
        Advance(boss, 30 + 12 + 1);
        Assert.Equal(Phase.Volley, boss.State);
        Assert.Equal(8, boss.Script);
        return boss;
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    [InlineData(3, 3)]
    public void VolleyConsumesOneMarkerEvenWhenSlotsRunOut(int slots, int attempts)
    {
        var boss = StartVolley();
        var target = Player with { PlayerX = boss.X, FreeProjectileSlots = slots };
        Assert.Equal(0, Advance(boss, 7, target).ShotAttempts);
        var fire = Advance(boss, 1, target);
        Assert.Equal(attempts, fire.ShotAttempts);
        Assert.Equal(slots, fire.Shots.Count);
        Assert.Equal(0, Advance(boss, 1, target).ShotAttempts);
        if (slots > 0)
        {
            var shot = fire.Shots.Spawn(0, true, 0, 0, Unexpected)!;
            Assert.Equal(boss.X << 8, shot.RawX);
            Assert.Equal((boss.Y + 48) << 8, shot.RawY);
            Assert.Equal(-456, shot.Horizontal);
            Assert.Equal(-914, shot.Upward);
            int x = shot.RawX;
            Assert.True(shot.Step(true, false));
            Assert.Equal(x - 456, shot.RawX);
            Assert.True(shot.Removed);
            Assert.False(shot.Step(true, true));
        }
        if (slots == 3)
        {
            Assert.Equal(0, fire.Shots.Spawn(1, true, 0, 0, Unexpected)!.Horizontal);
            Assert.Equal(456, fire.Shots.Spawn(2, true, 0, 0, Unexpected)!.Horizontal);
        }
    }

    private static Boss EndVolley(byte exit)
    {
        var boss = StartVolley();
        Advance(boss, 24 + 31);
        var draws = new Queue<byte>([12, exit]);
        boss.Step(Player, draws.Dequeue);
        Assert.Empty(draws);
        return boss;
    }

    [Fact]
    public void VolleyRepeatsAtMostThreeTimesAndConsumesTheExitDrawOnlyOnExit()
    {
        var boss = StartVolley();
        for (int i = 1; i <= 3; i++)
        {
            Advance(boss, 24 + 31);
            Assert.Equal(Phase.VolleyRest, boss.State);
            var draws = new Queue<byte>();
            draws.Enqueue(11);
            if (i == 3)
                draws.Enqueue(2);
            boss.Step(Player, draws.Dequeue);
            Assert.Empty(draws);
            Assert.Equal(i == 3 ? Phase.Choose : Phase.Volley, boss.State);
        }
    }

    [Theory]
    [InlineData(79, true)]
    [InlineData(80, false)]
    public void GroundTongueUsesInclusiveBoundsAndFourContactTicks(int dx, bool hit)
    {
        var boss = EndVolley(2);
        Advance(boss, 1);
        Assert.Equal(Phase.Fall, boss.State);
        Advance(boss, 1, Player with { Grounded = true, ResolvedY = 192 << 8 });
        var target = new Boss.Input(boss.X - dx, 190, Hurtbox: new Boss.PlayerBox());
        Advance(boss, 1, target);
        Assert.Equal(hit ? Phase.StartTongue : Phase.Land, boss.State);
        if (!hit)
            return;
        Advance(boss, 1, target);
        Assert.Equal(7, boss.Script);
        Assert.Equal(0, Advance(boss, 16, target).TongueContact);
        for (int i = 0; i < 4; i++)
            Assert.Equal(1, Advance(boss, 1, target).TongueContact);
        Assert.Equal(0, Advance(boss, 1, target).TongueContact);
        Advance(boss, 35 + 56 * 2, target);
        Assert.Equal(Phase.Choose, boss.State);
    }

    private static Boss Route(byte draw)
    {
        var boss = EndVolley(3);
        Assert.Equal(Phase.StartCloak, boss.State);
        Assert.False(Advance(boss, 1).BodyContact);
        Advance(boss, 32);
        Assert.Equal(Phase.Fade, boss.State);
        Advance(boss, 1);
        Assert.Equal(32, boss.Timer);
        Advance(boss, 32, Player with { OddFrame = true, WeaponDamage = 32 });
        Assert.Equal(32, boss.Health);
        Advance(boss, 60);
        Assert.Equal(Phase.ChooseRoute, boss.State);
        boss.Step(Player, () => draw);
        return boss;
    }

    [Fact]
    public void DiagonalRouteStopsOnCollisionBeforeTwoRevealIntervals()
    {
        var boss = Route(5);
        Assert.Equal(Phase.Diagonal, boss.State);
        Assert.True(boss.Horizontal < 0);
        Advance(boss, 1, Player with { Blocked = true, ResolvedX = 180 << 8 });
        Assert.Equal(180, boss.X);
        Assert.Equal(Phase.RevealForVolley, boss.State);
        Advance(boss, 63);
        Assert.True(boss.Hidden);
        Assert.True(Advance(boss, 1).BodyContact);
        Assert.Equal(Phase.StartVolley, boss.State);
        Assert.False(boss.Hidden);
        Assert.Equal(32, boss.Health);
    }

    [Theory]
    [InlineData(3, 4, 5)]
    [InlineData(3, 5, 6)]
    [InlineData(0, 10, 11)]
    [InlineData(0, 255, 106)] // The first candidate wraps to zero, then 362² mod 65536 passes.
    public void DiagonalTimerRetainsStrictSquareComparisonAndLowByte(int dx, int dy, int expected)
        => Assert.Equal(expected, (int) Boss.TravelTimer(dx, dy));

    [Fact]
    public void PursuitKeepsFirstMatchingTongueDirectionAcrossAnEmptyRetarget()
    {
        var boss = Route(6);
        Assert.Equal(Phase.PursuitWait, boss.State);
        Advance(boss, 32);
        var target = new Boss.Input(boss.X - 32, boss.Y + 24, Hurtbox: new Boss.PlayerBox());
        Advance(boss, 1, target);
        Assert.Equal(Phase.RevealForTongue, boss.State);
        Assert.Equal(32, boss.Timer);
        Advance(boss, 31, target);
        Assert.True(boss.Hidden);
        Assert.Equal(1, boss.Timer);
        // On visit 32 even the final aim uses a player hurtbox. A miss
        // changes facing but must not erase the direction recorded at entry.
        Advance(boss, 1, new Boss.Input(boss.X + 90, boss.Y + 90, Hurtbox: new Boss.PlayerBox()));
        Assert.Equal(Phase.StartTongue, boss.State);
        Assert.False(boss.Hidden);
        Assert.True(boss.FacingRight);
        Advance(boss, 1);
        Assert.Equal(Phase.AirTongue, boss.State);
        Assert.Equal(12, boss.Script);
        Assert.Equal(0, Advance(boss, 7).TongueContact);
        Assert.Equal(1, Advance(boss, 1).TongueContact);
        Assert.Equal(2, Advance(boss, 2).TongueContact);
        Assert.Equal(0, Advance(boss, 4).TongueContact);
        Advance(boss, 7);
        boss.Step(Player, () => 8);
        Assert.Equal(Phase.StartCloak, boss.State);
    }

    [Fact]
    public void PursuitReplacesDirectionOnlyOnTheLastRetestBeforeAirTongue()
    {
        var boss = Route(6);
        Advance(boss, 32);
        Advance(boss, 1, new Boss.Input(boss.X + 29, boss.Y + 32, Hurtbox: new Boss.PlayerBox()));
        Assert.Equal(Phase.RevealForTongue, boss.State);
        Advance(boss, 31);
        Advance(boss, 1, new Boss.Input(boss.X - 52, boss.Y - 18, Hurtbox: new Boss.PlayerBox()));
        Assert.False(boss.FacingRight);
        Assert.Equal(Phase.StartTongue, boss.State);
        Advance(boss, 1);
        Assert.Equal(Phase.AirTongue, boss.State);
        Assert.Equal(15, boss.Script);
    }

    [Fact]
    public void ThreeUnsuccessfulPursuitsReturnToFallingAfterOneExitUpdate()
    {
        var boss = Route(6);
        Advance(boss, 3 * (32 + 32));
        Assert.Equal(Phase.RevealToFall, boss.State);
        Advance(boss, 32);
        Assert.Equal(Phase.EndCloak, boss.State);
        Assert.True(boss.Hidden);
        Advance(boss, 1);
        Assert.Equal(Phase.Choose, boss.State);
        Assert.False(boss.Hidden);
        Advance(boss, 1);
        Assert.Equal(Phase.Fall, boss.State);
    }

    private static Boss Rain(byte draw)
    {
        var boss = Ready();
        boss.Step(Player, () => 4);
        Advance(boss, 30 + 1 + 31);
        Assert.Equal(Phase.RainWait, boss.State);
        boss.Step(Player, () => draw);
        Assert.Equal(Phase.Rain, boss.State);
        return boss;
    }

    [Fact]
    public void RainAllocatesOnFirstAdvanceAndEveryNewFrameThenWaitsForExitPose()
    {
        var boss = Rain(0);
        Assert.Equal(60, boss.Timer);
        var room = Player with { FreeProjectileSlots = 1 };
        var first = Advance(boss, 1, room);
        Assert.Equal(1, first.Shots.Count);
        Assert.Null(first.Shots.Spawn(0, false, 1000, 256, Unexpected));
        var draws = new Queue<byte>([255, 1]);
        var spike = first.Shots.Spawn(0, true, 1000, 256, draws.Dequeue)!;
        Assert.Empty(draws);
        Assert.Equal(0x7B, spike.Cue);
        Assert.Equal(1255 << 8, spike.RawX);
        Assert.Equal(264 << 8, spike.RawY);
        Assert.True(spike.Step(true, true));
        Assert.Equal(448, spike.Upward);
        Assert.Equal((264 << 8) - 448, spike.RawY);
        Assert.False(spike.Step(false, true));
        Assert.True(spike.Removed);
        Assert.Equal((264 << 8) - 448, spike.RawY);
        for (int i = 2; i <= 63; i++)
            Assert.Equal(i % 8 == 0 ? 1 : 0, Advance(boss, 1, room).Shots.Count);
        Assert.Equal(Phase.Rain, boss.State);
        Assert.Equal(0, Advance(boss, 1, room).ShotAttempts);
        Assert.Equal(Phase.RainRest, boss.State);
        Advance(boss, 32);
        Assert.Equal(Phase.StartCloak, boss.State);
    }

    [Fact]
    public void SnapshotPreservesNextRainMarkerAndTheRemainingTimer()
    {
        var boss = Rain(255);
        Assert.Equal(187, boss.Timer);
        Advance(boss, 7);
        var restored = BossSnapshot.Restore(boss);
        for (int i = 0; i < 190; i++)
        {
            var room = Player with { FreeProjectileSlots = 1 };
            var a = Advance(boss, 1, room);
            var b = Advance(restored, 1, room);
            Assert.Equal(a.Shots, b.Shots);
            Assert.Equal((boss.State, boss.Timer, boss.Script, boss.ScriptTicks, boss.RawX, boss.RawY, boss.Upward),
                (restored.State, restored.Timer, restored.Script, restored.ScriptTicks, restored.RawX, restored.RawY, restored.Upward));
        }
    }

    [Theory]
    [InlineData(59)]
    [InlineData(1)]
    public void Column1BDefeatsDuringCutterRecoveryBeforeTheTimerDecrements(int remaining)
    {
        var boss = Ready(refight: true);
        boss.Step(Player with { WeaponDamage = 3, BoomerangCutter = true }, () => 4);
        Advance(boss, 59 - remaining);
        Assert.Equal(remaining, boss.HitTimer);

        var hit = Advance(boss, 1, Player with { WeaponDamage = 0x7F });

        Assert.True(hit.BeginDefeat);
        Assert.False(hit.BodyContact);
        Assert.Equal(Phase.Defeat, boss.State);
        Assert.Equal(0, boss.Health);
        Assert.Equal(21, boss.Script);
        Assert.Equal(remaining, boss.HitTimer);
        Assert.Equal(0, boss.ScriptTicks);
        Assert.False(Advance(boss, 1).BeginDefeat);
        Assert.Equal(1, boss.ScriptTicks);
        var restored = BossSnapshot.Restore(boss);
        Assert.False(Advance(restored, 59).EndRefight);
        Assert.Equal(60, restored.ScriptTicks);
        Assert.Equal(remaining, restored.HitTimer);
        Assert.True(Advance(restored, 1, Player with { DefeatComplete = true }).EndRefight);
        Assert.Equal(60, restored.ScriptTicks);
    }

    [Fact]
    public void RecoveryStillBlocksOrdinaryLethalDamageAndIgnoresADeadPlayersColumn1B()
    {
        var boss = Ready();
        boss.Step(Player with { WeaponDamage = 3, BoomerangCutter = true }, () => 4);
        Assert.False(Advance(boss, 1, Player with { WeaponDamage = 32 }).BeginDefeat);
        Assert.False(Advance(boss, 1, Player with { WeaponDamage = 0x7F, PlayerAlive = false }).BeginDefeat);
        Assert.Equal(29, boss.Health);
        Assert.Equal(57, boss.HitTimer);
    }

    [Fact]
    public void Column1BDefeatsOnTheVolleyRevealUpdate()
    {
        var boss = Route(5);
        var hit = Player with { WeaponDamage = 0x7F };
        Advance(boss, 1, Player with { Blocked = true, ResolvedX = 180 << 8 });
        Advance(boss, 62);
        Assert.False(Advance(boss, 1, hit).BodyContact);
        Assert.True(boss.Hidden);
        Assert.Equal(32, boss.Health);
        Assert.True(Advance(boss, 1, hit).BeginDefeat);
        Assert.False(boss.Hidden);
        Assert.Equal(0, boss.Health);
    }

    private sealed class Overlap : Boss.IFrame
    {
        public int Scans { get; private set; }

        public Boss.Input AfterMotion(in Boss.Input input, in Boss.Result result, bool checkWeapons)
        {
            if (!checkWeapons)
                return input;
            Scans++;
            return input with { WeaponDamage = 3, BoomerangCutter = true };
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LastHiddenVisitSkipsTheScanAndRevealCanImmediatelySelectRecoil(bool aimAtTarget)
    {
        var boss = Route(6);
        if (aimAtTarget)
        {
            Advance(boss, 32);
            var target = new Boss.Input(boss.X - 32, boss.Y + 24, Hurtbox: new Boss.PlayerBox());
            Advance(boss, 1, target);
            Assert.Equal(Phase.RevealForTongue, boss.State);
            Advance(boss, 30);
        }
        else
        {
            Advance(boss, 3 * (32 + 32) + 31);
            Assert.Equal(Phase.RevealToFall, boss.State);
        }
        var overlap = new Overlap();
        Assert.False(boss.Step(Player, Unexpected, overlap).BodyContact);
        Assert.True(boss.Hidden);
        Assert.Equal(0, overlap.Scans);
        var reveal = boss.Step(Player, Unexpected, overlap);
        Assert.False(boss.Hidden);
        Assert.Equal(1, overlap.Scans);
        Assert.False(reveal.BodyContact);
        Assert.Equal(29, boss.Health);
        Assert.Equal(59, boss.HitTimer);
        Assert.Equal(Phase.StartRecoil, boss.State);
    }

    [Fact]
    public void RecoveryRequestsBodyContactAt56ThenEveryFourthVisitThroughZero()
    {
        var boss = Ready();
        var result = boss.Step(Player with { WeaponDamage = 3, BoomerangCutter = true }, () => 4);
        for (int remaining = 59; remaining >= 0; remaining--)
        {
            Assert.Equal(remaining, boss.HitTimer);
            Assert.Equal(remaining % 4 == 0, result.BodyContact);
            result = Advance(boss, 1);
        }
        Assert.True(result.BodyContact);
    }

    [Fact]
    public void CutterRecoilAndLethalHitUseSeparateBoundaries()
    {
        var boss = Ready(refight: true);
        var cutter = Player with { WeaponDamage = 3, BoomerangCutter = true };
        boss.Step(cutter, () => 4);
        Assert.Equal(Phase.StartRecoil, boss.State);
        Assert.Equal(59, boss.HitTimer);
        Assert.Equal(29, boss.Health);
        Advance(boss, 1, cutter);
        Assert.Equal(-256, boss.Horizontal);
        Assert.Equal(512, boss.Upward);
        Assert.Equal(2, boss.Script);
        Advance(boss, 1, cutter);
        Assert.Equal(448, boss.Upward);
        Assert.Equal(127, boss.X);
        Advance(boss, 56, cutter);
        Assert.Equal(1, boss.HitTimer);
        Advance(boss, 1, cutter);
        Assert.Equal(0, boss.HitTimer);
        Assert.Equal(29, boss.Health);
        Assert.True(Advance(boss, 1, Player with { WeaponDamage = 29 }).BeginDefeat);
        Assert.Equal(0, boss.Health);
        Assert.Equal(21, boss.Script);
        Assert.Equal(Phase.Defeat, boss.State);
        Assert.False(Advance(boss, 1).EndRefight);
        Assert.True(Advance(boss, 1, Player with { DefeatComplete = true }).EndRefight);
        Assert.Equal(Phase.Removed, boss.State);
    }
}
