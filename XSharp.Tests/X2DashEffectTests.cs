using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DashEffectTests
{
    [Fact]
    public void IndependentOriginalEffectFixturesKeepTheirRecordedChecksums()
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-player-effects-source.json")));
        foreach (var file in source.RootElement.GetProperty("hashes").EnumerateObject())
            Assert.Equal(file.Value.GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(
                File.ReadAllText(Path.Combine(directory, file.Name)).Replace("\r\n", "\n")))));
    }
    private static IEnumerable<int[]> Rows(string file)
    {
        return File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", file))
        .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray());
    }

    [Fact]
    public void AllNativeDashSmokeAndSparkBirthsMatchTheirIndependentInputSchedule()
    {
        var control = new X2DashEffectControl();
        int dust = 0, sparks = 0;
        foreach (var row in Rows("dash-effect-schedule-gap.csv"))
        {
            if (row[1] == 0)
            {
                Assert.Equal(0, row[11] + row[14]);
                continue;
            }
            var requests = control.Step(row[2] != 0, row[3] != 0, row[4] != 0, (byte) row[5],
                new Vector(FixedSingle.FromSubpixels(row[6]), FixedSingle.FromSubpixels(row[7])),
                new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(row[9])), true, row[10] != 0);
            Assert.True(requests.Dust == (row[11] != 0), $"Native dash smoke emission {row[0]}.");
            Assert.True(requests.Spark == (row[14] != 0), $"Native dash spark emission {row[0]}.");
            if (requests.Dust)
            {
                dust++;
                Assert.Equal((row[12], row[13]), (requests.DustOrigin.X.Floor(), requests.DustOrigin.Y.Floor()));
            }
            if (requests.Spark)
            {
                sparks++;
                Assert.Equal((row[15], row[16]), (requests.SparkOrigin.X.Floor(), requests.SparkOrigin.Y.Floor()));
            }
            if (row[0] == 74)
            {
                using var stream = new MemoryStream();
                using var serializer = new BinarySerializer(stream);
                serializer.WriteObject(control);
                stream.Position = 0;
                control = (X2DashEffectControl) serializer.ReadObject();
            }
        }
        Assert.Equal(83, dust);
        Assert.Equal(24, sparks);
    }

    [Fact]
    public void AllNativeSmokeFlightsMatchSubpixelsVelocityAndAnimationWithoutDevices()
    {
        int states = 0, cases = 0;
        foreach (var group in Rows("dash-dust-motion-gap.csv").GroupBy(row => row[0]))
        {
            var initial = group.First();
            var motion = new X2DustMotion();
            var animation = new NativeAnimation(23, 0);
            motion.Initialize(new Vector(FixedSingle.FromSubpixels(initial[3] << 8 >> 8), FixedSingle.FromSubpixels(initial[4] << 8 >> 8)));
            int index = 0;
            foreach (var row in group)
            {
                if (index++ != 0)
                {
                    Assert.False(animation.Marker);
                    animation.Advance();
                    motion.Step();
                }
                int[] actual = [(motion.Origin.X.RawValue>>8)&0xFFFFFF,(motion.Origin.Y.RawValue>>8)&0xFFFFFF,motion.VelocityY,
                    animation.Remaining,animation.Flags,animation.Frame,animation.Address];
                Assert.True(row[3..].SequenceEqual(actual), $"Native dash smoke flight {row[1]} / slot {row[2]:X4}.");
                states++;
            }
            Assert.True(animation.Marker);
            cases++;
        }
        Assert.Equal(83, cases);
        Assert.Equal(2075, states);
    }

    [Theory]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(false, false, true)]
    public void WaterAndPoolExhaustionDoNotConsumeTheSixEmissionAllowance(bool submerged, bool surface, bool exhausted)
    {
        var control = new X2DashEffectControl();
        for (int age = 1; age <= 8; age++)
            Assert.False(control.Step(age != 1, true, submerged, 0, (10, 20), (11, 20), !exhausted, surface).Dust);
        for (int index = 0; index < 7; index++)
            Assert.Equal(index < 6, control.Step(true, true, false, 0, (10, 20), (11, 20), true, false).Dust);
    }
}
