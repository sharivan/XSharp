using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverAmbientMotionTests
{
    [Fact]
    public void UpwardSmokeKeepsFractionsAndMovesEvenOnTheUpdateWhichReachesItsEndFlag()
    {
        var smoke = new CannonDriverAmbientMotion((100.5, 200.25));
        Assert.Equal(3, smoke.Animation.Frame);
        Assert.False(smoke.RequestsDraw);
        for (int i = 1; i <= 24; i++)
        {
            smoke.Advance();
            Assert.Equal(new Vector(100.5, 200.25 - i * 1.5), smoke.Origin);
            Assert.True(smoke.RequestsDraw);
            Assert.False(smoke.Finished);
        }
        Assert.Equal(31, smoke.Animation.Frame);
        Assert.Equal(128, smoke.Animation.Flags);
        smoke.Advance();
        Assert.True(smoke.Finished);
        Assert.False(smoke.RequestsDraw);
        Assert.Equal(new Vector(100.5, 164.25), smoke.Origin);
    }
}

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void EveryNativeAmbientPositionAnimationDrawAndRemovalMatchesTheIndependentMotion()
    {
        int records = 0, draws = 0;
        var lives = Read("ambient").GroupBy(r => r["life"]).ToArray();
        foreach (var life in lives)
        {
            var rows = life.ToArray();
            var first = rows[0];
            var smoke = new CannonDriverAmbientMotion((XSharp.Math.Fixed.FixedSingle.FromSubpixels(first["x"]), XSharp.Math.Fixed.FixedSingle.FromSubpixels(first["y"])));
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                if (i > 0)
                {
                    Assert.Equal(rows[i - 1]["frame"] + 1, row["frame"]);
                    smoke.Advance();
                }
                int[] expected = [row["x"], row["y"], row["remaining"], row["flags"], row["pose"] & 127, row["anim"], row["drawRequest"]];
                int[] actual = [smoke.Origin.X.RawValue >> 8, smoke.Origin.Y.RawValue >> 8, smoke.Animation.Remaining, smoke.Animation.Flags, smoke.Animation.Frame, smoke.Animation.ScriptAddress, smoke.RequestsDraw ? 1 : 0];
                Assert.True(expected.SequenceEqual(actual), $"Ambient{life.Key}, native frame{row["frame"]}: [{string.Join(',', expected)}] != [{string.Join(',', actual)}]");
                Assert.Equal(1, row["mode"]);
                Assert.Equal(16, row["state"]);
                Assert.Equal(0, row["vx"]);
                Assert.Equal(384, row["upward"]);
                Assert.False(smoke.Finished);
                records++;
                if (smoke.RequestsDraw)
                    draws++;
            }
            var cleanup = Assert.Single(Read("ambient-cleanup"), r => r["life"] == life.Key);
            Assert.Equal(rows[^1]["frame"] + 1, cleanup["frame"]);
            smoke.Advance();
            Assert.True(smoke.Finished);
            Assert.False(smoke.RequestsDraw);
        }
        Assert.Equal(108, lives.Length);
        Assert.Equal(2700, records);
        Assert.Equal(2592, draws);
    }
}
