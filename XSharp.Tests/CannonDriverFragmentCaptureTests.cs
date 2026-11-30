using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Theory]
    [InlineData(0x8B)]
    [InlineData(0x8C)]
    [InlineData(0x8D)]
    [InlineData(0x8E)]
    [InlineData(0x8F)]
    [InlineData(0x90)]
    [InlineData(0x91)]
    [InlineData(0x92)]
    public void IntroductoryPiecesMatchNativeVelocityRngFlightAnimationAndSlotDrawParity(int subtype)
    {
        var rows = Read("fragments").Where(r => r["subtype"] == subtype).ToArray();
        var first = rows[0];
        var random = new RNG((ushort) first["seed"]);
        int draws = 0;
        var piece = new X2DebrisMotion();
        piece.Initialize((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])),
            (byte) subtype, () => { draws++; return random.NextValue(); });
        for (int i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            Assert.Equal(first["slot"], row["slot"]);
            if (i > 0)
            {
                Assert.Equal(rows[i - 1]["frame"] + 1, row["frame"]);
                Assert.True(piece.Step(row["cx"], row["cy"]));
            }
            int[] want = [row["x"], row["y"], row["vx"], row["vy"], row["counter"], row["remaining"], row["flags"], row["pose"] & 127, row["anim"]];
            int[] actual = [(piece.Origin.X.RawValue>>8)&0xFFFFFF,(piece.Origin.Y.RawValue>>8)&0xFFFFFF,
                unchecked((ushort)piece.VelocityX),unchecked((ushort)piece.VelocityY),piece.Counter,
                piece.Animation.Remaining,piece.Animation.Flags,piece.Animation.Frame,piece.Animation.ScriptAddress];
            Assert.True(want.SequenceEqual(actual), $"Piece {subtype:X2}, frame {row["frame"]}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
            int parity = (first["slot"] - 0x1818) & 32;
            Assert.Equal(parity, row["parity"]);
            // F134 is a phase request to D859, before its tighter OAM window.
            Assert.Equal(i == 0 ? 0 : ((piece.Counter & 1) != (parity >> 5) ? 1 : 0), row["phaseRequest"]);
        }
        Assert.Equal(2, draws);
        var cleanup = Assert.Single(Read("fragment-cleanup"), r => r["slot"] == first["slot"]);
        Assert.Equal(rows[^1]["frame"] + 1, cleanup["frame"]);
        Assert.False(piece.Step(cleanup["cx"], cleanup["cy"]));
    }
}
