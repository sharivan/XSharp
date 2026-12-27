using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ArmorAdmissionTests
{
    private static byte[] Initial(bool followers, bool initialize)
    {
        // A falling player, no terrain contacts. Only the initial state is
        // imported. Subsequent animation, gates and orders are calculated.
        var memory = X2SpriteHudTests.State(5251, 5251, 280, 280, enabled: false);
        void Word(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(address), unchecked((ushort) value));
        const int p = X2SceneMemory.PlayerAddress;
        var player = X2PlayerDispatchWorkPlannerTests.AirStart;
        memory[p + 2] = player.Mode;
        memory[p + 3] = player.Substate;
        memory[p + 4] = (byte) player.Motion.XRaw;
        memory[p + 7] = (byte) player.Motion.YRaw;
        Word(p + 5, player.Motion.XRaw >> 8);
        Word(p + 8, player.Motion.YRaw >> 8);
        Word(p + 26, player.Motion.VelocityX);
        Word(p + 28, player.Motion.VelocityY);
        Word(p + 0x5C, player.Motion.AirSpeed);
        Word(p + 0x5F, player.Motion.TerminalY);
        memory[p + 30] = player.Motion.GravityY;
        memory[p + 19] = player.Animation.Remaining;
        memory[p + 15] = player.Animation.Flags;
        memory[p + 17] = player.Flags11;
        memory[p + 23] = memory[p + 0xA4] = player.CachedFrame;
        Word(p + 20, player.Animation.ScriptAddress);
        Word(p + 32, player.Descriptor20);
        Word(p + 0x36, 0x100);
        Word(0x9D6, 0xBF49);
        Word(0x1E9D, 2625);
        Word(0x1EA0, 140);
        memory[0x9CC] = 255;
        if (followers)
        {
            X2SpriteTriggerTests.Follower(memory, 0xAE8, !initialize);
            X2SpriteTriggerTests.Follower(memory, 0xB28, !initialize);
        }
        return memory;
    }

    private static X2NormalGameplayClock Start(int line, bool followers, bool initialize)
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        loader.Queue.RequestPalette();
        var memory = Initial(followers, initialize);
        var running = X2NormalGameplayClock.FromInitialState(new(line * 1364 + 1224, 1224, line),
            loader, new(), memory, [0x40, 0x80, 0x20, 8, 4, 1]);
        Array.Clear(memory);
        return running;
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(0, 128, false)]
    [InlineData(-128, -64, true)]
    public void ImportedHalfSpeedBackgroundRetainsBothSignedOffsets(int dx, int dy, bool restore)
    {
        var memory = Initial(false, false);
        void Word(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(address), unchecked((ushort)value));
        Word(0x1E9D, 2625 + dx);
        Word(0x1EA0, 140 + dy);
        Word(0x1EA2, dx);
        Word(0x1EA4, dy);
        var running = X2NormalGameplayClock.FromInitialState(new(), new(), new(), memory,
            [0x40, 0x80, 0x20, 8, 4, 1]);
        Array.Clear(memory);
        if (restore)
        {
            using var stream = new MemoryStream();
            using var serializer = new XSharp.Serialization.BinarySerializer(stream);
            serializer.WriteSnapshotHeader();
            serializer.WriteObject(running);
            stream.Position = 0;
            Assert.True(serializer.ReadSnapshotHeader());
            running = (X2NormalGameplayClock)serializer.ReadObject();
        }
        Advance(running, visible: false);
        Assert.Equal((running.CameraX >> 1) + dx, running.BackgroundX);
        Assert.Equal((running.CameraY >> 1) + dy, running.BackgroundY);
    }

    [Fact]
    public void LiveStageAdmissionAcceptsOnlyTheReviewedFixedSlots()
    {
        var memory = Initial(true, true);
        const int p = X2SceneMemory.PlayerAddress;
        memory[0xD0] = memory[0x30] = memory[p + 1] = memory[0x1E62] = 2;
        memory[0xD1] = memory[0xD2] = 4;
        memory[0x31] = 1;
        memory[p + 0x50] = memory[p + 16] = 255;
        memory[p + 0x6F] = 0x49;
        memory[p + 0x31] = 9;
        memory[p + 0x32] = 0x96;
        memory[0x1818] = 1;
        memory[0x1819] = 2;
        memory[0x181B] = 4;
        memory[0x1822] = 0x19;
        memory[0x1823] = 4;
        memory[0x1828] = 24;
        X2NormalStageTasks Import() => new(new(), memory, [0x40, 0x80, 0x20, 8, 4, 1],
            new(4, 0, 0, 0, 0, 0, 13, 13, 24, 171));
        Assert.Equal(X2NormalGameplayPhase.Waiting, Import().Gameplay.Phase);
        memory[0xAF2] = 1;
        Assert.Throws<NotSupportedException>(() => Import());
    }

    private static X2NormalDisplayResult Advance(X2NormalGameplayClock running, bool visible)
    {
        var bounds = new X2CameraBoundsControl();
        bounds.Initialize(new(0, 6000, 280, 280), new(0, 6000, 280, 280));
        Assert.NotNull(running.BeginDisplay(0x100));
        running.DispatchPlayer(0, (_, _) => 0);
        running.ResolvePlayer(8, 0, (_, _) => 0);
        running.TrackCamera(bounds);
        byte[] image = [];
        if (visible)
        {
            image = X2Cx4SpriteWorkTests.Image(1);
            const int groups = 13 * 0x8000;
            image.AsSpan(groups, 3).CopyTo(image.AsSpan(groups + 3 * 0x5D));
            image.AsSpan(groups, 3).CopyTo(image.AsSpan(groups + 3 * 0x5F));
            int frame = running.Player.Animation.FrameFlags & 127;
            image.AsSpan(groups + 0x100, 3).CopyTo(image.AsSpan(groups + 0x100 + 3 * frame));
        }
        return running.CompleteDisplay(image, 0, [], [], 16, 16, visible, [], [],
            previousResident: true, commandResident: true);
    }

    [Theory]
    [InlineData(false, false, 1576)]
    [InlineData(false, true, 1920)]
    [InlineData(true, false, 5136)]
    [InlineData(true, true, 5480)]
    public void AOneTimeImportChargesTheCopyAndOnlyVisibleSubmissions(bool visible, bool initialize, int extra)
    {
        var control = Advance(Start(0, false, false), visible);
        var running = X2NormalGameplayClockTests.Restore(Start(0, true, initialize));
        var actual = Advance(running, visible);
        long mask = control.Sprites.Masked;
        var expected = new SnesNtscCpuClock(mask, (int) (mask % 1364), (int) (mask / 1364));
        expected.AdvanceCpuWork(extra);
        Assert.Equal(expected.MasterCycles, actual.Sprites.Masked);
        Assert.False(actual.Discarded);
    }

    [Fact]
    public void TheSameEquipmentCanKeepOrLoseAPostDependingOnWhenThePassBegan()
    {
        // One line earlier the decoder receives a normal post. At the
        // next phase the old post survives into $817C instead.
        var earlier = Advance(Start(146, true, false), true);
        Assert.False(earlier.Discarded);
        Assert.Null(earlier.BlockedNmi);
        Assert.Equal(307020L, earlier.NmiEntry);
        var empty = Advance(Start(147, false, false), true);
        Assert.False(empty.Discarded);
        Assert.Null(empty.BlockedNmi);

        var running = Start(147, true, false);
        // The retained admission has a tile update waiting for the next
        // normal NMI. The motion in this pass stays in the same column.
        running.Tiles.AppendLayer(0, 0, 8, 0);
        var late = Advance(running, true);
        Assert.True(late.Discarded);
        Assert.Null(late.NmiEntry);
        Assert.Equal((ushort) 0x817E, late.BlockedNmi!.Value.Continuation);
        Assert.Equal(307008, late.BlockedNmi.Value.Entry);
        Assert.Equal(earlier.Sprites.Masked + 1364, late.Sprites.Masked);
        Assert.True(running.Loader.Queue.PalettePending);
        Assert.True(running.Tiles.QueueBytes > 0);
        var state = (running.Clock.MasterCycles, running.Seed, running.LogicCounter, running.Player,
            running.CameraX, running.CameraY, running.Tiles.QueueBytes, running.Held, running.Pressed);
        running = X2NormalGameplayClockTests.Restore(running);
        Assert.Null(running.BeginDisplay(0x8000));
        Assert.Equal(state, (running.Clock.MasterCycles, running.Seed, running.LogicCounter, running.Player,
            running.CameraX, running.CameraY, running.Tiles.QueueBytes, running.Held, running.Pressed));
        Assert.True(running.Loader.Queue.PalettePending);
        var next = running.BeginDisplay(0x100)!.Value;
        Assert.NotNull(next.NmiEntry);
        Assert.Equal(0, next.Controller.Pressed);
        Assert.False(running.Loader.Queue.PalettePending);
        Assert.Equal(0, running.Tiles.QueueBytes);
    }
}
