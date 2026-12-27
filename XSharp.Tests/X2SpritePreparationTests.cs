using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpritePreparationTests
{
    [Fact]
    public void ABlockedNmiInThePlayerRecordConsumesOneDisplayAndRetainsTheQueuedPalette()
    {
        // Same retained admission as X2NormalGameplayClockTests. A single
        // small handler and one visible record move the edge inside $D42A.
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        loader.Queue.RequestPalette();
        var running = new X2NormalGameplayClock(new(212644, 1224, 155), loader, new(),
            [0x40, 0x80, 0x20, 8, 4, 1], 0x100, 0xBF49, 255,
            X2PlayerDispatchWorkPlannerTests.AirStart, 5251, 280, 2625, 140);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 280, 280), new(0, 6000, 280, 280));
        running.BeginDisplay(0x100);
        running.DispatchPlayer(0, Dry);
        running.ResolvePlayer(8, 0, Dry);
        running.TrackCamera(bounds);

        // A synthetic component for the currently selected player frame.
        var image = X2Cx4SpriteWorkTests.Image(1);
        int pointer = 13 * 0x8000 + 0x100;
        image.AsSpan(pointer, 3).CopyTo(image.AsSpan(pointer + 3 * (running.Player.Animation.FrameFlags & 127)));
        var end = running.CompleteDisplay(image, 0, [306], [], 16, 16, true, [], [],
            previousResident: true, commandResident: true);
        Assert.True(end.Discarded);
        Assert.Null(end.NmiEntry);
        Assert.Equal(0, end.Sprites.NmiCount);
        Assert.True(loader.Queue.PalettePending);
        Assert.Equal(X2NormalGameplayPhase.Discarded, running.Phase);
        var player = running.Player;
        long now = running.Clock.MasterCycles;
        Assert.Null(running.BeginDisplay(0x8000));
        Assert.Equal(X2NormalGameplayPhase.Waiting, running.Phase);
        Assert.Equal(now, running.Clock.MasterCycles);
        Assert.Equal(player, running.Player);
        Assert.Equal(0, running.LogicCounter);
        Assert.Equal(0, running.Pressed);
        Assert.Equal(0x100, running.Held);
        Assert.Equal(0x3D86, running.Seed);
        Assert.True(loader.Queue.PalettePending);
        var resumed = running.BeginDisplay(0x100)!.Value;
        Assert.NotNull(resumed.NmiEntry);
        Assert.Equal(0, resumed.Controller.Pressed);
        Assert.False(loader.Queue.PalettePending);
    }

    [Fact]
    public void APostedDisplayInterruptsTheRecordIndexAndResumesAtTheFrameRead()
    {
        // BSNESv115+ scheduler landmarks. The fourth $E9 slot ($18D8)
        // reaches $D42A at line 224 H=74. No earlier HUD timing is assumed.
        var clock = new SnesNtscCpuClock(3300580622L, 74, 224, oddField: true);
        var timing = new X2GraphicsInterruptTiming(clock);
        new X2SpritePreparationClock(timing).PackRecord();

        Assert.Equal(1716, timing.Intrinsic);
        Assert.Equal(1, timing.Count);
        Assert.True(timing.ReplacedIdle); // $D484 TAY, stacked PC $D485.
        Assert.Equal(3300582028L, timing.LastEntry);
        long rti = timing.LastEntry + timing.LastHandler.ElapsedMasterCycles;
        Assert.Equal(3300587406L, rti);
        Assert.Equal(3300587458L, rti + X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles);
        Assert.Equal(3300587862L, clock.MasterCycles - 42); // $D49B before RTS.
    }

    [Theory]
    [InlineData(64, false, 3300582072L)] // Too late for TAY. Sample on the long indirect read.
    [InlineData(66, true, 3300582020L)]  // H=6 at the TAY sample.
    [InlineData(80, true, 3300582034L)]
    [InlineData(82, false, 3300582020L)] // H=6 at the preceding ADC sample.
    public void TheEdgeCanMoveAcrossEitherSideOfTheIndexTransfer(int horizontal, bool idle, long entry)
    {
        var clock = new SnesNtscCpuClock(3300580548L + horizontal, horizontal, 224, oddField: true);
        var timing = new X2GraphicsInterruptTiming(clock);
        new X2SpritePreparationClock(timing).PackRecord();
        Assert.Equal(1, timing.Count);
        Assert.Equal(idle, timing.ReplacedIdle);
        Assert.Equal(entry, timing.LastEntry);
        Assert.Equal(1716, timing.Intrinsic);
    }

    [Theory]
    [InlineData(0, 223, 307016, 316348)]
    [InlineData(1, 223, 307014, 316346)]
    [InlineData(2, 223, 307008, 316412)]
    [InlineData(3, 221, 307016, 313620)]
    [InlineData(4, 221, 307014, 313618)]
    [InlineData(5, 221, 307008, 313684)]
    public void QueueOrderChangesTheSampleEvenWhenTheTotalRecordCostIsIdentical(
        int queue, int line, long entry, long command)
    {
        // Synthetic single actor. Start two lines earlier when the player
        // comes first so each group hits the same three instruction phases.
        var clock = new SnesNtscCpuClock(line * 1364 + 1194, 1194, line);
        var timing = new X2GraphicsInterruptTiming(clock);
        Span<byte> counts = [0, 0, 0, 0, 0, 0];
        counts[queue] = 1;
        int before = queue < 3 ? 1 : 0;
        new X2SpritePreparationClock(timing).Run(before, true, 1 - before, counts);
        Assert.Equal(5230, timing.Intrinsic);
        Assert.Equal(1, timing.Count);
        Assert.Equal(entry, timing.LastEntry);
        Assert.Equal(command, clock.MasterCycles);
    }

    [Theory]
    [InlineData(4641963724L, 348, 100, true, 1, 4641971190L)]
    [InlineData(4767393352L, 1332, 95, false, 0, 4767396706L)]
    public void UninterruptedNativeListsReachCommandZeroAtTheRecordedClock(
        long start, int horizontal, int line, bool odd, byte each, long expected)
    {
        // Gap post-main controls. $E9 and $EA each hold one slot or both are empty.
        var clock = new SnesNtscCpuClock(start, horizontal, line, odd);
        var timing = new X2GraphicsInterruptTiming(clock);
        new X2SpritePreparationClock(timing).Run(each * 2, true, 0, [0, each, each, 0, 0, 0]);
        Assert.Equal(0, timing.Count);
        Assert.Equal(expected, clock.MasterCycles);
    }

    [Theory]
    [InlineData(1222, 0, 307036)] // Last bus cycle of JSL. Accept after BRL.
    [InlineData(1224, 1, 307008)] // JSL itself accepts at H=6.
    public void ThePendingLineSurvivesTheCallIntoTheCommand(int horizontal, int beforeCommand, long entry)
    {
        var clock = new SnesNtscCpuClock(223 * 1364 + horizontal, horizontal, 223);
        var timing = new X2GraphicsInterruptTiming(clock);
        new X2SpritePreparationClock(timing).Run(0, false, 0, []);
        Assert.Equal(beforeCommand, timing.Count);
        var result = X2SpriteCommandClock.RunPrepared(timing, X2Cx4SpriteWork.Measure([], 0, 16, []), true, true);
        Assert.Equal(1, timing.Count);
        Assert.Equal(entry, timing.LastEntry);
        Assert.Equal(1 - beforeCommand, result.NmiCount);
        Assert.Equal(beforeCommand == 0 ? entry : 0, result.LastNmiEntry);
    }

    [Fact]
    public void MissingOrInconsistentQueueBoundariesCannotGuessAnInterruptedRecord()
    {
        var clock = new SnesNtscCpuClock(305366, 1194, 223);
        var preparation = new X2SpritePreparationClock(new(clock));
        Assert.Throws<ArgumentException>(() => preparation.Run(5, true, 4, [0, 5, 0]));
        Assert.Throws<ArgumentException>(() => preparation.Run(5, true, 4, [0, 4, 0, 4, 1, 0]));
        Assert.Throws<ArgumentException>(() => preparation.Run(33, false, 0, [0, 33, 0, 0, 0, 0]));
        Assert.Equal(305366, clock.MasterCycles);
        Assert.Throws<NotSupportedException>(() => preparation.Run(5, true, 4, []));
    }

    private static byte Dry(ushort x, ushort y) => 0;
}
