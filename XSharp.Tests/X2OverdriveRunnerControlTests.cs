using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Boss = XSharp.Bosses.X2.OverdriveOstrichControl;
using Phase = XSharp.Bosses.X2.OverdriveRunnerControl.Phase;

namespace XSharp.Tests;

public sealed class X2OverdriveRunnerControlTests
{
    // The placed event is (6184,908). Freeze a camera within the stage 07
    // post-rocket bounds for the arithmetic cases.
    private static readonly Boss.Input Room = new(6184, 908, 6048, 792, 0, Grounded: true);

    private static Boss.Output BodyTick(Boss body, Boss.Input input) =>
        body.Advance(input, p => new Boss.Terrain(p, false), () => throw new InvalidOperationException());

    private static OverdriveRunnerControl Opening()
    {
        var body = new Boss();
        body.Initialize((6184, 908));
        BodyTick(body, Room);
        var runner = new OverdriveRunnerControl();
        runner.Initialize(BodyTick(body, Room));
        return runner;
    }

    private static void Run(OverdriveRunnerControl runner, int ticks, Boss.Input? input = null)
    {
        for (int i = 0; i < ticks; i++)
            Assert.Null(runner.Advance(input ?? Room));
    }

    [Fact]
    public void OpeningCrossesStrictlyAfter184AndHandsTheFallingBodyItsProjectedPosition()
    {
        var body = new Boss();
        body.Initialize((6184, 908));
        Assert.Equal(Boss.Request.LockPlayer, BodyTick(body, Room).Room);
        Boss.Output request = BodyTick(body, Room);
        Assert.Equal(Boss.Emission.OpeningRunner, request.Spawn);
        Assert.Equal(new Vector(5920, 920), request.SpawnOrigin);
        var runner = new OverdriveRunnerControl();
        runner.Initialize(request);
        Run(runner, 1);
        Assert.Equal((Phase.Run, true, 2048, 0x4B, 4, 21, 4),
            (runner.Mode, runner.Right, runner.Horizontal, runner.Group, runner.Script, runner.Frame, runner.Remaining));
        Assert.False(runner.Visible);
        Run(runner, 1);
        Assert.Equal(new Vector(6058, 926), runner.Origin);
        Assert.True(runner.Dust);
        Assert.Equal(new Vector(6050, 934), runner.DustOrigin);
        Run(runner, 19, Room with { LogicCounter = 1 });
        Assert.False(runner.Dust);
        Assert.Equal((26, 128, 4), (runner.Frame, runner.Flags, runner.Remaining));
        Run(runner, 4);
        Assert.Equal((21, 0, 4), (runner.Frame, runner.Flags, runner.Remaining));
        Run(runner, 64);
        Assert.Equal((Phase.Run, new Vector(6232, 926)), (runner.Mode, runner.Origin));
        Run(runner, 1);
        Assert.Equal((Phase.Transfer, new Vector(6234, 926), 25, 3),
            (runner.Mode, runner.Origin, runner.TrailFrame, runner.TrailTicks));
        Run(runner, 1);
        Assert.Equal((Phase.Anticipation, 0x4A, 0, 0, 6, 0x2A00),
            (runner.Mode, runner.Group, runner.Script, runner.Frame, runner.Remaining, runner.Scale));
        Assert.True(runner.TrailVisible);
        Assert.False(runner.Visible);
        Run(runner, 1);
        Assert.Equal(new Vector(6226, 926), runner.Origin);
        Assert.Equal(new Vector(6234, 926), runner.TrailOrigin);
        Assert.True(runner.TrailVisible);
        Run(runner, 1);
        Assert.False(runner.TrailVisible);
        Assert.False(runner.Visible);
        Run(runner, 1);
        Assert.True(runner.Visible);
        Run(runner, 3);
        Assert.Equal((1, 6), (runner.Frame, runner.Remaining));
        Run(runner, 6);
        Assert.Equal((2, 9), (runner.Frame, runner.Remaining));
        Run(runner, 8);
        Assert.Equal((2, 0, 1), (runner.Frame, runner.Flags, runner.Remaining));
        Run(runner, 1);
        Assert.Equal((Phase.Anticipation, 128, 0), (runner.Mode, runner.Flags, runner.Sound));
        Run(runner, 1);
        Assert.Equal((Phase.Jump, 1, 3, 15, 0x73, 0x2A00),
            (runner.Mode, runner.Script, runner.Frame, runner.Remaining, runner.Sound, runner.Scale));
        Assert.Equal(new Vector(6226, 926), runner.Origin);
        Run(runner, 1);
        Assert.Equal((0, 0x2880, 1520, 920.0625),
            (runner.Sound, runner.Scale, runner.Upward, runner.Origin.Y.DoubleValue));
        Run(runner, 28);
        Assert.True(runner.Visible);
        Assert.Equal((0x1000, 1072, 779.1875), (runner.Scale, runner.Upward, runner.Origin.Y.DoubleValue));
        Run(runner, 1);
        Assert.False(runner.Visible);
        Assert.Equal((Phase.Jump, 1056, 775.0625),
            (runner.Mode, runner.Upward, runner.Origin.Y.DoubleValue));
        Run(runner, 1);
        Assert.Equal((Phase.Wait, 30), (runner.Mode, runner.Timer));
        Run(runner, 29);
        Assert.Equal(1, runner.Timer);
        Assert.Equal(Boss.State.Approach, body.Mode);
        var result = runner.Advance(Room);
        Assert.Equal(new Boss.Handoff(6226, 775, true), result);
        Assert.False(runner.Active);
        Assert.Null(runner.Advance(Room));
        BodyTick(body, Room with { ApproachResult = result });
        Assert.Equal((Boss.State.Fall, new Vector(6226, 775), -768, true),
            (body.Mode, body.Origin, body.Upward, body.Right));
    }

