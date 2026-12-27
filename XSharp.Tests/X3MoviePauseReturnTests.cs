using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static void PauseWord(byte[] ram, int address, ushort value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), value);

    // X3 US $00:CCDC inside the menu's reconstruction worker. The stack holds
    // the saved direct page, the menu call chain and the live stage dispatcher.
    private static byte[] X3PauseReturnRam()
    {
        byte[] ram = new byte[8192];
        ram[0xD0] = 2;
        ram[0xD1] = ram[0xD2] = 4;
        ram[0x9D9] = 2;
        ram[0x1ED9] = 4;
        ram[0x1F37] = 1;
        ram[0x30] = 2;
        ram[0x31] = 3;
        PauseWord(ram, 0x32, 0x81DA);
        PauseWord(ram, 0x34, 0x012B);
        PauseWord(ram, 0x36, 0x013F);
        PauseWord(ram, 0x12F, 0xCCDE);
        PauseWord(ram, 0x132, 0x1ED8);
        PauseWord(ram, 0x135, 0xCB2A);
        PauseWord(ram, 0x137, 0xC5DA);
        PauseWord(ram, 0x13C, 0x998B);
        PauseWord(ram, 0x13E, 0x8868);
        return ram;
    }

    private DemoController BeginX3PauseReturn(byte[] ram, byte stage = 5, OriginalGame game = OriginalGame.X3)
    {
        var start = DemoMovieTests.SavedMovie(stage, "|..|............|", ram, cx4Game: game).BizHawk!;
        var demo = engine.Demo;
        // Supply synthetic inputs without loading a ROM or a stage. Use the
        // same import boundary that precedes ApplyBizHawkStart in playback.
        Keys[] input = new Keys[30];
        input[0] = Keys.RIGHT;
        input[3] = Keys.JUMP;
        input[4] = Keys.LEFT;
        demo.StartInputPlayback(new DemoMovie(input));
        typeof(DemoController).GetProperty(nameof(DemoController.ImportedStart),
            BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(demo, start);
        return demo;
    }

    [Fact]
    public void X3MovieRestoresBlankDuringPauseReturnWithAnInitializedPlayer()
    {
        var demo = BeginX3PauseReturn(X3PauseReturnRam());
        Assert.True(demo.ImportedStart.PlayerInitialized);
        Assert.Equal(0, demo.ImportedStart.ReadyFrames);
        Assert.Equal(0, engine.GameplayBrightness);
        Assert.False(demo.PlayerDispatched);
        Assert.True(demo.ShowPlayer);
        Assert.Null(demo.X3Opening);
        demo.StopPlayback();
        Assert.Equal(15, engine.GameplayBrightness);
        Assert.True(demo.PlayerDispatched);
        Assert.Null(demo.PresentedX3PauseReturnBrightness);
    }

    [Fact]
    public void X3MoviePauseReturnAdvancesOnlyTheTaskAndSamplesOnceDuringFade()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        player.AlignX3TaskClock(116);
        player.AlignX3LogicClock(25);
        var demo = BeginX3PauseReturn(X3PauseReturnRam());
        long frame = engine.FrameCounter;
        int pose = player.CurrentAnimation.CurrentFrame;
        // X3 US low RAM at $B4 in the native pause-return capture. The last
        // two 15s have different saved callers ($863D and $998E).
        int[] light = [0, 0, 0, 0, 2, 4, 6, 8, 10, 12, 14, 15, 15];
        for (int i = 1; i < light.Length; i++)
        {
            Assert.True(demo.TryResolveInput(Keys.NONE, out var input));
            Assert.False(demo.TaskHeld);
            Assert.True(demo.AdvanceX3PauseReturn(player, input));
            Assert.False(demo.PlayerDispatched);
            Assert.True(demo.ShowPlayer);
            Assert.Equal(i, demo.Position);
            Assert.Equal((byte)(116 + i), player.X3TaskCounter);
            Assert.Equal((byte)25, player.X3LogicCounter);
            Assert.Equal(frame, engine.FrameCounter);
            Assert.Equal(pose, player.CurrentAnimation.CurrentFrame);
            Assert.Equal(i < 4 ? Keys.NONE : Keys.JUMP, player.PhysicalKeys);
            Assert.Equal(Keys.NONE, player.LastKeys);
            Assert.Equal(light[i], engine.GameplayBrightness);
            Assert.Equal(light[i - 1], demo.PresentedX3PauseReturnBrightness);
        }

        // This input must reach the ordinary update, which owns both clocks.
        Assert.True(demo.TryResolveInput(Keys.NONE, out var firstGameplay));
        Assert.False(demo.AdvanceX3PauseReturn(player, firstGameplay));
        Assert.True(demo.PlayerDispatched);
        Assert.Equal((byte)128, player.X3TaskCounter);
        Assert.Equal((byte)25, player.X3LogicCounter);
        Assert.Equal(15, engine.GameplayBrightness);
        demo.StopPlayback();
    }

    private static byte[] X3RestoreYield(byte brightness, bool fading)
    {
        var ram = X3PauseReturnRam();
        ram[0x31] = 1;
        ram[0x1ED9] = 0;
        ram[0x1F37] = brightness == 0 ? (byte)0x80 : (byte)0;
        ram[0x1F71] = brightness == 0 ? (byte)0 : (byte)1;
        ram[0xB4] = brightness;
        PauseWord(ram, 0x34, fading ? (ushort)0x0136 : (ushort)0x0138);
        PauseWord(ram, 0x13C, fading ? (ushort)0x998B : (ushort)0x998E);
        if (fading)
        {
            ram[0x138] = 2;
            ram[0x139] = 1;
            PauseWord(ram, 0x13A, 0x863D);
        }
        return ram;
    }

    [Theory]
    [InlineData(16, 0, false, 25)]
    [InlineData(1, 0, false, 10)]
    [InlineData(0, 0, false, 9)]
    [InlineData(0, 2, true, 8)]
    [InlineData(0, 12, true, 3)]
    [InlineData(0, 15, true, 1)]
    [InlineData(0, 15, false, 0)]
    public void X3MoviePauseReturnResumesFromTheLiveCaller(byte remaining, byte light, bool fading, int holds)
    {
        byte[] ram = remaining > 0 ? X3PauseReturnRam() : X3RestoreYield(light, fading);
        if (remaining > 0) ram[0x31] = remaining;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        player.AlignX3TaskClock(254);
        var demo = BeginX3PauseReturn(ram, stage: 6);
        Assert.False(demo.PlayerDispatched);
        Assert.Equal((int)light, engine.GameplayBrightness);
        for (int i = 0; i <= holds; i++)
        {
            Assert.True(demo.TryResolveInput(Keys.NONE, out var input));
            Assert.Equal(i < holds, demo.AdvanceX3PauseReturn(player, input));
        }
        Assert.Equal(unchecked((byte)(254 + holds)), player.X3TaskCounter);
        Assert.True(demo.PlayerDispatched);
        demo.StopPlayback();
    }

    [Theory]
    [InlineData(0x31, 0)]
    [InlineData(0x31, 17)]
    [InlineData(0x34, 0x30)]
    [InlineData(0x12F, 0)]
    [InlineData(0x137, 0)]
    [InlineData(0x9D9, 0)]
    [InlineData(0x1EFF, 1)]
    [InlineData(0x1F60, 0x40)]
    [InlineData(0x1F61, 0x68)]
    public void X3MoviePauseReturnRejectsOtherWorkersAndPendingResourceLoads(int address, byte value)
    {
        var ram = X3PauseReturnRam();
        ram[address] = value;
        var demo = BeginX3PauseReturn(ram);
        Assert.True(demo.PlayerDispatched);
        Assert.Equal(15, engine.GameplayBrightness);
        demo.StopPlayback();
    }

    [Fact]
    public void X3MoviePauseReturnDoesNotCaptureOrdinaryDispatchOrUnrelatedFades()
    {
        byte[] ordinary = X3RestoreYield(15, false);
        ordinary[0x1F71] = 0;
        byte[] slow = X3RestoreYield(6, true);
        slow[0x139] = 2;
        foreach (byte[] ram in new[] { ordinary, slow, X3RestoreYield(9, true) })
        {
            var demo = BeginX3PauseReturn(ram);
            Assert.True(demo.PlayerDispatched);
            demo.StopPlayback();
        }
        Assert.True(BeginX3PauseReturn(X3PauseReturnRam(), stage: 2).PlayerDispatched);
        engine.Demo.StopPlayback();
        Assert.True(BeginX3PauseReturn(X3PauseReturnRam(), stage: 4).PlayerDispatched);
        engine.Demo.StopPlayback();
        Assert.True(BeginX3PauseReturn(X3PauseReturnRam(), game: OriginalGame.X2).PlayerDispatched);
        engine.Demo.StopPlayback();
    }
}
