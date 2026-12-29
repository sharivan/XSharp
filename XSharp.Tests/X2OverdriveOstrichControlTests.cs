using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Boss = XSharp.Bosses.X2.OverdriveOstrichControl;
using State = XSharp.Bosses.X2.OverdriveOstrichControl.State;

namespace XSharp.Tests;

public sealed class X2OverdriveOstrichControlTests
{
    private static Boss.Input Ready => new(200, 100, 48, 0, 1, Grounded: true, MusicEnabled: true);

    private static Boss.Terrain Floor(Vector p) => p.Y >= 100
        ? new(new Vector(p.X, 100), true) : new(p, false);

    private static Boss.Output Tick(Boss boss, Boss.Input? input = null) =>
        boss.Advance(input ?? Ready, Floor, () => throw new InvalidOperationException("Unexpected draw"));

    private static Boss Create(bool rematch = false)
    {
        var boss = new Boss();
        boss.Initialize((100, 90), rematch);
        return boss;
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to verify the reviewed body and tables.";
        }
    }

    [SourceFact]
    public void BodyDispatchAndActionTablesMatchTheSupportedRevision()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 32768 == 512) rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        void Match(int address, int size, string expected)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.AsSpan(offset, size))));
        }
        foreach (var (row, address) in new[] { (0, 0x06F456), (5, 0x06F430), (13, 0x06F5F7) })
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            for (int index = 0; index < 38; index++)
                Assert.Equal(rom[offset + index], XSharp.Bosses.X2.OverdriveOstrich.Response(row, index));
        }
        Match(0x08E6F9, 644, "FAC715DA7035C79562895AC5F4E2CC760BF4DECADCBE80574FC4610CB737A2AB");
        Match(0x08E97D, 2005, "4D49424199743ADB774C9BAE7B8EC1A3D9A9D562DBD3479D382E571A8C5670F4");
        Match(0x08F152, 1404, "C6EC27321EE61C5601B0B9524098B8E4A5C63FCBBAF751AA9610AE2DA8EA4CDD");
        Match(0x06CF06, 90, "ED214B374FD070A0504E6044C9DB3F1971DC07652DDC3695EB0D3D337E5D4982");
        Match(0x2FCC97, 333, "5BFF5228E8D83364415778AB3DAE56767A313208B754C76A4CAB902E37DA776B");
    }

    [Fact]
    public void OpeningOrdersGroundRoomRunnerAndGravityBeforeTheFirstLandingMarker()
    {
        var boss = Create();
        Tick(boss, Ready with { Grounded = false });
        Assert.Equal(State.AwaitPlayer, boss.Mode);
        Assert.Equal(Boss.Request.LockPlayer, Tick(boss, Ready with { PlayerBusy = true }).Room);
        Tick(boss, Ready with { RoomBusy = true });
        Assert.Equal(State.AwaitRoom, boss.Mode);
        var load = Tick(boss);
        Assert.Equal(Boss.Request.LoadIntro, load.Room);
        Assert.Equal(Boss.Emission.OpeningRunner, load.Spawn);
        Assert.Equal(0x27, load.Music);
        Assert.Equal(new Vector(-80, 128), load.SpawnOrigin);
        Assert.Equal(Boss.Emission.None, Tick(boss).Spawn);
        Assert.Equal(State.Approach, boss.Mode);
        Tick(boss, Ready with { ApproachResult = new Boss.Handoff(100, 90, false) });
        Assert.Equal(new Vector(100, 90), boss.Origin);
        Assert.Equal(new Vector(0, 3), boss.Velocity);
        Assert.Equal(42, boss.Frame);
        Tick(boss);
        Assert.Equal(new Vector(100, 93.25), boss.Origin);
        Assert.Equal(-832, boss.Upward);
        Tick(boss);
        Assert.Equal(State.Fall, boss.Mode);
        Tick(boss);
        Assert.Equal(State.Land, boss.Mode);
        Assert.Equal(new Vector(100, 100), boss.Origin);
        Assert.Equal(36, boss.Frame);
        Assert.Equal(3, boss.Remaining);

        for (int i = 0; i < 60; i++)
            Assert.Equal(0, Tick(boss).Sound);
        Assert.Equal(128, boss.Flags);
        Assert.Equal(0x71, Tick(boss).Sound);
        Assert.Equal(State.Turn, boss.Mode);
        Assert.False(boss.Right);
        for (int i = 0; i < 18; i++) Tick(boss);
        Assert.True(boss.Right);
        Assert.Equal(State.Call, boss.Mode);
        int calls = 0;
        for (int i = 0; i < 42; i++)
            if (Tick(boss).Sound == 0x7B) calls++;
        Assert.Equal(1, calls);
        Assert.Equal(State.Hold, boss.Mode);
        for (int i = 0; i < 59; i++) Tick(boss);
        Assert.Equal(1, boss.Timer);
        Tick(boss);
        Assert.Equal(State.Fill, boss.Mode);
        for (int hp = 1; hp <= 32; hp++)
        {
            Assert.Equal(0, Tick(boss).Sound);
            Assert.Equal(hp - 1, boss.Health);
            Assert.Equal(0x15, Tick(boss).Sound);
            Assert.Equal(hp, boss.Health);
        }
        Assert.Equal(Boss.Request.None, Tick(boss).Room);
        var start = Tick(boss);
        Assert.Equal(Boss.Request.StartBattle, start.Room);
        Assert.Equal(0x1A, start.Music);
        Assert.Equal(State.Run, boss.Mode);
        Assert.Equal(12, boss.Script);
    }

    [Fact]
    public void OnlyTheOrdinaryStageChecksOwnershipAfterGraphicsAndBeforeRoomReadiness()
    {
        var boss = Create();
        var input = Ready with { AlreadyCleared = true, RoomBusy = true };
        Tick(boss, input);
        Tick(boss, input with { GraphicsBusy = true });
        Assert.Equal(State.AwaitRoom, boss.Mode);
        Assert.Equal(Boss.Request.FinishStage, Tick(boss, input).Room);
        Assert.Equal(State.Finished, boss.Mode);
        Assert.Equal(default(Boss.Output), Tick(boss));

        var rematch = Create(true);
        Tick(rematch, input with { PlayerBusy = true });
        Assert.Equal(State.AwaitPlayer, rematch.Mode);
        Tick(rematch, input);
        Tick(rematch, input);
        Assert.Equal(State.AwaitRoom, rematch.Mode);
        Assert.Equal(Boss.Request.LoadIntro, Tick(rematch, input with { RoomBusy = false }).Room);
        Assert.Equal(State.Approach, rematch.Mode);
    }

    private static Boss Fight(bool rematch = false)
    {
        var boss = Create(rematch);
        Tick(boss);
        Tick(boss);
        Tick(boss, Ready with { ApproachResult = new Boss.Handoff(100, 90, false) });
        for (int i = 0; i < 300 && boss.Mode != State.Run; i++) Tick(boss);
        Assert.Equal(State.Run, boss.Mode);
        Assert.Equal(32, boss.Health);
        return boss;
    }

    private static Boss AfterRun(int remainingHealth = 32)
    {
        var boss = Fight();
        Tick(boss);
        for (int i = 0; i < 50 && boss.Step != 6; i++) Tick(boss);
        Assert.Equal(6, boss.Step);
        Assert.Equal(776, boss.Horizontal);
        Assert.Equal(45, boss.Timer);
        var crossed = Ready with { PlayerX = 0 };
        var brake = Tick(boss, remainingHealth == 32 ? crossed :
            crossed with { AcceptedHit = new Boss.Hit(remainingHealth, false, false) });
        Assert.Equal(0x72, brake.Sound);
        Assert.Equal(16, boss.Step);
        Assert.Equal(new Vector(103.03125, 100), boss.Origin);
        for (int i = 0; i < 110 && boss.Mode != State.Decide; i++) Tick(boss, crossed);
        Assert.Equal(State.Decide, boss.Mode);
        return boss;
    }

    [Theory]
    [InlineData(3, 100, State.Run)]
    [InlineData(4, 100, State.Hop)]
    [InlineData(7, 100, State.Hop)]
    [InlineData(8, 99, State.Volley)]
    [InlineData(8, 100, State.Single)]
    [InlineData(12, 100, State.Single)]
    [InlineData(13, 100, State.Volley)]
    public void DecisionUsesLowNibbleAndThePlayerHeight(int roll, int playerY, State expected)
    {
        var boss = AfterRun();
        int draws = 0;
        boss.Advance(Ready with { PlayerY = playerY }, Floor, () => { draws++; return (byte)(0xA0 | roll); });
        Assert.Equal(1, draws);
        Assert.Equal(expected, boss.Mode);
        Assert.Equal(0, boss.Step);
    }

    [Theory]
    [InlineData(10, State.Volley)]
    [InlineData(11, State.Run)]
    public void LowHealthOverrideStillConsumesTheDraw(int hp, State expected)
    {
        var boss = AfterRun(hp);
        int draws = 0;
        boss.Advance(Ready, Floor, () => { draws++; return 0; });
        Assert.Equal(1, draws);
        Assert.Equal(expected, boss.Mode);
    }

    [Fact]
    public void LongChargeAppliesTheNewAccelerationBeforeMovingOnEachTimerBoundary()
    {
        var boss = Fight();
        var input = Ready with { PlayerX = 2000 };
        for (int i = 0; i < 50 && boss.Step != 6; i++) Tick(boss, input);
        Assert.Equal((6, 45, 776), (boss.Step, boss.Timer, boss.Horizontal));
        for (int i = 0; i < 44; i++) Tick(boss, input);
        Assert.Equal((6, 1, 776), (boss.Step, boss.Timer, boss.Horizontal));
        Vector before = boss.Origin;
        Tick(boss, input);
        Assert.Equal((8, 32, 784), (boss.Step, boss.Timer, boss.Horizontal));
        Assert.Equal(before + new Vector(3.0625, 0), boss.Origin);
        for (int i = 0; i < 31; i++) Tick(boss, input);
        Assert.Equal((8, 1, 1032), (boss.Step, boss.Timer, boss.Horizontal));
        Tick(boss, input);
        Assert.Equal((10, 60, 1032), (boss.Step, boss.Timer, boss.Horizontal));
        for (int i = 0; i < 60; i++) Tick(boss, input);
        Assert.Equal((12, 0, 1040), (boss.Step, boss.Timer, boss.Horizontal));
    }

    [Fact]
    public void HopUsesThePreviousTouchdownAndAlternatesTheNextLaunchScript()
    {
        var boss = AfterRun();
        var input = Ready with { PlayerX = 2000 };
        boss.Advance(input, Floor, () => 4);
        for (int i = 0; i < 50 && boss.Step != 6; i++) Tick(boss, input);
        Assert.Equal(State.Hop, boss.Mode);
        Tick(boss, input);
        Assert.Equal((3, 19, 1216), (boss.Script, boss.Frame, boss.Upward));
        Assert.Equal(95.25, boss.Origin.Y.DoubleValue);
        for (int i = 1; i < 39; i++) Tick(boss, input);
        Assert.Equal(100, boss.Origin.Y.Floor());
        Assert.Equal(-1216, boss.Upward);
        Assert.Equal(0x70, Tick(boss, input).Sound);
        Tick(boss, input);
        Assert.Equal((1, 13, 1216), (boss.Script, boss.Frame, boss.Upward));
    }

    [Theory]
    [InlineData(8, Boss.Emission.SingleBlade, 26, -5, 0x3B)]
    [InlineData(13, Boss.Emission.FiveBlades, 3, -12, 0x3C)]
    public void BladeRequestsOccurOnceAtThePreAdvanceMarker(int roll, Boss.Emission kind, int dx, int dy, int sound)
    {
        var boss = AfterRun();
        var input = Ready with { PlayerX = boss.Origin.X.Floor() + 96 };
        boss.Advance(input, Floor, () => (byte)roll);
        int requests = 0;
        for (int i = 0; i < 240 && boss.Mode != State.Decide; i++)
        {
            bool release = boss.Step == 8 && (boss.Flags & 64) != 0;
            var output = Tick(boss, input);
            if (!release) { Assert.Equal(Boss.Emission.None, output.Spawn); continue; }
            Assert.Equal(kind, output.Spawn);
            Assert.Equal(sound, output.Sound);
            Assert.True(output.SpawnRight);
            Assert.Equal(boss.Origin.RoundToFloor() + (dx, dy), output.SpawnOrigin);
            requests++;
        }
        Assert.Equal(1, requests);
        Assert.Equal(State.Decide, boss.Mode);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void CrystalImpactIntegratesOnceOnEntryAndCountsOnlyGroundedVisits(bool rematch, bool right)
    {
        var boss = Fight(rematch);
        Tick(boss, Ready with { AcceptedHit = new Boss.Hit(29, !right, true) });
        Assert.Equal((State.Recoil, 0, 59), (boss.Mode, boss.Step, boss.HitTimer));
        var input = Ready with { PlayerX = right ? 200 : 0 };
        var origin = boss.Origin;
        var first = Tick(boss, input);
        Assert.True(first.CrystalImpact);
        Assert.Equal(origin, first.CrystalOrigin);
        Assert.Equal(Boss.Tint.Ice, boss.DisplayTint);
        Assert.Equal((right, 21, 49), (boss.Right, boss.Script, boss.Frame));
        Assert.Equal(origin + (right ? -1 : 1, 0), boss.Origin);
        Assert.Equal((4, 65, 58), (boss.Step, boss.Timer, boss.HitTimer));
        for (int held = 1; held <= 65; held++)
        {
            var result = Tick(boss, input with { LogicCounter = held + 1 });
            Assert.Equal(held switch { 58 => Boss.Tint.Ordinary, 65 => Boss.Tint.Flash, _ => Boss.Tint.Ice },
                boss.DisplayTint);
            Assert.False(result.CrystalImpact);
            Assert.Equal(held == 65 ? Boss.Emission.IceShards : Boss.Emission.None, result.Spawn);
            Assert.Equal(65 - held, boss.Timer);
            Assert.Equal(origin + (right ? -1 : 1, 0), boss.Origin);
            Assert.Equal(held == 65 ? 59 : System.Math.Max(0, 58 - held), boss.HitTimer);
            Assert.Equal(held == 65 ? State.Volley : State.Recoil, boss.Mode);
        }
    }

    [Fact]
    public void CrystalHunterSparklesShardsAndBothRowsAreReadFromTheSameSet()
    {
        using var data = typeof(Boss).Assembly.GetManifestResourceStream("Objects/X2/OstrichIce.bin");
        Assert.NotNull(data);
        Assert.Equal(265, data!.Length);
        Assert.Equal("F5991CCB3828C84CFBC2167A0FB9D2D1C8795E3FEF952E3BE1C3CDE5D4CDF551",
            Convert.ToHexString(SHA256.HashData(data)));
    }

    [Fact]
    public void RecoilWaitsForLandingAndSixtyFiveUpdatesThenRequestsShards()
    {
        var boss = Fight();
        Tick(boss, Ready with { AcceptedHit = new Boss.Hit(24, true, true) });
        Assert.Equal(State.Recoil, boss.Mode);
        Assert.True(Tick(boss).CrystalImpact);
        Assert.Equal(-256, boss.Horizontal);
        Assert.Equal(65, boss.Timer);
        for (int i = 0; i < 64; i++) Assert.Equal(Boss.Emission.None, Tick(boss).Spawn);
        Assert.Equal(Boss.Emission.IceShards, Tick(boss).Spawn);
        Assert.Equal(State.Volley, boss.Mode);
        Assert.Equal(24, boss.Health);
    }

    [Fact]
    public void WeaknessProtectionExpiresDuringTheGroundWaitWithoutRestartingTheAnimation()
    {
        var boss = Fight();
        Tick(boss, Ready with { AcceptedHit = new Boss.Hit(29, true, true) });
        Assert.Equal((59, 5), (boss.HitTimer, boss.ReceiverRow));
        for (int i = 0; i < 58; i++) Tick(boss);
        Assert.Equal((1, 5, State.Recoil), (boss.HitTimer, boss.ReceiverRow, boss.Mode));
        Tick(boss);
        Assert.Equal((0, 13, 7), (boss.HitTimer, boss.ReceiverRow, boss.Timer));
        Tick(boss, Ready with { AcceptedHit = new Boss.Hit(26, true, true) });
        Assert.Equal((59, 6, 4), (boss.HitTimer, boss.Timer, boss.Step));
    }

    [Fact]
    public void OffscreenChoiceSkipsRandomAndReturnsOverThePlayerAfterHandoff()
    {
        var boss = AfterRun();
        Tick(boss, Ready with { Outside = true });
        Assert.Equal(State.Leave, boss.Mode);
        var fraction = boss.Origin - boss.Origin.RoundToFloor();
        Assert.Equal(Boss.Emission.ReturningRunner, Tick(boss).Spawn);
        Assert.Equal(new Vector(176, -128) + fraction, boss.Origin);
        Tick(boss, Ready with { ApproachResult = new Boss.Handoff(300, 50, true) });
        Assert.Equal(State.Return, boss.Mode);
        Tick(boss);
        Assert.Equal(200, boss.Origin.X.Floor());
        Assert.Equal(50, boss.Origin.Y.Floor());
        Assert.Equal(-1280, boss.Upward);
        Assert.Equal(10, boss.Step);
        Assert.False(boss.Right);
    }

    [Theory]
    [InlineData(false, Boss.Request.FinishStage)]
    [InlineData(true, Boss.Request.FinishRematch)]
    public void LethalHitWaitsForTheSharedDefeatSignal(bool rematch, Boss.Request finish)
    {
        var boss = Fight(rematch);
        Assert.True(Tick(boss, Ready with { AcceptedHit = new Boss.Hit(0, true, false) }).BeginDefeat);
        Assert.Equal(21, boss.Script);
        Assert.Equal(State.Dying, boss.Mode);
        Assert.Equal((49, 5), (boss.Frame, boss.Remaining));
        for (int visit = 1; visit <= 61; visit++)
        {
            Assert.Equal(Boss.Request.None, Tick(boss).Room);
            Assert.Equal(visit < 5 ? 49 : 50, boss.Frame);
        }
        Assert.Equal(finish, Tick(boss, Ready with { DefeatComplete = true }).Room);
        Assert.Equal(default(Boss.Output), Tick(boss));
    }

    [Fact]
    public void MidRunSaveRestoresMovementMarkersAndTheDecisionBoundary()
    {
        var boss = Fight();
        for (int i = 0; i < 50; i++) Tick(boss);
        var restored = BossSnapshot.Restore(boss);
        for (int i = 0; i < 180 && boss.Mode != State.Decide; i++)
        {
            Assert.Equal(Tick(boss), Tick(restored));
            Assert.Equal((boss.Mode, boss.Step, boss.Timer, boss.Script, boss.Frame, boss.Flags, boss.Remaining),
                (restored.Mode, restored.Step, restored.Timer, restored.Script, restored.Frame, restored.Flags, restored.Remaining));
            Assert.Equal(boss.Origin, restored.Origin);
            Assert.Equal(boss.Velocity, restored.Velocity);
        }
        Assert.Equal(State.Decide, boss.Mode);
    }
}
