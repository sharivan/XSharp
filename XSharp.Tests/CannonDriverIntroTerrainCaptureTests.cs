using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class CannonDriverNativeCaptureTests
{
    [Fact]
    public void TerrainBranchesMatchNativeControlledTileReturnsWithoutWritingActorState()
    {
        var inputs = Read("intro-terrain-inputs");
        var probes = Read("intro-terrain-probes").GroupBy(r => r["trial"]).ToDictionary(g => g.Key, g => g.ToArray());
        var results = Read("intro-terrain-results").ToDictionary(r => r["trial"]);
        int queried = 0, forced = 0;
        foreach (var input in inputs)
        {
            int trial = input["trial"];
            var queue = new Queue<Dictionary<string, int>>(probes[trial]);
            var result = CannonDriverIntroTerrain.Resolve((input["previousX"], input["previousY"]),
                (FixedSingle.FromSubpixels(input["x"]), FixedSingle.FromSubpixels(input["y"])),
                unchecked((short) input["upward"]), (input["flags"] & 64) != 0, input["airborne"] != 0, p =>
                {
                    Assert.NotEmpty(queue);
                    var probe = queue.Dequeue();
                    queried++;
                    Assert.Equal(probe["x"], p.X.Floor());
                    Assert.Equal(probe["y"], p.Y.Floor());
                    Assert.Equal(0, probe["originalTerrain"]);
                    if (probe["terrain"] != probe["originalTerrain"])
                        forced++;
                    return (byte) probe["terrain"];
                });
            Assert.Empty(queue);
            var expected = results[trial];
            Assert.Equal(expected["x"], result.Origin.X.RawValue >> 8);
            Assert.Equal(expected["y"], result.Origin.Y.RawValue >> 8);
            Assert.Equal(expected["contact"], result.Contact);
        }
        Assert.Equal(12, inputs.Length);
        Assert.Equal(12, results.Count);
        Assert.Equal(Read("intro-terrain-probes").Length, queried);
        Assert.Equal(13, forced);
    }
}
