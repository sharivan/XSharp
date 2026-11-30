using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void FiringSmokeMatchesEveryNativeStationaryAnimationDrawAndCleanupUpdate()
    {
        var lives = Read("trails").GroupBy(r => r["life"]).ToArray();
        int records = 0, draws = 0;
        foreach (var life in lives)
        {
            var rows = life.ToArray();
            var first = rows[0];
            var effect = new CannonDriverTrailMotion((FixedSingle.FromSubpixels(first["x"]), FixedSingle.FromSubpixels(first["y"])));
            for (int i = 0; i < rows.Length; i++)
            {
                var row = rows[i];
                if (i > 0)
                {
                    Assert.Equal(rows[i - 1]["frame"] + 1, row["frame"]);
                    effect.Advance();
                }
                int[] want = [row["mode"], row["x"], row["y"], row["remaining"], row["flags"], row["pose"] & 127, row["anim"], row["drawRequest"]];
                int[] actual = [effect.Routine,effect.Origin.X.RawValue>>8,effect.Origin.Y.RawValue>>8,effect.Animation.Remaining,
                    effect.Animation.Flags,effect.Animation.Frame,effect.Animation.ScriptAddress,effect.RequestsDraw?1:0];
                Assert.True(want.SequenceEqual(actual), $"Firing smoke {life.Key}, frame {row["frame"]}: expected [{string.Join(',', want)}], actual [{string.Join(',', actual)}]");
                Assert.False(effect.Finished);
                if (effect.RequestsDraw)
                    draws++;
                records++;
            }
            Assert.Equal(23, rows.Length);
            var cleanup = Assert.Single(Read("trail-cleanup"), r => r["life"] == life.Key);
            Assert.Equal(first["slot"], cleanup["slot"]);
            Assert.Equal(rows[^1]["frame"] + 1, cleanup["frame"]);
            effect.Advance();
            Assert.True(effect.Finished);
            Assert.False(effect.RequestsDraw);
        }
        Assert.Equal(3, lives.Length);
        Assert.Equal(69, records);
        Assert.Equal(63, draws);
    }
}
