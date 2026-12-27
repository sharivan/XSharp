using XSharp.Bosses.X2;
using Xunit;
using static XSharp.Bosses.X2.CrystalSnailControl;

namespace XSharp.Tests;

public sealed class X2CrystalSnailControlTests
{
    private static readonly Input Room = new(100, 100, 0, Grounded: true);

    private static byte NoDraw() => throw new InvalidOperationException("Unexpected RNG draw.");
    private static byte Zero() => 0;
    private static bool Has(Output result, Request request) => (result.Requests & request) != 0;

    private static void Reach(CrystalSnailControl boss, Phase phase, Input input, Func<byte> random)
    {
        for (int n = 0; n < 1000 && boss.State != phase; n++)
            boss.Advance(input, random);
        Assert.Equal(phase, boss.State);
    }

    private static CrystalSnailControl Ready(bool rematch = false)
    {
        var boss = new CrystalSnailControl();
        boss.Advance(Room with { Rematch = rematch }, NoDraw);
        Reach(boss, Phase.Idle, Room, NoDraw);
        Assert.Equal(32, boss.Health);
        return boss;
    }

    [Fact]
    public void ClearedStageSkipsButRematchWaitsAndKeepsTheFirstFallFraction()
    {
        var boss = new CrystalSnailControl();
        Assert.True(Has(boss.Advance(Room with { AlreadyCleared = true }, NoDraw), Request.SkipCleared));
        Assert.Equal(Phase.Retired, boss.State);
        boss = new CrystalSnailControl();
        Assert.True(Has(boss.Advance(Room with { Rematch = true, AlreadyCleared = true }, NoDraw), Request.BeginRoom));
        boss.Advance(Room with { RoomBusy = true }, NoDraw);
        Assert.Equal(Phase.WaitForRoom, boss.State);
        boss.Advance(Room, NoDraw);
        var prepare = boss.Advance(Room with { CameraX = 0x2345, CameraY = 0x0789 }, NoDraw);
        Assert.False(Has(prepare, Request.SweepTerrain));
        Assert.Equal(new Motion(0x3D000, 0x70000, 0, -2048), boss.Position);
        var drop = Room with { Grounded = false };
        boss.Advance(drop, NoDraw);
        Assert.Equal(new Motion(0x3D000, 0x707EA, 0, -1258), boss.Position);
        for (int i = 2; i < 30; i++)
            Assert.False(Has(boss.Advance(drop, NoDraw), Request.SweepTerrain));
        Assert.True(Has(boss.Advance(drop, NoDraw), Request.SweepTerrain));
        boss.Advance(drop with { Corrected = boss.Position with { Upward = 0 } }, NoDraw);
        Assert.Equal(Phase.Brake, boss.State);
        Assert.Equal(22, boss.Position.Upward);
        boss.Advance(drop, NoDraw);
        boss.Advance(drop with { Frame = 7 }, NoDraw);
        Assert.Equal(42, boss.SpinRate);
        boss.Advance(drop with { Frame = 8 }, NoDraw);
        Assert.Equal(41, boss.SpinRate);
    }

    [Fact]
    public void FiveContactsThenRoarMarkerAndOneExtraHealthPeriodBeforeCombat()
    {
        var boss = new CrystalSnailControl();
        Reach(boss, Phase.Bounce, Room, NoDraw);
        for (int i = 4; i >= 0; i--)
        {
            Assert.Equal(0x73, boss.Advance(Room, NoDraw).Cue);
            Assert.Equal(i, boss.BouncesLeft);
        }
        Assert.Equal(Phase.Pause, boss.State);
        for (int i = 0; i < 29; i++)
            boss.Advance(Room, NoDraw);
        Assert.Equal(1, boss.Timer);
        boss.Advance(Room, NoDraw);
        Assert.Equal(8, boss.Animation);
        Reach(boss, Phase.Roar, Room, NoDraw);
        Assert.Equal(1, boss.AnimationAge);
        for (int i = 1; i < 58; i++)
            Assert.Equal(0, boss.Advance(Room, NoDraw).Cue);
        Assert.Equal(0x70, boss.Advance(Room, NoDraw).Cue);
        Assert.Equal(0, boss.Advance(Room, NoDraw).Cue);
        Reach(boss, Phase.Fill, Room, NoDraw);
        for (int i = 0; i < 32; i++)
        {
            boss.Advance(Room, NoDraw);
            Assert.Equal(i, boss.Health);
            Assert.Equal(0x15, boss.Advance(Room, NoDraw).Cue);
        }
        Assert.Equal(32, boss.Health);
        Assert.False(Has(boss.Advance(Room, NoDraw), Request.BeginFight));
        Assert.True(Has(boss.Advance(Room, NoDraw), Request.BeginFight));
        Assert.Equal(Phase.Idle, boss.State);
    }

