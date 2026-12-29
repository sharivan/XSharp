using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2StoredArmPaletteTests
{
    private const int P = X2SceneMemory.PlayerAddress;
    private const ushort Buttons = 0xC100;

    internal static void SetStoredArm(byte[] memory)
    {
        // The first stored shot has gone. The second still blinks.
        memory[P + 0x5A] = 2;
        memory[P + 0x5B] = 1;
        memory[P + 0x82] = 6;
        memory[P + 0x80] = 7;
        memory[0x9CC] = 0xAE;
    }

    internal static SnesNtscCpuClock FinishPreviousPass(X2ObjectGraphicsLoader loader, byte[] image)
    {
        // The only measured phase input. Start at $812B in the preceding
        // admitted pass with the two pending uploads and one $A2 request.
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(2398056718);
        Assert.Equal((false, 95, 1278), (clock.OddField, clock.Scanline, clock.HorizontalMasterCycles));
        loader.Queue.Append([new(0x80, 0x6000, 0x2C89E0, 416), new(0x80, 0x6100, 0x2C8B80, 416)]);
        loader.Queue.ApplyArmDisplay(new(4, false), false);
        loader.Visit(image);
        new X2GraphicsDecodeClock(clock, loader).Dispatch();
        return clock;
    }

    private static byte[] Memory()
    {
        var ram = X2AirborneBusterWorkTests.Initial();
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(P + 0x20), 0xB045);
        ram[P + 0x57] = 1;
        ram[P + 0xA5] = 2;
        SetStoredArm(ram);
        return ram;
    }

    [Fact]
    public void StoredSecondShotRunsTheDisplayBeforeTheAnimationMarker()
    {
        var game = X2AirborneBusterWorkTests.Load(Memory());
        var player = game.Player;
        byte counter = game.LogicCounter;
        // Independent $CEA4 to $CEA8 instruction counts through the launch.
        int[] expected = [13678, 23328, 13678, 19180, 14252, 19178, 17314, 27058];
        for (int i = 0; i < expected.Length; i++)
        {
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player,
                new(Buttons, 0, ++counter, 0, WeaponSlots: 0), static (_, _) => 0);
            player = work.Player;
            Assert.Equal(expected[i], work.IntrinsicMasterCycles);
            Assert.Equal(i == 7, work.ArmRequest.HasValue);
            Assert.Equal(i == 7 ? 0 : 1, player.Arm.PaletteTimer5B);
            Assert.Equal(i == 7 ? 0 : 2, player.Arm.Stock8F);
            Assert.Equal(i == 7 ? 20 : 6 - i, player.Timers.SequenceTime);
            Assert.Equal(i == 6 ? 0 : 2, player.Timers.Sequence);
        }
    }

    [Theory]
    [InlineData(0, 2, 0, 0, 2, 0, 0, false)]
    [InlineData(1, 0, 0, 0, 2, 15, 216, false)]
    [InlineData(1, 2, 4, 0, 2, 16, 754, true)]
    [InlineData(1, 1, 0, 0, 2, 16, 6256, true)]
    [InlineData(1, 1, 2, 0, 2, 17, 5716, false)]
    [InlineData(1, 1, 4, 0, 2, 0, 6256, true)]
    [InlineData(1, 1, 6, 0, 2, 0, 6254, true)]
    [InlineData(1, 2, 0, 2, 2, 16, 106, false)]
    [InlineData(1, 2, 0, 0, 0, 16, 152, false)]
    [InlineData(2, 1, 0, 0, 2, 16, 5562, false)]
    [InlineData(4, 1, 2, 0, 2, 16, 5560, false)]
    public void CopyAndStoredCommandHaveSeparateGates(byte level, byte countdown, byte selector,
        byte first, byte second, byte logic, int additionalClocks, bool notify)
    {
        var ram = Memory();
        ram[P + 0x5A] = countdown;
        ram[P + 0x5B] = level;
        ram[P + 0x82] = selector;
        ram[P + 0x8E] = first;
        ram[P + 0x8F] = second;
        var state = X2AirborneBusterWorkTests.Load(ram).Player;
        var work = X2PlayerDispatchWorkPlanner.MeasureNormal(state, new(Buttons, 0, logic, 0), static (_, _) => 0);
        Assert.Equal(13462 + additionalClocks, work.IntrinsicMasterCycles);
        bool copy = level != 0 && countdown == 1;
        Assert.Equal(new X2ArmDisplayWork(copy ? selector : null, notify), work.ArmDisplay);
        Assert.Equal(copy ? selector ^ 2 : selector, work.Player.Arm.PaletteSelector82);
        Assert.Equal(level == 0 ? countdown : copy ? 2 : unchecked((byte)(countdown - 1)),
            work.Player.Arm.PaletteCountdown5A);
        Assert.Equal(first, work.Player.Arm.Stock8E);
        Assert.Equal(second, work.Player.Arm.Stock8F);
    }

    [Fact]
    public void FailingToAllocateAtTheMarkerKeepsBlinkingAndPreservesTheSecondStock()
    {
        var player = X2AirborneBusterWorkTests.Load(Memory()).Player;
        for (byte i = 1; i <= 8; i++)
        {
            var result = X2PlayerDispatchWorkPlanner.MeasureNormal(player,
                new(Buttons, 0, i, 0, WeaponSlots: 0x1FF), static (_, _) => 0);
            Assert.Null(result.ArmRequest);
            player = result.Player;
        }
        Assert.Equal(2, player.Arm.Stock8F);
        Assert.Equal(1, player.Arm.PaletteTimer5B);
        Assert.Equal(2, player.Arm.PaletteCountdown5A);
        Assert.Equal(6, player.Arm.PaletteSelector82);
        Assert.Equal(2, player.Arm.TriggerA5);
    }

    [Fact]
    public void TheLastPaletteWriterSelectsOneTransferAndClearsBothRequests()
    {
        var queue = new X2GraphicsTransferQueue();
        queue.RequestPalette();
        queue.ApplyArmDisplay(new(4, false), true);
        Assert.False(queue.PalettePending);
        Assert.Equal(2, queue.PlayerPaletteRequests);
        // $7E:2000 at 485. Blocked 484 did not consume either request.
        queue.Append(Enumerable.Repeat(new X2SpriteTileTransfer(0x80, 0x6300, 0x2F8BC0, 128), 4).ToArray());
        var nmi = queue.ServiceNormalNmi(new(2401449174, 118, 225, true),
            [48, 48, 24, 24, 56, 56, 16, 16], new(true, true, 6));
        Assert.Equal(14, nmi.DmaTransfers);
        Assert.Equal(29778, nmi.ElapsedMasterCycles);
        Assert.Equal(0, queue.PlayerPaletteRequests);
        Assert.Empty(queue.Transfers.ToArray());

        queue.ApplyArmDisplay(new(4, false), false);
        queue.RequestPalette();
        Assert.True(queue.PalettePending);
        Assert.Equal(1, queue.PlayerPaletteRequests);
        // $7E:2000 at 480. One full upload consumes both notifications.
        nmi = queue.ServiceNormalNmi(new(2399662340, 116, 225),
            [52, 52, 20, 20, 60, 60, 12, 12], default);
        Assert.Equal(10, nmi.DmaTransfers);
        Assert.Equal(26090, nmi.ElapsedMasterCycles);
        Assert.Equal(0, queue.PlayerPaletteRequests);
        Assert.False(queue.PalettePending);
    }

    [Fact]
    public void NamedSnapshotsPreserveTheBlinkAndBothPendingPaletteRequests()
    {
        var ram = Memory();
        ram[P + 0x8E] = 2;
        var game = X2AirborneBusterWorkTests.Load(ram);
        game.Loader.Queue.ApplyArmDisplay(new(6, false), true);
        game.Loader.Queue.RequestPalette();
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes) { MemberMetadata = true };
        serializer.WriteObject(game);
        bytes.Position = 0;
        var restored = Assert.IsType<X2NormalGameplayClock>(serializer.ReadObject());
        serializer.Resolve();
        Assert.Equal(game.Player.Arm, restored.Player.Arm);
        Assert.Equal(2, restored.Loader.Queue.PlayerPaletteRequests);
        Assert.True(restored.Loader.Queue.PalettePending);
        Assert.Equal(2, restored.Player.Arm.Stock8E);
    }

    [Fact]
    public void OnlyReviewedSelectorsAreAcceptedWhileBlinking()
    {
        var ram = Memory();
        ram[P + 0x82] = 8;
        var player = X2AirborneBusterWorkTests.Load(ram).Player;
        Assert.Throws<NotSupportedException>(() => X2PlayerDispatchWorkPlanner.MeasureNormal(player,
            new(Buttons, 0, 1, 0), static (_, _) => 0));
    }

    [Fact]
    public void APartialRequestAloneConsumesTheNinetySixByteRangeOnce()
    {
        var queue = new X2GraphicsTransferQueue();
        queue.ApplyArmDisplay(default, true);
        var result = queue.ServiceNormalNmi(new(2397518144, 116, 225), [], default);
        Assert.Equal(2, result.DmaTransfers);
        Assert.Equal(13236, result.ElapsedMasterCycles);
        Assert.Equal(0, queue.PlayerPaletteRequests);
        var next = queue.ServiceNormalNmi(new(2398590246, 118, 225, true), [], default);
        Assert.Equal(1, next.DmaTransfers);
        Assert.Equal(12128, next.ElapsedMasterCycles);
    }
}
