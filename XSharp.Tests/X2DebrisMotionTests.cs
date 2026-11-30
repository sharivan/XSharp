using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DebrisMotionTests
{
    [Theory]
    [InlineData("scriver-fragments-gap.csv", 1628)]
    [InlineData("aclanda-fragments-gap.csv", 1021)]
    public void FragmentDrawRequestsMatchNativeSlotParityAndCompletedCamera(string fixture, int expectedCount)
    {
        var visibility = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "fragment-visibility-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .ToDictionary(row => (row[0], row[1]), row => row[3] != 0);
        var flights = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", fixture))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).GroupBy(row => row[0]);
        int count = 0;
        foreach (var flight in flights)
        {
            var rows = flight.ToArray();
            var initial = rows[0];
            var rng = new RNG((ushort) initial[3]);
            var motion = new X2DebrisMotion();
            motion.Initialize(new Vector(FixedSingle.FromSubpixels(initial[6]), FixedSingle.FromSubpixels(initial[7])), (byte) initial[15], rng.NextValue);
            for (int index = 0; index < rows.Length; index++)
            {
                var row = rows[index];
                if (index != 0)
                    Assert.True(motion.Step(row[4], row[5]));
                bool drawn = index != 0 && motion.RequestsDraw((ushort) row[2], row[4], row[5]);
                Assert.True(drawn == visibility[(row[1], row[2])], $"{fixture}, frame {row[1]}, slot {row[2]:X4}: draw request differs.");
                count++;
            }
        }
        Assert.Equal(expectedCount, count);
    }

    [Fact]
    public void FragmentRemovalAt612UsesTheCompletedCameraBeforeMovingOrChangingSlotFractions()
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "scriver-fragments-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == 3).ToArray();
        var initial = rows[0];
        var rng = new RNG((ushort) initial[3]);
        var motion = new X2DebrisMotion();
        motion.Initialize(new Vector(FixedSingle.FromSubpixels(initial[6]), FixedSingle.FromSubpixels(initial[7])), (byte) initial[15], rng.NextValue);
        foreach (var row in rows.Skip(1))
            Assert.True(motion.Step(row[4], row[5]));
        Assert.Equal(611, rows[^1][1]);
        Assert.Equal(new Vector(5457, 74), motion.Origin);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(motion);
        stream.Position = 0;
        var oldCamera = (X2DebrisMotion) serializer.ReadObject();
        Assert.True(oldCamera.Step(5518, 0));
        Assert.False(motion.Step(5522, 0));
        Assert.Equal(new Vector(5457, 74), motion.Origin);
        Assert.NotEqual(motion.Origin, oldCamera.Origin);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(18)]
    [InlineData(19)]
    [InlineData(20)]
    [InlineData(21)]
    [InlineData(22)]
    [InlineData(23)]
    [InlineData(24)]
    public void NativeFragmentInitializationAndFlightMatchWithoutFurtherRandomDraws(int caseId)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "scriver-fragments-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == caseId).ToArray();
        var initial = rows[0];
        var rng = new RNG((ushort) initial[3]);
        int draws = 0;
        var motion = new X2DebrisMotion();
        motion.Initialize(new Vector(FixedSingle.FromSubpixels(initial[6]), FixedSingle.FromSubpixels(initial[7])),
            (byte) initial[15], () => { draws++; return rng.NextValue(); });
        for (int index = 0; index < rows.Length; index++)
        {
            var row = rows[index];
            if (index != 0)
                Assert.True(motion.Step(row[4], row[5]));
            int[] actual = [(motion.Origin.X.RawValue >> 8) & 0xFFFFFF, (motion.Origin.Y.RawValue >> 8) & 0xFFFFFF, motion.VelocityX, motion.VelocityY,
                motion.Counter, motion.Animation.Remaining, motion.Animation.Flags, motion.Animation.Frame, motion.Animation.ScriptAddress];
            Assert.True(row[6..15].SequenceEqual(actual),
                $"Fragment case {caseId}, frame {row[1]}: expected {string.Join(',', row[6..15])}, got {string.Join(',', actual)}.");
        }
        Assert.Equal(2, draws);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    public void AclandaFragmentsMatchNativeInitializationAndEveryFlightUpdate(int caseId)
    {
        Verify("aclanda-fragments-gap.csv", caseId);
    }

    private static void Verify(string fixture, int caseId)
    {
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", fixture))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).Where(row => row[0] == caseId).ToArray();
        var initial = rows[0];
        var rng = new RNG((ushort) initial[3]);
        int draws = 0;
        var motion = new X2DebrisMotion();
        motion.Initialize(new Vector(FixedSingle.FromSubpixels(initial[6]), FixedSingle.FromSubpixels(initial[7])),
            (byte) initial[15], () => { draws++; return rng.NextValue(); });
        for (int index = 0; index < rows.Length; index++)
        {
            var row = rows[index];
            if (index != 0)
                Assert.True(motion.Step(row[4], row[5]));
            int[] actual = [(motion.Origin.X.RawValue >> 8) & 0xFFFFFF, (motion.Origin.Y.RawValue >> 8) & 0xFFFFFF, motion.VelocityX, motion.VelocityY,
                motion.Counter, motion.Animation.Remaining, motion.Animation.Flags, motion.Animation.Frame, motion.Animation.ScriptAddress];
            Assert.True(row[6..15].SequenceEqual(actual),
                $"{fixture} case {caseId}, frame {row[1]}: expected {string.Join(',', row[6..15])}, got {string.Join(',', actual)}.");
        }
        Assert.Equal(2, draws);
    }

    [Fact]
    public void NativeFragmentStateRestoresWithoutRedrawingItsLaunchVelocity()
    {
        var motion = new X2DebrisMotion();
        var rng = new RNG();
        motion.Initialize((1000, 100), 8, rng.NextValue);
        for (int index = 0; index < 12; index++)
            motion.Step(900, 0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(motion);
        stream.Position = 0;
        var restored = (X2DebrisMotion) serializer.ReadObject();
        for (int index = 0; index < 20; index++)
        {
            Assert.Equal(motion.Step(900, 0), restored.Step(900, 0));
            Assert.Equal(motion.Origin, restored.Origin);
            Assert.Equal(motion.VelocityY, restored.VelocityY);
            Assert.Equal(motion.Animation.Remaining, restored.Animation.Remaining);
        }
    }
}