    [Theory]
    [InlineData(0, Phase.Rise)]
    [InlineData(1, Phase.Hide)]
    public void ReactiveWeaponAllocationAlsoConsumesOneIdleCount(byte roll, Phase expected)
    {
        var boss = Ready();
        boss.Advance(Room, NoDraw);
        boss.Advance(Room with { WeaponSpawned = true }, () => roll);
        Assert.Equal(expected, boss.State);
        Assert.Equal(29, boss.Timer);
    }

    [Fact]
    public void ClosedShellIgnoresDamageAndReactsToANewWeaponPulse()
    {
        var boss = Ready();
        boss.Advance(Room, NoDraw);
        boss.Advance(Room with { WeaponSpawned = true }, () => 1);
        for (int i = 0; i < 30; i++)
            boss.Advance(Room, NoDraw);
        Assert.True(boss.Sheltered);
        Assert.Equal(30, boss.Timer);
        var fire = Room with { WeaponSpawned = true, Damage = new Hit(5, true) };
        boss.Advance(fire, () => 1);
        Assert.Equal(59, boss.Timer);
        Assert.Equal(32, boss.Health);
        boss.Advance(Room with { WeaponSpawned = true }, Zero);
        Assert.False(boss.Sheltered);
        Assert.Equal(8, boss.Animation);
    }

    [Fact]
    public void SaveOneUpdateBeforeVolleyRetainsItsMarkerAndChildOrder()
    {
        var boss = Ready();
        var target = Room with { PlayerX = 300 };
        boss.Advance(target, NoDraw);
        for (int n = 0; n < 29; n++)
            boss.Advance(target, NoDraw);
        Assert.Equal(1, boss.Timer);
        boss.Advance(target, () => 1);
        Assert.Equal(Phase.Volley, boss.State);
        boss.Advance(target, NoDraw);
        for (int n = 0; n < 60; n++)
            Assert.Null(boss.Advance(target, NoDraw).Shots);
        Assert.Equal(60, boss.AnimationAge);

        var copy = BossSnapshot.Restore(boss);
        Assert.Equal(boss.Position, copy.Position);
        foreach (var actor in new[] { boss, copy })
        {
            var result = actor.Advance(target, () => 3);
            Assert.Equal(0x42, result.Cue);
            Assert.Equal(new Burst(245, (ushort) (boss.Position.Y >> 8), true, 1, 0, 3), result.Shots!.Value);
            Assert.Null(actor.Advance(target, NoDraw).Shots);
            Reach(actor, Phase.Idle, target, NoDraw);
        }
    }

    [Theory]
    [InlineData(10, Phase.Dive)]
    [InlineData(9, Phase.SlowTime)]
    public void LowHealthChoosesTheRoomEffectOnlyBelowTen(int health, Phase phase)
    {
        var boss = Ready();
        var input = Room with { ForceRush = true };
        boss.Advance(input with { Damage = new Hit((byte) (32 - health)) }, NoDraw);
        Assert.Equal(59, boss.HurtTicks);
        Assert.Equal(Phase.Recoil, boss.State);
        Reach(boss, Phase.Rise, input, Zero);
        for (int n = 0; n < 30; n++)
            boss.Advance(input, Zero);
        Assert.Equal(16, boss.Timer);
        var start = boss.Position;
        for (int n = 0; n < 16; n++)
            boss.Advance(input, NoDraw);
        Assert.Equal(phase, boss.State);
        Assert.Equal((start.Y - 16 * 1024) & 0xFFFFFF, boss.Position.Y);
        if (phase != Phase.SlowTime)
            return;

        Output tick = default;
        for (int n = 0; n < 180 && !Has(tick, Request.StartSlowTime); n++)
            tick = boss.Advance(input, Zero);
        Assert.True(Has(tick, Request.StartSlowTime));
        Assert.Equal(599, boss.SlowTicks);
        Assert.True(Has(boss.Advance(input with { Frame = 1 }, NoDraw), Request.SlowWorld));
        Assert.False(Has(boss.Advance(input with { Frame = 2 }, NoDraw), Request.SlowWorld));
        boss.Advance(input with { PlayerDown = true }, NoDraw);
        Assert.Equal(0, boss.SlowTicks);
    }

