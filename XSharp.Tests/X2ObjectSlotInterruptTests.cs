using System.Globalization;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ObjectSlotInterruptTests
{
    [Fact]
    public void EverySlotInstructionResumesAtTheNextExecutedAddress()
    {
        int count = 0;
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-object-slot-samples.csv");
        foreach (var record in File.ReadLines(path).Skip(1))
        {
            var fields = record.Split(',');
            bool requested = fields[0] == "1";
            ushort next = Convert.ToUInt16(fields[2], 16);
            int sample = int.Parse(fields[3], CultureInfo.InvariantCulture);
            int end = int.Parse(fields[4], CultureInfo.InvariantCulture);
            bool replaced = fields[5] == "1";

            // Put H6 on the last polling point of this instruction.
            // Work backwards in ordinary lines with one refresh each.
            int distance = sample - 6;
            int full = (distance - 1) / 1324;
            int line = 224 - full;
            int h = 1364 - (distance - 1324 * full);
            if (h <= 530) h -= 40;
            var clock = new SnesNtscCpuClock(line * 1364 + h, h, line, cpuVersion: 1);
            var timing = new X2GraphicsInterruptTiming(clock);
            var preparation = new X2SpritePreparationClock(timing);
            preparation.ScanToDecoder(requested ? X2ObjectGraphicsPhase.Requested : X2ObjectGraphicsPhase.Inactive,
                new(requested ? 2276 : 100, RegisteredDecoder: requested));
            Assert.Equal(requested ? 3284 : 1108, timing.Intrinsic);
            var interrupt = preparation.Interruption!.Value;
            Assert.Equal(next, interrupt.Continuation);
            Assert.Equal(replaced, timing.ReplacedIdle);
            Assert.Equal(225L * 1364 + 6 + end - sample + (replaced ? 2 : 0) + 94, interrupt.Entry);
            count++;
        }
        Assert.Equal(205, count);
    }

    [Theory]
    [InlineData(214, false)] // Edge inside the acknowledgment.
    [InlineData(216, false)] // Edge at its first cycle.
    [InlineData(222, false)] // Pending after the last sample of BEQ.
    [InlineData(226, false)]
    [InlineData(228, true)]  // Taken on BEQ, before STZ $09CE.
    public void TheFinalBranchSeparatesBlockedAndFreshDisplayPosts(int h, bool blocked)
    {
        var clock = new SnesNtscCpuClock(224 * 1364 + h, h, 224);
        var timing = new X2GraphicsInterruptTiming(clock);
        var preparation = new X2SpritePreparationClock(timing);
        var loader = new X2ObjectGraphicsLoader();
        loader.PostDisplaySignal();
        preparation.ScanToDecoder(loader.Phase, loader.Visit([]));
        Assert.True(loader.DisplaySignalPending);
        Assert.Equal(blocked, preparation.Interruption.HasValue);
        if (blocked) Assert.Equal((ushort)0x812B, preparation.Interruption!.Value.Continuation);
        var decoder = new X2GraphicsDecodeClock(loader, timing);
        decoder.Dispatch();
        Assert.Equal(blocked ? 0 : 1, decoder.NmiCount);
        Assert.Equal(!blocked, loader.DisplaySignalPending);
        if (!blocked)
            Assert.Equal(225L * 1364 + (h - 216) + 32 + 94, decoder.LastNmiEntry);
    }
}
