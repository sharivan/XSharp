using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("X2", 0, true, true, true, true)]
    [InlineData("X2", 2, true, true, true, true)]
    [InlineData("X2", 3, true, true, true, true)]
    [InlineData("X2", 2, true, true, false, false)]
    [InlineData("X2", 3, false, true, true, false)]
    [InlineData("X2", 3, true, false, true, false)]
    [InlineData("X1", 3, true, true, true, false)]
    [InlineData("X3", 3, true, true, true, false)]
    public void X2HostKeepsAStagePaletteIndependentFromSlotOne(string game, int stage, bool physics,
        bool early, bool slots, bool admit)
    {
        var loader = ObserveX2Graphics(stage, game, physics, early, slots);
        engine.Palette = 0; // Initial value, without a command.
        Assert.False(loader.Queue.PalettePending);
        engine.NotifyX2StagePaletteRequest(0);
        Assert.Equal(admit, loader.Queue.PalettePending);
        Assert.False(engine.X2ObjectGraphicsBusy || engine.X2GraphicsTransfersPending);
        Assert.Equal(X2ObjectGraphicsPhase.Inactive, loader.Phase);
        var clock = new SnesNtscCpuClock();
        var expected = X2NormalNmiWorkPlanner.Run(new(), [], [], palettePending: admit);
        Assert.Equal(expected, loader.ServiceNormalNmi(clock));
        Assert.False(loader.Queue.PalettePending);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2HostAndSchedulerPostOnePaletteDmaAndReattachToTheSavedQueue(bool named)
    {
        var original = ObserveX2Graphics(3);
        int commands = 0;
        engine.X2StagePaletteRequested += (_, _) => commands++;
        engine.NotifyX2ObjectGraphicsRequest(2);
        engine.NotifyX2StagePaletteRequest(5);
        Assert.True(original.Queue.PalettePending);
        Assert.True(engine.X2ObjectGraphicsBusy);
        Assert.False(engine.X2GraphicsTransfersPending);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream) { MemberMetadata = named };
        serializer.WriteObject(original);
        stream.Position = 0;
        var restored = (X2ObjectGraphicsLoader)serializer.ReadObject();
        engine.X2ObjectGraphicsTask = restored;
        engine.X2ObjectGraphicsTask = restored;
        Assert.Equal((3, 2), (restored.Stage, restored.LoadSet));
        Assert.True(restored.Queue.PalettePending);
        original.Queue.Acknowledge();

        // Both the event subscriber and the trigger scan can see the same
        // command. The NMI tests a single nonzero $A1.
        engine.NotifyX2StagePaletteRequest(5);
        restored.Queue.RequestPalette();
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        Assert.Equal(X2NormalNmiWorkPlanner.Run(expected, [], [], palettePending: true),
            restored.Queue.ServiceNormalNmi(clock, [], default));
        Assert.False(original.Queue.PalettePending || restored.Queue.PalettePending);
        Assert.Equal(X2NormalNmiWorkPlanner.Run(expected, [], []),
            restored.Queue.ServiceNormalNmi(clock, [], default));
        engine.NotifyX2StagePaletteRequest(5);
        Assert.True(restored.Queue.PalettePending);
        restored.Queue.Acknowledge();
        engine.X2ObjectGraphicsTask = null;
        engine.NotifyX2StagePaletteRequest(5);
        Assert.False(original.Queue.PalettePending || restored.Queue.PalettePending);
        Assert.Equal(4, commands);
    }

    [Fact]
    public void X2PaletteAfterASceneChangeDoesNotEnterThePreviousActiveTask()
    {
        var loader = ObserveX2Graphics(3);
        loader.Request(2, 4);
        engine.NotifyX2StagePaletteRequest(2);
        Assert.False(engine.X2ObjectGraphicsBusy);
        Assert.False(loader.Queue.PalettePending);
        engine.NotifyX2ObjectGraphicsRequest(0);
        engine.NotifyX2StagePaletteRequest(2);
        Assert.True(engine.X2ObjectGraphicsBusy);
        Assert.True(loader.Queue.PalettePending);
        Assert.Equal((3, 0), (loader.Stage, loader.LoadSet));
        loader.Queue.RequestChargePalette();
        Assert.False(loader.Queue.PalettePending);
        Assert.Equal(1, loader.Queue.PlayerPaletteRequests);
        engine.NotifyX2StagePaletteRequest(2);
        Assert.True(loader.Queue.PalettePending);
        Assert.Equal(1, loader.Queue.PlayerPaletteRequests);
    }

    [Fact]
    public void X2HostSharesTheTriggerQueueWithoutChangingTheNextNmi()
    {
        // A synthetic empty palette list still posts $A1. The timing caller
        // measures the selector work even when the host also heard the event.
        byte[] image = new byte[7 * 0x8000];
        int table = 6 * 0x8000 + 0x1DD1;
        image[table] = 0x20;
        image[table + 0x20 + 4] = 0x40;
        image[table + 0x40] = image[table + 0x41] = 0xFF;
        static byte Dry(ushort x, ushort y) => 0;
        (long Before, long After) Run(bool notify)
        {
            var loader = ObserveX2Graphics(0);
            var clock = new X2NormalGameplayClock(new(), loader, new(), [0x40, 0x80, 0x20, 8, 4, 1],
                0x100, 0xBF49, 255, X2PlayerDispatchWorkPlannerTests.AirStart, 5251, 280, 2625, 140);
            var bounds = new X2CameraBoundsControl();
            bounds.Initialize(new(0, 6000, 280, 280), new(0, 6000, 280, 280));
            Assert.NotNull(clock.BeginDisplay(0x100));
            clock.DispatchPlayer(0, Dry);
            clock.ResolvePlayer(8, 0, Dry);
            clock.TrackCamera(bounds);
            if (notify) engine.NotifyX2StagePaletteRequest(2);
            Assert.Equal(notify, loader.Queue.PalettePending);
            var result = clock.CompleteDisplay(image, 0, [], [new(0x17, 0x12, 2, 2, 5350, 400, true)],
                16, 16, false, [], [], previousResident: true, commandResident: true);
            Assert.Equal((byte?)2, Assert.Single(result.Triggers).Palette);
            Assert.True(loader.Queue.PalettePending);
            Assert.False(engine.X2GraphicsTransfersPending || engine.X2ObjectGraphicsBusy);
            long before = clock.Clock.MasterCycles;
            Assert.NotNull(clock.BeginDisplay(0x100));
            Assert.False(loader.Queue.PalettePending);
            return (before, clock.Clock.MasterCycles);
        }

        Assert.Equal(Run(false), Run(true));
    }

    private sealed class SlotOneOnly : IX2ObjectGraphicsTask
    {
        public int LoadSet { get; private set; } = -1;
        public void Request(int stage, int loadSet) => LoadSet = loadSet;
        public bool IsActive(int stage) => LoadSet >= 0;
    }

    [Fact]
    public void X2LegacySlotOneTaskStillReceivesOnlyObjectLoads()
    {
        var old = ObserveX2Graphics(3);
        var task = new SlotOneOnly();
        engine.X2ObjectGraphicsTask = task;
        engine.NotifyX2StagePaletteRequest(3);
        Assert.False(old.Queue.PalettePending || engine.X2ObjectGraphicsBusy);
        engine.NotifyX2ObjectGraphicsRequest(4);
        engine.NotifyX2StagePaletteRequest(2);
        Assert.Equal(4, task.LoadSet);
        Assert.True(engine.X2ObjectGraphicsBusy);
        Assert.False(engine.X2GraphicsTransfersPending);
        Assert.False(old.Queue.PalettePending);
        Assert.Equal(X2ObjectGraphicsPhase.Inactive, old.Phase);
    }
}