    [Fact]
    public void AlignedDiveAdvancesFourPixelsAndStillMovesOnTimeout()
    {
        var boss = Ready();
        var input = Room with { ForceRush = true, PlayerX = 300, Grounded = false };
        Reach(boss, Phase.Dive, input, Zero);
        for (int n = 0; n < 100 && boss.Step != 4; n++)
            boss.Advance(input, Zero);
        Assert.Equal(4, boss.Step);
        var start = boss.Position;
        var aim = input with { PlayerX = 288, PlayerY = (ushort) (start.Y >> 8) };
        for (int n = 0; n < 100 && boss.Step != 5; n++)
            boss.Advance(aim, NoDraw);
        Assert.Equal(5, boss.Step);
        Assert.Equal(20, boss.Timer);
        Assert.Equal(1024, boss.Position.Horizontal);
        Assert.Equal(0, boss.Position.Upward);
        for (int n = 0; n < 19; n++)
            boss.Advance(aim, NoDraw);
        Assert.Equal(1, boss.Timer);
        boss.Advance(aim, Zero);
        Assert.Equal(Phase.Open, boss.State);
        Assert.Equal(start.X + (80 << 8), boss.Position.X);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(99)]
    public void EarlyFollowUpHitDuringEjectionStillSuppliesARecoveryTarget(int delay)
    {
        var boss = Ready();
        boss.Advance(Room with { Damage = new Hit(3, true) }, NoDraw);
        for (int i = 0; i < delay; i++)
            Assert.False(Has(boss.Advance(Room, NoDraw), Request.SpawnShell));
        var output = boss.Advance(Room with { Damage = new Hit(8) }, NoDraw);
        Assert.True(Has(output, Request.SpawnShell));
        Assert.Equal(21, boss.Health);
        Assert.Equal(Phase.Recoil, boss.State);
        var shell = new Shell((ushort)(boss.Position.X >> 8), true);
        Reach(boss, Phase.RunToShell, Room with { Detached = shell }, NoDraw);
    }

    [Theory]
    [InlineData(-17, false)]
    [InlineData(-16, true)]
    [InlineData(15, true)]
    [InlineData(16, false)]
    public void ShellSeparationAndRecoveryUseTheAsymmetricSixteenPixelWindow(int delta, bool collect)
    {
        var boss = Ready();
        boss.Advance(Room with { Damage = new Hit(2, true) }, NoDraw);
        Assert.Equal(119, boss.HurtTicks);
        Assert.Equal(Phase.Eject, boss.State);
        boss.Advance(Room, NoDraw);
        for (int n = 0; n < 8; n++)
            boss.Advance(Room, NoDraw);
        Assert.True(Has(boss.Advance(Room, NoDraw), Request.EjectionEffect));
        for (int n = 0; n < 89; n++)
            Assert.False(Has(boss.Advance(Room, NoDraw), Request.SpawnShell));
        Assert.True(Has(boss.Advance(Room, NoDraw), Request.SpawnShell));
        Assert.Equal(-1024, boss.Position.Horizontal);
        Assert.True(Has(boss.Advance(Room with { Wall = true }, NoDraw), Request.WallImpact));
        Assert.Equal(28, boss.Health);
        Assert.Equal(Phase.Recoil, boss.State);
        Reach(boss, Phase.Idle, Room, NoDraw);
        var input = Room with { Detached = new Shell((ushort) ((boss.Position.X >> 8) + delta), true) };
        Reach(boss, Phase.RunToShell, input, NoDraw);
        for (int n = 0; n < 18; n++)
            boss.Advance(input, NoDraw);
        Assert.Equal(2, boss.Step);
        Assert.Equal(collect, Has(boss.Advance(input, NoDraw), Request.RemoveShell));
        if (collect)
        {
            boss.Advance(Room, NoDraw);
            Assert.False(boss.Separated);
            Assert.Equal(11, boss.Animation);
            Reach(boss, Phase.SlowTime, Room, Zero);
        }
        else
            Assert.Equal(Phase.RunToShell, boss.State);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LethalEjectionWallImpactKeepsTheLastWeaponDirection(bool right)
    {
        var boss = Ready();
        var eject = new Hit(30, true) { FacingRight = right };
        boss.Advance(Room with { Damage = eject }, NoDraw);
        Assert.Equal(Phase.Eject, boss.State);
        Output tick = default;
        for (int n = 0; n < 110 && !Has(tick, Request.SpawnShell); n++)
            tick = boss.Advance(Room, NoDraw);
        Assert.True(Has(tick, Request.SpawnShell));
        tick = boss.Advance(Room with { Wall = true }, NoDraw);
        Assert.True(Has(tick, Request.WallImpact));
        Assert.True(Has(tick, Request.BeginDefeat));
        Assert.Equal(Phase.Defeat, boss.State);
        Assert.Equal(23, boss.Animation);
        Assert.Equal(right, boss.Right);
    }

    [Theory]
    [InlineData(false, Request.AwardCrystalHunter)]
    [InlineData(true, Request.FinishRematch)]
    public void SharedDefeatCompletionIsRequiredAndAwardedOnlyOnce(bool rematch, Request completion)
    {
        var boss = Ready(rematch);
        var hit = new Hit(32) { FacingRight = rematch };
        Assert.True(Has(boss.Advance(Room with { Damage = hit }, NoDraw), Request.BeginDefeat));
        Assert.Equal(Phase.Defeat, boss.State);
        Assert.Equal(24, boss.Animation);
        Assert.Equal(rematch, boss.Right);
        Assert.Equal(Request.ContinueDefeat, boss.Advance(Room, NoDraw).Requests);
        var done = Room with { DefeatFinished = true };
        Assert.Equal(completion, boss.Advance(done, NoDraw).Requests);
        Assert.Equal(Request.None, boss.Advance(done, NoDraw).Requests);
    }
}
