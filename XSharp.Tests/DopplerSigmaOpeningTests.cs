using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X3.DopplerSigmaOpening;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaOpeningTests
{
    private static readonly Vector Camera = new(1792, 2560);

    private sealed class SigmaBank : FactAttribute
    {
        public SigmaBank()
        {
            var names = typeof(DopplerSigmaOpeningTests).Assembly.GetManifestResourceNames();
            if (!names.Contains("Objects/X3/DopplerSigma.bin") || !names.Contains("Objects/X3/DopplerKaiser.bin"))
                Skip = "Requires the optional X3 final object banks.";
        }
    }

    private static Func<int, bool, int> Reader(bool kaiser)
    {
        string id = kaiser ? "DopplerKaiser" : "DopplerSigma";
        using var bank = typeof(DopplerSigmaOpeningTests).Assembly.GetManifestResourceStream($"Objects/X3/{id}.bin")!;
        int suffix = kaiser ? 0x176 + 38 + 142 + 177 + 38 + 5920 : 0x161 + 38 + 249 + 0x20B;
        var bytes = new byte[suffix];
        bank.Seek(-suffix, SeekOrigin.End);
        bank.ReadExactly(bytes);
        return (address, single) =>
        {
            int i = address - (kaiser ? KaiserScripts : CapScripts);
            return single ? bytes[i] : bytes[i] | bytes[i + 1] << 8;
        };
    }

    [SigmaBank]
    public void AWorkerFloorAndStrictWordComparisonSeparatelyGateTheBody()
    {
        var c = new DopplerSigmaOpening();
        var read = Reader(false);
        Request Visit(int x, bool floor = true, bool worker = false) =>
            c.Advance(Camera, x, floor, worker, false, read);
        Assert.Equal(Request.Prepare, Visit(1856));
        Assert.Equal((2, 0, 32), ((int)c.Action, (int)c.Step, c.Health));
        Assert.Equal(Request.None, Visit(1856, worker: true));
        Assert.Equal(2, c.Action);
        Assert.Equal(Request.None, Visit(1856));
        Assert.Equal(new Vector(2000, 0), c.Origin);
        Assert.Equal((240, 32, 30, 0), (c.Amplitude, c.Decay, c.Timer, c.Health));
        Assert.Equal(Request.None, Visit(1856, false));
        Assert.Equal(Request.Approach, Visit(1856));
        Assert.Equal(Request.None, Visit(1858));
        Assert.Equal(2, c.Step);
        Assert.Equal(Request.Publish, Visit(1857));
        Assert.Equal(Request.Shield, Visit(1857));
        Assert.Equal(Request.None, Visit(1857));
    }

    [SigmaBank]
    public void CapDampsTheDisplacementBeforeRequestingTheWindowAndWaitingForRefill()
    {
        var c = new DopplerSigmaOpening();
        var read = Reader(false);
        int amplitude = 240, decay = 32;
        for (int i = 0; i <= 569; i++)
        {
            var request = c.Advance(Camera, 1856, true, false, i < 503, read);
            if (i is >= 5 and <= 36)
            {
                int age = i - 4;
                if ((age & 7) == 0) decay /= 2;
                if ((age & 1) != 0) amplitude -= decay;
                Assert.Equal((age, amplitude, decay), (c.Timer, c.Amplitude, c.Decay));
                Assert.Equal(new Vector(2000, 2720 + ((age & 1) != 0 ? amplitude : -amplitude)), c.Origin);
            }
            Assert.Equal(i == 36, request == Request.Message);
            Assert.Equal(31, c.Palette);
            if (i > 503) CheckFill(c, request, i - 503);
        }
        Assert.Equal(0x32, c.Message);
        Assert.Equal(new Vector(2000, 2720), c.Origin);
    }

    [SigmaBank]
    public void KaiserWaitsForTheWorkerThenTheAnimationTheSignedTimerAndBothPaletteRanges()
    {
        var c = new DopplerSigmaOpening(true);
        var read = Reader(true);
        int a = 0, b = 0;
        for (int i = 0; i <= 827; i++)
        {
            var request = c.Advance(Camera, 1856, true, i is >= 18 and <= 26, i < 456, read);
            if (request == Request.Fade)
                c.AdvancePalette(i, (start, count) =>
                {
                    if (start == 0x20) { Assert.Equal(0x70, count); a++; return true; }
                    Assert.Equal((0x180, 0x20), (start, count));
                    return ++b == 31;
                });
            if (i is >= 1 and <= 16) Assert.Equal(16 - i, c.Timer);
            if (i is >= 457 and <= 517) Assert.Equal((60 - (i - 456)) & 255, c.Timer);
            Assert.Equal(i == 28, request == Request.Parts);
            Assert.Equal(i == 128, request == Request.Message);
            if (i is >= 28 and < 827) Assert.Equal(i switch
            {
                < 517 => 32, < 520 => 0, < 760 => 1, _ => 3
            }, c.Palette);
            if (i > 761) CheckFill(c, request, i - 761);
        }
        Assert.Equal((1, 31), (a, b));
        Assert.Equal(32, c.Palette);
        Assert.Equal(0x33, c.Message);
        Assert.Equal(new Vector(1972, 2688), c.Origin);
    }

    private static void CheckFill(DopplerSigmaOpening c, Request request, int age)
    {
        Assert.Equal(2 - (age & 1), c.Timer);
        Assert.Equal(System.Math.Min(32, age / 2), c.Health);
        Assert.Equal(age == 66, c.Combat);
        Assert.Equal(age == 66 ? Request.Release : (age & 1) == 0 ? Request.Award : Request.None, request);
    }
}
