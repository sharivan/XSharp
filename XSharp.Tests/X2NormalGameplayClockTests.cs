using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2NormalGameplayClockTests
{
    private static byte[] Buttons => [0x40, 0x80, 0x20, 8, 4, 1];
    private static byte Dry(ushort x, ushort y) => 0;

    internal static X2NormalGameplayClock Restore(X2NormalGameplayClock running)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(running);
        stream.Position = 0;
        return (X2NormalGameplayClock) serializer.ReadObject();
    }

    private static X2NormalGameplayClock Start(SnesNtscCpuClock clock, X2ObjectGraphicsLoader loader,
        byte[] bindings) => new(clock, loader, new(), bindings, 0x100, 0xBF49, 255,
            X2PlayerDispatchWorkPlannerTests.AirStart, 5251, 280, 2625, 140);

    [Fact]
    public void InactiveLoaderCarriesThePlayerCameraAndPendingTilesAcrossOrdinaryAdmissions()
    {
        var bindings = Buttons;
        var running = Start(new(), new(), bindings);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 280, 280), new(0, 6000, 280, 280));
        var player = running.Player;
        var rng = new XSharp.Engine.RNG(0xBF49);
        for (int i = 0; i < 2; i++)
        {
            var admitted = running.BeginDisplay(0x100)!.Value;
            Assert.NotNull(admitted.NmiEntry);
            Assert.True(running.Tiles.Sizes.IsEmpty);
            Assert.Equal(rng.NextValue(), running.Seed);
            var expected = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0x100, 0, (byte) i, 0), Dry);
            var control = running.DispatchPlayer(0, Dry);
            Assert.Equal(i, running.LogicCounter);
            Assert.Equal(expected.Player, control.Player);
            Assert.Equal(expected.Player, running.Player);
            player = control.Player;
            running.ResolvePlayer(8, 0, Dry);
            running.TrackCamera(bounds);
            Assert.Equal(rng.NextValue(), running.NextRandom());
            var end = running.CompleteDisplay([], 0, [], [], 16, 16, false, [], [],
                previousResident: true, commandResident: true);
            Assert.Null(end.NmiEntry);
            Assert.False(end.Discarded);
            Assert.Equal(X2NormalGameplayPhase.Waiting, running.Phase);
            running = Restore(running);
            Assert.Equal(player, running.Player);
        }
        Assert.True(running.Tiles.QueueBytes > 0);
        running.BeginDisplay(0x100);
        Assert.Equal(0, running.Tiles.QueueBytes);
    }

    [Fact]
    public void RetainedPostExecutesOneAdmissionWithoutDrainingANewQueueOrReusingExternalBindings()
    {
        var bindings = Buttons;
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        var running = Start(new(), loader, bindings);
        bindings[1] = 0;
        running.Tiles.AppendLayer(0, 0, 8, 0);
        int bytes = running.Tiles.QueueBytes;
        Assert.Equal(X2NormalGameplayPhase.Retained, running.Phase);
        var admitted = running.BeginDisplay(0x8100)!.Value;
        Assert.Null(admitted.NmiEntry);
        Assert.Equal(0x8000, admitted.Controller.Pressed);
        Assert.Equal(0x3D86, running.Seed);
        Assert.Equal(255, running.LogicCounter);
        Assert.Equal(bytes, running.Tiles.QueueBytes);
        Assert.Throws<InvalidOperationException>(() => running.BeginDisplay(0x100));
        Assert.Throws<InvalidOperationException>(() => running.NextRandom());
        Assert.Throws<InvalidOperationException>(() => running.ResolvePlayer(8, 0, Dry));
        Assert.Throws<NotSupportedException>(() => running.DispatchPlayer(0, Dry));
        Assert.Equal(X2NormalGameplayPhase.Faulted, running.Phase);
        Assert.Throws<InvalidOperationException>(() => running.BeginDisplay(0x100));
    }

    [Fact]
    public void BlockedNmiDuringTheSpriteCommandSkipsOnePadWithoutDrainingPendingWork() =>
        CheckBlockedNmi(155, 1); // $4200 masks the transition during command zero.

    [Fact]
    public void BlockedNmiDuringTheHudSkipsOnePadWithoutDrainingPendingWork() =>
        CheckBlockedNmi(160, 0); // Five lines later, the HUD takes the interrupt.

    [Fact]
    public void ABlockedNmiAfterCommandZeroBeforeSlotOneStillDiscardsExactlyOnePost()
    {
        // Keep the same horizontal phase as an uninterrupted run. Move the
        // command return to the line just before VBlank, without a sample
        // override or a paired clock. $26D4 RTL costs 44 after the restore.
        var (_, control) = RunPostedDisplay(0);
        Assert.False(control.Discarded);
        long returned = control.Sprites.Restored + 44;
        Assert.InRange(returned % 1364, 120L, 300L);
        CheckBlockedNmi(224 - (int) (returned / 1364), 0);
    }

    private static (X2NormalGameplayClock Running, X2NormalDisplayResult End) RunPostedDisplay(int startLine)
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        loader.Queue.RequestPalette();
        var running = Start(new(startLine * 1364 + 1224, 1224, startLine), loader, Buttons);
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 280, 280), new(0, 6000, 280, 280));
        running.BeginDisplay(0x100);
        running.DispatchPlayer(0, Dry);
        running.ResolvePlayer(8, 0, Dry);
        running.TrackCamera(bounds);
        var end = running.CompleteDisplay([], 0, [], [], 16, 16, false, [], [],
            previousResident: true, commandResident: true);
        return (running, end);
    }

    private static void CheckBlockedNmi(int startLine, int commandInterrupts)
    {
        var (running, end) = RunPostedDisplay(startLine);
        var loader = running.Loader;
        Assert.True(end.Discarded);
        Assert.Equal(commandInterrupts, end.Sprites.NmiCount);
        Assert.Null(end.NmiEntry);
        Assert.True(loader.Queue.PalettePending);
        long start = running.Clock.MasterCycles;
        Assert.Null(running.BeginDisplay(0x8000));
        Assert.Equal(start, running.Clock.MasterCycles);
        Assert.Equal(0x100, running.Held);
        Assert.Equal(0x3D86, running.Seed);
        Assert.True(loader.Queue.PalettePending);
        var resumed = running.BeginDisplay(0x100)!.Value;
        Assert.NotNull(resumed.NmiEntry);
        Assert.Equal(0, resumed.Controller.Pressed);
        Assert.False(loader.Queue.PalettePending);
    }

    [Fact]
    public void AnUnmodeledInterruptInsideAPlayerCallCannotSilentlyLoseAnUpdate()
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        var running = Start(new(220 * 1364, 0, 220), loader, Buttons);
        Assert.NotNull(running.BeginDisplay(0x100));
        Assert.Throws<NotSupportedException>(() => running.DispatchPlayer(0, Dry));
        Assert.Equal(X2NormalGameplayPhase.Faulted, running.Phase);
        Assert.Throws<InvalidOperationException>(() => running.DispatchPlayer(0, Dry));
    }

    [Fact]
    public void IncompleteInputsAreRejectedBeforeTheFirstClockAdvance()
    {
        var clock = new SnesNtscCpuClock();
        Assert.Throws<ArgumentException>(() => Start(clock, new(), [1]));
        Assert.Throws<ArgumentException>(() =>
            X2NormalGameplayClock.FromInitialState(clock, new(), new(), [1], Buttons));
        Assert.Equal(0, clock.MasterCycles);
    }
}
