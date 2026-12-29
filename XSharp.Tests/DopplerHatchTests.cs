using System.Security.Cryptography;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using static XSharp.Bosses.X3.DopplerHatchControl;

namespace XSharp.Tests;

public sealed class DopplerHatchTests
{
    [Theory]
    [InlineData(-19, 0, false)]
    [InlineData(-18, 0, true)]
    [InlineData(18, 0, true)]
    [InlineData(19, 0, false)]
    [InlineData(0, -27, false)]
    [InlineData(0, -26, true)]
    [InlineData(0, 28, true)]
    [InlineData(0, 29, false)]
    public void BothPlayerAndHatchMustPublishAnInclusiveBox(int x, int y, bool hit)
    {
        Vector at = (1911, 2760);
        // $06:B404 is centered one pixel above the player.
        var player = new Box(at + (x + 0.75, y - 0.25), (-6, -14), (6, 14));
        Assert.Equal(hit, Touches(at, player));
        Assert.False(Touches(default, Box.EMPTY_BOX));
    }

    private sealed class HatchBank : FactAttribute
    {
        public HatchBank()
        {
            if (!typeof(DopplerHatchTests).Assembly.GetManifestResourceNames().Contains("Objects/X3/DopplerHatch.bin"))
                Skip = "Requires the optional X3 stage object bank.";
        }
    }

    [HatchBank]
    public void TheFinalDoorWaitsForCameraEqualityAndTheLastClosedPoseBeforeRestoring()
    {
        using var bank = typeof(DopplerHatchTests).Assembly.GetManifestResourceStream("Objects/X3/DopplerHatch.bin")!;
        bank.Seek(-ScriptLength, SeekOrigin.End);
        var bytes = new byte[ScriptLength];
        bank.ReadExactly(bytes);
        int Read(int address, bool single)
        {
            int i = address - Scripts;
            return single ? bytes[i] : bytes[i] | bytes[i + 1] << 8;
        }
        Simulate(Read);
    }

    [Fact]
    public void HostsWithoutThePrivateBankStillTraverseTheRoom() => Simulate(null);

    private static void Simulate(Func<int, bool, int>? read)
    {
        var panel = new DopplerHatchControl();
        Assert.Equal(Signal.None, panel.Advance(true, 2688, false, read));
        Assert.Equal(Signal.Lock, panel.Advance(true, 2688, false, read));
        Assert.Equal(Signal.RequestCamera, panel.Advance(false, 2688, false, read));
        FixedSingle y = 2776.75;
        Assert.True(panel.Held);
        for (int i = 0; i < 64; i++)
        {
            int from = i switch { 0 => 2688, 1 => 2686, 2 => 2684, 3 => 2681, _ => 2686 - 2 * i };
            var signal = panel.Advance(false, from, false, read);
            Assert.Equal(i == 63 ? Signal.Close : Signal.Move, signal);
            y += Step;
            Assert.False(panel.Submitted);
        }
        Assert.Equal((FixedSingle)2728.75, y);
        Assert.Equal(Stage.Closing, panel.Phase);
        using var state = new MemoryStream();
        for (int i = 0; i <= 82; i++)
        {
            if (i > 0)
                Assert.Equal(i == 82 ? Signal.Patch : Signal.None, panel.Advance(false, Top, false, read));
            Assert.Equal(read != null && i is > 0 and < 82, panel.Submitted);
            Assert.Equal(i < 82, panel.Held);
            Assert.Equal(i == 82, panel.Closed);
            state.Write([(byte)panel.Phase, (byte)panel.Flags, (byte)panel.Remaining, (byte)panel.Image]);
        }
        if (read != null)
        {
            // $01:DE1E, all $1518 mode/flags/count/image tuples, including
            // the non-submitted first and last visits of the closing stage.
            Assert.Equal("DBCB8499359D880EA8772F6A8F8FE9BD4600B902BC2269BA819DF168CCEA91C8",
                Convert.ToHexString(SHA256.HashData(state.ToArray())));
        }
        for (int i = 0; i < 4; i++) Assert.Equal(Signal.None, panel.Advance(false, Top, false, read));
        Assert.Equal(Signal.Release, panel.Advance(false, Top, true, read));
        Assert.Equal(Signal.None, panel.Advance(false, Top, true, read));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(-1)]
    public void AOnePixelMissKeepsTheTravelStateEvenAfterCrossing(int delta)
    {
        var panel = new DopplerHatchControl();
        panel.Advance(false, 0, false, null);
        panel.Advance(true, 0, false, null);
        panel.Advance(false, 0, false, null);
        for (int i = 0; i < 90; i++)
            Assert.Equal(Signal.Move, panel.Advance(false, Top + delta, false, null));
        Assert.Equal(Signal.Close, panel.Advance(false, Top, false, null));
    }
}