    [Theory]
    [InlineData(-48, true, 60, 128, 120)]
    [InlineData(320, false, 61, 126, 134)]
    public void ReturnCountsSetupInDelayAndTreatsEqualityAsACrossingOnlyWhenMovingRight(
        int start, bool right, int moves, int crossing, int projected)
    {
        var input = Room with { PlayerX = Room.CameraLeft + 128 };
        var runner = new OverdriveRunnerControl();
        runner.Initialize(new Boss.Output
        {
            Spawn = Boss.Emission.ReturningRunner,
            SpawnOrigin = new Vector(Room.CameraLeft + start, 892),
            SpawnRight = !right
        });
        Run(runner, 119, input);
        Assert.Equal((Phase.Delay, 1, right, 4, 21), (runner.Mode, runner.Timer, runner.Right, runner.Remaining, runner.Frame));
        Assert.False(runner.Visible);
        Run(runner, 1, input);
        Assert.Equal((Phase.Run, 0), (runner.Mode, runner.Timer));
        Run(runner, moves - 1, input);
        Assert.Equal(Phase.Run, runner.Mode);
        Assert.Equal(Room.CameraLeft + crossing + (right ? -2 : 2), runner.Origin.X.Floor());
        Assert.Null(runner.Advance(input, admitChildImmediately: true));
        Assert.Equal((Phase.Anticipation, 3, true), (runner.Mode, runner.TrailTicks, runner.TrailVisible));
        Assert.Equal(Room.CameraLeft + crossing, runner.TrailOrigin.X.Floor());
        Run(runner, 1, input);
        Assert.Equal(Room.CameraLeft + projected, runner.Origin.X.Floor());
        Run(runner, 81, input with { PlayerX = Room.CameraLeft + 72 });
        Assert.Equal((Phase.Wait, 1), (runner.Mode, runner.Timer));
        Assert.Equal(new Boss.Handoff(Room.CameraLeft + projected, 775, right), runner.Advance(input));
    }

