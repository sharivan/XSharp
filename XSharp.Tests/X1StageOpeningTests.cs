using System;

using XSharp.Engine.Demos;

using Xunit;

namespace XSharp.Tests;

public sealed class X1StageOpeningTests
{
    [Theory]
    [InlineData(32, 2, 163)]
    [InlineData(1, 2, 132)]
    [InlineData(0, 2, 131)]
    [InlineData(0, 1, 130)]
    [InlineData(33, 2, 0)]
    [InlineData(2, 1, 0)]
    public void ReadyWaitDoesNotRunTheScriptUntilTheNextUpdate(byte delay, byte ticks, int remaining)
    {
        byte[] memory = new byte[8192];
        memory[0xD3] = 2;
        memory[0x1CFE] = 0x19;
        memory[0x1CF4] = delay;
        memory[0x1CFB] = ticks;
        memory[0x1CFC] = 0x76;
        memory[0x1CFD] = 0xAF;

        Assert.Equal(remaining, BizHawkStart.RemainingReadyFrames(memory));
    }

    [Fact]
    public void LoadingRestoresTheViewBeforeStartingTheMusicAndThePlayer()
    {
        Assert.Equal(41, XSharp.Engine.Timing.X1TransferBudget.IntroGraphicsTicks);
        var states = Enumerable.Range(0, 234).Select(i => new X1StageOpening(233 - i)).ToArray();
        Assert.All(states[..41], s => Assert.Equal(0, s.ScrollOffset));
        Assert.Equal(Enumerable.Range(0, 9).Select(i => i * 32 - 256),
            states[41..50].Select(s => s.ScrollOffset));
        Assert.All(states[50..], s => Assert.Equal(0, s.ScrollOffset));
        Assert.All(states[..50], s => Assert.Equal((0, 1, true), (s.Phase, s.Step, s.ForcedBlank)));
        Assert.All(states[50..69], s => Assert.Equal((2, 0, true), (s.Phase, s.Step, s.ForcedBlank)));
        Assert.All(states[69..233], s => Assert.Equal((2, 1, false), (s.Phase, s.Step, s.ForcedBlank)));
        Assert.Equal((4, 0, false), (states[^1].Phase, states[^1].Step, states[^1].HasReady));
        Assert.All(states[..69], s => Assert.Equal(0, s.Brightness));
        Assert.Equal(Enumerable.Range(2, 13).SelectMany(n => new[] { n, n }),
            states[69..95].Select(s => s.Brightness));
        Assert.All(states[95..], s => Assert.Equal(15, s.Brightness));
    }

    [Fact]
    public void OnlyUninterruptedDecoderAndUploadWorkContinuesThePreviousOpeningScan()
    {
        var states = Enumerable.Range(0, 234).Select(i => new X1StageOpening(233 - i)).ToArray();
        // The common page reaches the last poll with one more video interval
        // of work. The upload begins on a new scan, including its first tick.
        Assert.Equal(new[] { 5 }.Concat(Enumerable.Range(51, 18)),
            Enumerable.Range(0, states.Length).Where(i => states[i].ContinuesTask));
        Assert.False(XSharp.Engine.Timing.X1TransferBudget.IntroGraphicsContinuesTask(-1));
        Assert.False(XSharp.Engine.Timing.X1TransferBudget.IntroGraphicsContinuesTask(41));
        Assert.False(XSharp.Engine.Timing.X1TransferBudget.IntroGraphicsContinuesTask(69));
    }

    [Fact]
    public void EveryReadyEntryResumesWithItsExactCursorAndDuration()
    {
        byte[] memory = new byte[8192];
        memory[0xD3] = 2;
        memory[0xD4] = 1;
        memory[0x1CE8] = 1;
        memory[0x1CF2] = 10;
        Assert.Equal(164, BizHawkStart.RemainingReadyFrames(memory));
        memory[0x1CE9] = 1;
        memory[0x1CFE] = 25;
        for (int remaining = 163; remaining > 0; remaining--)
        {
            var s = new X1StageOpening(remaining);
            Assert.True(s.Initialized);
            Assert.Equal(remaining <= 130, s.Enabled);
            memory[0x1CF4] = (byte)s.DelayTicks;
            memory[0x1CFB] = (byte)s.Ticks;
            System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0x1CFC), (ushort)s.Script);
            Assert.Equal(remaining, BizHawkStart.RemainingReadyFrames(memory));
        }
    }

    [Fact]
    public void StageLoadMustRecognizeTheSuspendedCallerAndRejectUnrelatedBlankScreens()
    {
        byte[] memory = new byte[8192];
        memory[0xD2] = 4;
        memory[0xD4] = 1;
        memory[0xB3] = 0x80;
        memory[0x1E51] = 1;
        Convert.FromHexString("02012C852C013F01").CopyTo(memory, 0x30);
        Convert.FromHexString("FD9DB999DD945A8C").CopyTo(memory, 0x138);

        Assert.Equal(233, BizHawkStart.RemainingReadyFrames(memory));
        foreach (int address in new[] { 0x30, 0x34, 0x138, 0x13A, 0xB3, 0xD2, 0xD3, 0x1F7A, 0x1F82, 0x1F08 })
        {
            memory[address] ^= 1;
            Assert.Equal(0, BizHawkStart.RemainingReadyFrames(memory));
            memory[address] ^= 1;
        }
    }
}
