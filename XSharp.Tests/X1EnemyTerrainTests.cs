using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X1EnemyTerrainTests
{
    [Fact]
    public void FullIntegerDisplacementStillTriggersSidesWhenItsLowByteIsZero()
    {
        var calls = new List<X1TerrainSample>();
        var result = X1EnemyTerrain.Resolve((512.25, 100.5), 256, 100, 0, 64, 255, false, new(-1, -4, 17, 10, 12), p => { calls.Add(p); return 0; });
        Assert.Equal(3, calls.Count(p => p.Phase == 1));
        Assert.Equal(new X1TerrainSample(1, 528, 96), calls[0]);
        Assert.Equal(3, calls.Count(p => p.Phase == 3));
        Assert.Equal((FixedSingle) 512.25, result.Origin.X);
    }

    [Fact]
    public void FractionalMovementWithoutIntegerDisplacementSkipsSideProbes()
    {
        var calls = new List<X1TerrainSample>();
        var result = X1EnemyTerrain.Resolve((512.75, 100.5), 512, 100, 0, 64, 255, false, new(-1, -4, 17, 10, 12), p => { calls.Add(p); return 0; });
        Assert.All(calls, p => Assert.Equal(3, p.Phase));
        Assert.Equal(3, calls.Count);
        Assert.Equal((FixedSingle) 512.75, result.Origin.X);
        Assert.Equal((FixedSingle) 100.5, result.Origin.Y);
    }

    [Fact]
    public void EveryGroundTerrainQueryMatchesNativeOriginsProbeOrderCodesAndContact()
    {
        var inputs = Read("service-inputs");
        var results = Read("service-results").ToDictionary(r => r["query"]);
        var probes = Read("service-tiles").GroupBy(r => r["query"]).ToDictionary(g => g.Key, g => g.ToArray());
        int samples = 0;
        foreach (var input in inputs)
        {
            Assert.Equal(0, input["playerContext"]);
            Assert.Equal(0xCB6A, input["descriptor"]);
            Assert.Equal(0x86, input["bank"]);
            var calls = new Queue<Dictionary<string, int>>(probes[input["query"]]);
            var result = X1EnemyTerrain.Resolve((FixedSingle.FromSubpixels(input["x"]), FixedSingle.FromSubpixels(input["y"])),
                (ushort) input["previousX"], (ushort) input["previousY"], unchecked((short) input["upward"]),
                64, (byte) input["airborne"],
                (input["flags"] & 64) != 0, new(-1, -4, 17, 10, 12), p =>
                {
                    Assert.NotEmpty(calls);
                    var row = calls.Dequeue();
                    samples++;
                    Assert.Equal(row["phase"], p.Phase);
                    Assert.Equal(row["x"], p.X);
                    Assert.Equal(row["y"], p.Y);
                    return (byte) row["code"];
                }, (byte) input["bottom"], (byte) input["leftRight"]);
            Assert.Empty(calls);
            var expected = results[input["query"]];
            Assert.True(new[] { expected["x"], expected["y"], expected["contact"], expected["below"], expected["airborne"] }
                .SequenceEqual(new[] { result.Origin.X.RawValue >> 8, result.Origin.Y.RawValue >> 8, result.Contact, result.Below, result.Airborne }),
                $"Native terrain query{input["query"]} at frame{input["frame"]} diverged.");
        }
        Assert.Equal(349, inputs.Length);
        Assert.Equal(2057, samples);
    }

    [Fact]
    public void AllTileBytesMatchNativeSideHeadFloorAndConveyorBranches()
    {
        var inputs = Read("branches-inputs");
        var results = Read("branches-results").ToDictionary(r => r["trial"]);
        var probes = Read("branches-probes").GroupBy(r => r["trial"]).ToDictionary(g => g.Key, g => g.ToArray());
        int samples = 0;
        foreach (var input in inputs)
        {
            var calls = new Queue<Dictionary<string, int>>(probes[input["trial"]]);
            var result = X1EnemyTerrain.Resolve((FixedSingle.FromSubpixels(input["x"]), FixedSingle.FromSubpixels(input["y"])),
                (ushort) input["previousX"], (ushort) input["previousY"], unchecked((short) input["upward"]),
                (byte) input["gravity"], (byte) input["airborne"], (input["flags"] & 64) != 0, new(-1, -4, 17, 10, 12), p =>
                {
                    Assert.NotEmpty(calls);
                    var row = calls.Dequeue();
                    samples++;
                    Assert.True(new[] { row["phase"], row["x"], row["y"] }.SequenceEqual(new[] { (int) p.Phase, p.X, p.Y }),
                        $"Trial{input["trial"]}/probe{row["ordinal"]}: expected phase{row["phase"]}({row["x"]},{row["y"]}), actual{p.Phase}({p.X},{p.Y})");
                    return (byte) row["code"];
                }, (byte) input["below"], (byte) input["side"]);
            Assert.Empty(calls);
            var expected = results[input["trial"]];
            int[] want = [expected["x"], expected["y"], expected["contact"], expected["below"], expected["side"], expected["airborne"], expected["gravity"]];
            int[] got = [result.Origin.X.RawValue >> 8, result.Origin.Y.RawValue >> 8, result.Contact, result.Below, result.Side, result.Airborne, result.Gravity];
            Assert.True(want.SequenceEqual(got), $"Trial{input["trial"]}/context{input["context"]}/phase{input["phase"]}/code{input["code"]:X2}: expected[{string.Join(',', want)}], actual[{string.Join(',', got)}]");
        }
        Assert.Equal(1792, inputs.Length);
        Assert.Equal(9190, samples);
        var groups = inputs.GroupBy(r => (r["context"], r["phase"])).ToArray();
        Assert.Equal(7, groups.Length);
        Assert.All(groups, g => Assert.Equal(Enumerable.Range(0, 256), g.Select(r => r["code"]).Order()));
    }

    [Fact]
    public void FinalProbeOffsetsRemainRelativeToTheCorrectedOrigin()
    {
        var result=X1EnemyTerrain.Resolve((100,109),100,109,-1024,0,255,false,new(0,3,13,16,13),p=>(byte)(p.Y>=128?0x13:0));
        Assert.Equal((FixedSingle)108,result.Origin.Y);Assert.Equal((sbyte)0,result.ProbeOffsetX);Assert.Equal((sbyte)19,result.ProbeOffsetY);
        Assert.Equal((FixedSingle)127,result.Origin.Y+result.ProbeOffsetY);
    }

    private static Dictionary<string, int>[] Read(string part)
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, $"Fixtures/Enemies/amenhopper-terrain-{part}.csv"));
        var header = lines[0].Split(',');
        return lines.Skip(1).Where(s => s.Length > 0)
            .Select(s => s.Split(',').Select((v, i) => (header[i], int.Parse(v))).ToDictionary(x => x.Item1, x => x.Item2)).ToArray();
    }
}