    [Fact]
    public void ScrollCompensatesTheTrackAndSignExtendsOnlyTheRunningProjection()
    {
        var runner = Opening();
        Run(runner, 1);
        Run(runner, 1, Room with { CameraLeft = 6080 });
        Assert.Equal(6074, runner.Origin.X.Floor());
        Run(runner, 1, Room with { CameraLeft = 6080 });
        Assert.Equal(6076, runner.Origin.X.Floor());
        Run(runner, 1);
        Assert.Equal(6062, runner.Origin.X.Floor());
        Run(runner, 87);
        Assert.Equal(Phase.Anticipation, runner.Mode);
        Run(runner, 1, Room with { CameraLeft = 6052 });
        Assert.Equal(6228, runner.Origin.X.Floor());
        // The wrapped offset is -8 after this deliberately large camera shift.
        Run(runner, 1, Room with { CameraLeft = 6408 });
        Assert.Equal(22790, runner.Origin.X.Floor());
    }

    [Theory]
    [InlineData(936, true)]
    [InlineData(937, false)]
    public void WindowIncludesMinusSixteenAndTheJumpReadsThePreviousVisibility(int top, bool visible)
    {
        var runner = Opening();
        Run(runner, 113);
        Assert.Equal(Phase.Jump, runner.Mode);
        Run(runner, 1, Room with { CameraTop = top });
        Assert.Equal(visible, runner.Visible);
        Assert.Equal(Phase.Jump, runner.Mode);
        Run(runner, 1);
        Assert.Equal(visible ? Phase.Jump : Phase.Wait, runner.Mode);
        Assert.Equal(visible ? 1504 : 1520, runner.Upward);
    }

    [Theory]
    [InlineData(75)]
    [InlineData(92)]
    [InlineData(126)]
    [InlineData(147)]
    public void SnapshotPreservesProjectionOverlapJumpAndPendingMailbox(int saveTick)
    {
        var runner = Opening();
        Run(runner, saveTick);
        var copy = BossSnapshot.Restore(runner);
        for (int i = saveTick; i < 174; i++)
        {
            var result = runner.Advance(Room);
            Assert.Equal(result, copy.Advance(Room));
            Assert.Equal(i == 173, result.HasValue);
            Assert.Equal((runner.Mode, runner.Origin, runner.Velocity, runner.Visible, runner.Timer, runner.Right),
                (copy.Mode, copy.Origin, copy.Velocity, copy.Visible, copy.Timer, copy.Right));
            Assert.Equal((runner.Group, runner.Script, runner.Frame, runner.Flags, runner.Remaining, runner.Scale),
                (copy.Group, copy.Script, copy.Frame, copy.Flags, copy.Remaining, copy.Scale));
            Assert.Equal((runner.TrailTicks, runner.TrailVisible, runner.TrailOrigin, runner.TrailFrame),
                (copy.TrailTicks, copy.TrailVisible, copy.TrailOrigin, copy.TrailFrame));
        }
        Assert.Equal(Phase.Finished, copy.Mode);
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to verify the reviewed runner sources.";
        }
    }

    [SourceFact]
    public void RunnerLogicAnimationWindowAndRocketTransitionMatchTheSupportedSource()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 32768 == 512) rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        void Match(int address, int size, string expected)
        {
            int offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF);
            Assert.Equal(expected, Convert.ToHexString(SHA256.HashData(rom.AsSpan(offset, size))));
        }
        Match(0x08F152, 0x299, "0BB3DF613FF63B82A760D80DE5E30FDF66DDDAEB7D2DB719F44C1723381E7766");
        Match(0x08F538, 0x22, "8FDBFA3D9E79F49C5B28C5338AC461D8A37BD7FB11C20E65289EB469AE8FFB28");
        Match(0x08F625, 0x1F, "B84F577393CF4308544C71FD63283C63C3573A50874532DBB9772FA8BDDCD939");
        Match(0x00D859, 0x2C, "43076732332FE98A5AD49D12331A769C59983A69E128A2BE03850A9EFF334225");
        Match(0x00D98D, 0x56, "2C565E3C2082B06C18C3D86C030F89D823A99886290655D14D1E54CA52BEB6F2");
        Match(0x2FCE07, 0x8C, "91F86823D90C685216963F35A647A3EE1A3827D0770F10DCE893F9BF23D0AB98");
        Match(0x01CC95, 0x5C, "74AEAAB8570A6E38E4CD8804014BCED8790EA6FB0F16A1058D47A09FDC486D04");
    }
}
