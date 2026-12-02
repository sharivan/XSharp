using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1TerrainDebrisTests
{
    private static string Root => Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
    private static IEnumerable<string[]> Rows(int stage, string name)
    {
        return File.ReadLines(Path.Combine(Root, $"x1-terrain-stage{stage}-{name}.csv")).Skip(1).Select(line => line.Split(','));
    }

    private static int N(string[] row, int index)
    {
        return int.Parse(row[index], CultureInfo.InvariantCulture);
    }

    private static Vector V(int x, int y)
    {
        return new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
    }

    [Fact]
    public void CapturesRetainTheirSourceFingerprint()
    {
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root, "x1-terrain-debris-capture.json")));
        foreach (var file in receipt.RootElement.GetProperty("files").EnumerateObject())
            Assert.Equal(file.Value.GetString(), Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(Root, file.Name)))));
    }

    [Theory]
    [InlineData(1, 937)]
    [InlineData(2, 842)]
    public void EveryCapturedDebrisUpdateMatchesTheNativeMotionAnimationAndSlotFlicker(int stage, int expected)
    {
        var births = Rows(stage, "terrain-debris-births").ToDictionary(row => (row[0], row[2]));
        int count = 0;
        foreach (var group in Rows(stage, "terrain-debris").GroupBy(row => (row[0], row[5])))
        {
            var birth = births[group.Key];
            var control = new X1TerrainDebrisControl();
            control.Initialize(stage, (byte) N(birth, 4), (N(birth, 3) - 0x1928) / 32, V(N(birth, 5), N(birth, 6)), (short) N(birth, 7), (short) N(birth, 8));
            bool initial = true;
            foreach (var row in group)
            {
                if (!initial)
                    control.Advance(N(row, 22), N(row, 23));
                initial = false;
                Assert.True(control.Alive, $"stage{stage}/{row[0]}/{row[1]}/birth{row[5]}");
                Assert.Equal(V(N(row, 15), N(row, 16)), control.Origin);
                Assert.Equal(V(N(row, 17), -N(row, 18)), control.Velocity);
                Assert.Equal((byte) N(row, 7), control.Parity);
                Assert.Equal((byte) N(row, 8), control.Tick);
                Assert.Equal((byte) N(row, 9), control.Sheet);
                Assert.Equal((byte) (N(row, 10) & 127), control.Image);
                Assert.Equal((byte) N(row, 11), control.Remaining);
                Assert.Equal((ushort) N(row, 12), control.Script);
                Assert.Equal((byte) N(row, 13), control.Flags);
                Assert.True((N(row, 14) != 0) == control.Visible, $"visibility stage{stage}/{row[0]}/step{row[1]}/birth{row[5]} native={row[14]} tick={row[8]} parity={row[7]} position={control.Origin} camera={row[22]},{row[23]}");
                count++;
            }
        }
        Assert.Equal(expected, count);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void EachNativeAllocationConsumesExactlyThreeRngStepsWithOriginalOffsetsAndVelocities(int stage)
    {
        foreach (var grouping in Rows(stage, "terrain-debris-spawns").GroupBy(row => (row[0], row[1])))
        {
            var births = Rows(stage, "terrain-debris-births").Where(row => row[0] == grouping.Key.Item1 && row[1] == grouping.Key.Item2).ToArray();
            int index = 0;
            foreach (var row in grouping)
            {
                var rng = new RNG((ushort) N(row, 7));
                for (int i = 0; i < N(row, 9); i++)
                {
                    var emission = X1TerrainDebrisControl.Emit(stage, N(row, 3) != 0, N(row, 4) != 0, (N(row, 5), N(row, 6)), rng.NextValue);
                    var birth = births[index++];
                    Assert.Equal((byte) N(birth, 4), emission.Variant);
                    // The original allocator overwrites integer coordinates but
                    // intentionally keeps recycled slot fractions.
                    Assert.Equal(N(birth, 5) >> 8, emission.Origin.X.Floor());
                    Assert.Equal(N(birth, 6) >> 8, emission.Origin.Y.Floor());
                    Assert.Equal((short) N(birth, 7), emission.Vx);
                    Assert.Equal((short) N(birth, 8), emission.Vy);
                }
                Assert.Equal((ushort) N(row, 8), rng.Value);
            }
            Assert.Equal(births.Length, index);
        }
    }

    [Fact]
    public void RetirementPrecedesMotionAndSaveResumeKeepsTheNativeFractionsAndParity()
    {
        var control = new X1TerrainDebrisControl();
        control.Initialize(1, 0, 1, (-64, 100.5), -256, 1280);
        control.Advance(0, 0);
        Assert.True(control.Alive);
        Assert.Equal(-65, control.Origin.X.Floor());
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(control);
        bytes.Position = 0;
        var clone = (X1TerrainDebrisControl) serializer.ReadObject();
        control.Advance(0, 0);
        clone.Advance(0, 0);
        Assert.False(control.Alive);
        Assert.False(clone.Alive);
        Assert.Equal(control.Origin, clone.Origin);
        Assert.Equal(control.Velocity, clone.Velocity);
        Assert.Equal(control.Tick, clone.Tick);
        Assert.Throws<ArgumentException>(() => control.Initialize(1, 0x2E, 0, (0, 0), 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => control.Initialize(1, 0, 31, (0, 0), 0, 0));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void HeadImpactKeepsItsExistingPoseAndVerticalShakeMatchesEveryCapturedTick(int stage)
    {
        var rows = Rows(stage, "armor-terrain").Where(row => row[0] == "helmet").ToArray();
        var shake = new XSharp.Engine.Players.X1HeadImpactShakeControl();
        shake.Begin();
        for (int step = 9; step <= 23; step++)
        {
            shake.Advance();
            var row = rows[step];
            Assert.Equal(N(row, 24), shake.Snapshot.Remaining);
            Assert.Equal(N(row, 29) != 0, shake.Snapshot.Phase);
            Assert.Equal(N(row, 22) - N(rows[8], 22), shake.OffsetY);
            if (step <= 11)
                for (int column = 16; column <= 20; column++)
                    Assert.Equal(rows[8][column], row[column]);
            var clone = new XSharp.Engine.Players.X1HeadImpactShakeControl();
            clone.Restore(shake.Snapshot);
            shake = clone;
        }
        Assert.Equal(default, shake.Snapshot);
    }
}
