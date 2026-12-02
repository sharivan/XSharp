using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperSplashMotionTests
{
    [Fact]
    public void InitializationAdvancesTheNativeEntryFrameImmediately()
    {
        var splash = new AmenhopperSplashMotion((408, 655.59375));
        int draws = 0;
        splash.Advance(7, () => { draws++; return true; });
        Assert.Equal(1, splash.Mode);
        Assert.Equal(3, splash.Animation.Remaining);
        Assert.Equal(0, splash.Animation.Frame);
        Assert.Equal(7, splash.Offset);
        Assert.Equal((FixedSingle) 655.59375, splash.Origin.Y);
        Assert.Equal(1, draws);
    }

    [Fact]
    public void LastAnimationMarkerClearsOffsetAndRemovesWithoutDrawing()
    {
        var splash = new AmenhopperSplashMotion((408, 656));
        int draws = 0, updates = 0;
        while (!splash.Finished && updates < 100)
        {
            splash.Advance(19, () => { draws++; return true; });
            updates++;
        }
        Assert.Equal(42, updates);
        Assert.Equal(41, draws);
        Assert.Equal(0, splash.Offset);
        Assert.Equal(128, splash.Animation.Flags);
        Assert.False(splash.RequestsDraw);
        splash.Advance(5, () => throw new InvalidOperationException("Finished effect drew again."));
        Assert.Equal(0, splash.Offset);
    }

    [Fact]
    public void WaterScrollingChangesDrawOffsetWithoutMovingTheWorldOrigin()
    {
        var splash = new AmenhopperSplashMotion((408, 656));
        foreach (byte offset in new byte[] { 0, 255, 17, 1 })
        {
            splash.Advance(offset, () => true);
            Assert.Equal(offset, splash.Offset);
            Assert.Equal((FixedSingle) 656, splash.Origin.Y);
        }
    }

    [Fact]
    public void FailedDrawWindowRemovesImmediatelyWithTheCurrentOffset()
    {
        var splash = new AmenhopperSplashMotion((408, 656));
        splash.Advance(13, () => false);
        Assert.True(splash.Finished);
        Assert.False(splash.RequestsDraw);
        Assert.Equal(13, splash.Offset);
    }

    [Fact]
    public void SerializedContinuationPreservesOffsetAnimationAndTermination()
    {
        var first = new AmenhopperSplashMotion((408, 655.59375));
        for (int i = 0; i < 19; i++)
            first.Advance(7, () => true);
        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(first);
        buffer.Position = 0;
        var second = (AmenhopperSplashMotion) serializer.ReadObject();
        for (int i = 0; i < 25; i++)
        {
            first.Advance((byte) i, () => true);
            second.Advance((byte) i, () => true);
            Assert.Equal((first.Origin, first.Mode, first.Offset, first.RequestsDraw, first.Finished),
                (second.Origin, second.Mode, second.Offset, second.RequestsDraw, second.Finished));
            Assert.Equal((first.Animation.ScriptAddress, first.Animation.Remaining, first.Animation.Frame, first.Animation.Flags),
                (second.Animation.ScriptAddress, second.Animation.Remaining, second.Animation.Frame, second.Animation.Flags));
        }
    }

    [Fact]
    public void EveryControlledNativeSplashUpdateMatchesIncludingItsRemoval()
    {
        var inputs = Read("splash-inputs");
        var outputs = Read("splashes").ToDictionary(r => (r["frame"], r["slot"]));
        var cleanup = Read("splash-cleanup").ToDictionary(r => (r["frame"], r["slot"]));
        int starts = 0, draws = 0, removals = 0;
        AmenhopperSplashMotion? model = null;
        foreach (var input in inputs)
        {
            if (input["mode"] == 0)
            {
                model = new((FixedSingle.FromSubpixels(input["x"]), FixedSingle.FromSubpixels(input["y"])));
                starts++;
            }
            Assert.NotNull(model);
            Assert.Equal(1, input["subtype"]);
            if (input["mode"] != 0)
                Compare(input, model);
            var key = (input["frame"], input["slot"]);
            bool removes = cleanup.TryGetValue(key, out var final);
            model.Advance((byte) input["water"], () => true);
            Compare(removes ? final! : outputs[key], model);
            Assert.Equal(removes, model.Finished);
            Assert.Equal(!removes, model.RequestsDraw);
            if (removes)
                removals++;
            else
                draws++;
        }
        Assert.Equal(2, starts);
        Assert.Equal(84, inputs.Length);
        Assert.Equal(82, draws);
        Assert.Equal(2, removals);
        Assert.Empty(Read("splash-cues"));
    }

    private static Dictionary<string, int>[] Read(string part)
    {
        var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, $"Fixtures/Enemies/amenhopper-water-{part}.csv"));
        var header = lines[0].Split(',');
        return lines.Skip(1).Where(s => s.Length > 0)
            .Select(s => s.Split(',').Select((v, i) => (header[i], int.Parse(v))).ToDictionary(x => x.Item1, x => x.Item2)).ToArray();
    }
    private static void Compare(Dictionary<string, int> row, AmenhopperSplashMotion splash)
    {
        Assert.Equal(new[] { row["mode"], row["x"], row["y"], row["offset"], row["anim"], row["remaining"], row["pose"], row["flags"] },
            new[]{(int)splash.Mode,splash.Origin.X.RawValue>>8,splash.Origin.Y.RawValue>>8,splash.Offset,
                splash.Animation.ScriptAddress,splash.Animation.Remaining,splash.Animation.Frame,splash.Animation.Flags});
    }
}
