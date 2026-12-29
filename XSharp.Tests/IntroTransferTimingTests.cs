using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0x11, 19, 19)]
    [InlineData(0x23, 9, 10)]
    [InlineData(0x24, 9, 10)]
    [InlineData(0x25, 16, 16)]
    [InlineData(0x26, 3, 3)]
    [InlineData(0x21, 0, 0)] // Penguin victory has different setup/workload.
    [InlineData(0xff, 0, 0)]
    public void IntroTransferBudgetsSeparateCallReturnFromNextDispatch(byte cue, int upload, int held)
    {
        Assert.Equal(new X1TransferBudget(upload, held), X1TransferBudget.ForIntroMusic(cue));
    }

    [Fact]
    public void IntroTransferQueueConsumesOneVideoBoundaryInTheLastDecoderSlice()
    {
        Assert.Equal(33, X1TransferBudget.ArrivalUpdates);
        Assert.Equal([21], Enumerable.Range(-1, 128).Where(X1TransferBudget.ArrivalOverruns));
    }

    [Fact]
    public void IntroTransferTimingIsOptInAndNeverBlocksAnUnscheduledMusicRequest()
    {
        var carrier = PrepareCarrierImport(true);
        var calls = new List<byte>();
        engine.NativeMusicRequested += (game, cue) =>
        {
            Assert.Equal(OriginalGame.X1, game);
            calls.Add(cue);
        };
        Assert.False(engine.UseX1TransferTiming);
        Assert.False(engine.Console.Variables["sv_x1_transfer_timing"].Bool);
        engine.Console.Enqueue("sv_x1_transfer_timing 1");
        engine.Console.AdvanceFrame();
        Assert.True(engine.UseX1TransferTiming);
        Assert.False(engine.RequestX1IntroMusic(carrier, 0x24));
        engine.MissX1GraphicsDispatch(carrier);
        Assert.Equal(new byte[] { 0x24 }, calls);
        Assert.Null(engine.PendingX1MusicCommand);
        Assert.Null(engine.CaptureX1Transfers());
    }

    [Theory]
    [InlineData(16, 4, true, false)]
    [InlineData(16, 5, false, false)]
    [InlineData(16, 3, true, true)]
    [InlineData(18, 4, true, true)]
    public void IntroTransferTiredPoseIncludesExactlyOneQuarterOnTheThreeNativeProfiles(
        int capacity, int hp, bool native, bool legacy)
    {
        PrepareCarrierImport(false);
        engine.HealthCapacity = capacity;
        var player = Target();
        player.Health = hp;
        foreach (var profile in new[] { PlayerPhysicsProfile.MegaManXStrict, PlayerPhysicsProfile.MegaManX2,
                                       PlayerPhysicsProfile.MegaManX3 })
        {
            player.ApplyConsolePhysics(profile);
            Assert.Equal(native, player.Tired);
        }
        player.ApplyConsolePhysics(PlayerPhysicsProfile.Legacy);
        Assert.Equal(legacy, player.Tired);
    }

    [Fact]
    public void IntroTransferGraphicsRequireStrictPhysicsAndValidateSaveCursors()
    {
        PrepareCarrierImport(false);
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.QueueX1ObjectGraphics(1);
        Assert.Null(engine.CaptureX1Transfers());
        engine.UseX1TransferTiming = true;
        engine.UpdatePlayerPhysicsBeforeActors = false;
        engine.QueueX1ObjectGraphics(1);
        Assert.Null(engine.CaptureX1Transfers());
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        engine.QueueX1ObjectGraphics(1);
        Assert.Null(engine.CaptureX1Transfers());
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.QueueX1ObjectGraphics(1);
        var state = engine.CaptureX1Transfers();
        Assert.NotNull(state);
        engine.QueueX1ObjectGraphics(2);
        Assert.NotEqual(state, engine.CaptureX1Transfers());
        engine.RestoreX1Transfers(state);
        Assert.Equal(state, engine.CaptureX1Transfers());
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(
            """{"Graphics":{"Group":1,"Page":-1}}"""));
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(
            """{"Graphics":{"Group":7,"Page":0,"Progress":1176164,"SuspendedClocks":100}}"""));
        Assert.Equal(state, engine.CaptureX1Transfers());
        engine.RestoreX1Transfers(null);
        Assert.Null(engine.CaptureX1Transfers());
    }

    [Fact]
    public void IntroTransferRestoreRejectsInvalidPassesAndClearsAbsentExtension()
    {
        var carrier = PrepareCarrierImport(true);
        string Saved(int command, int wait, int owner) =>
            $$"""{"Call":{"Owner":{{owner}},"Command":{{command}},"Remaining":{{wait}},"Later":[],"Completed":[]},"MissedDispatches":1}""";
        // A valid slot number is insufficient. A controller with no passenger
        // cannot return from the release call.
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(Saved(0x24, 8, carrier.Index)));
        var ram = CarrierRam(true);
        Assert.True(RoadAttackerCarrier.TryImportCarrier(engine, RoadAttackerCarrier.EnemySlots(engine),
            ram, SpawnImportedActor));
        for (int i = 0; i < 49; i++)
            AdvanceImportedCarrier(carrier);
        engine.RestoreX1Transfers(Saved(0x23, 8, carrier.Index));
        Assert.Equal((byte)0x23, engine.PendingX1MusicCommand);
        var saved = engine.CaptureX1Transfers();
        foreach (var invalid in new[] { Saved(0x24, 0, carrier.Index), Saved(0x24, 10, carrier.Index),
            Saved(0x23, 1, -1), Saved(0x23, 1, engine.Player.Index), Saved(0x25, 3, carrier.Index),
            Saved(0x21, 1, carrier.Index), """{"MissedDispatches":-1}""" })
        {
            Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(invalid));
            Assert.Equal(saved, engine.CaptureX1Transfers());
        }
        engine.RestoreX1Transfers(null);
        Assert.Null(engine.PendingX1MusicCommand);
        Assert.Null(engine.CaptureX1Transfers());
    }
}
