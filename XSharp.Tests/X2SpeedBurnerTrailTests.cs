using XSharp.Gameplay.X2;
using XSharp.Serialization;
using System.Text.Json;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SpeedBurnerTrailTests
{
    [Fact]
    public void EveryCapturedNativeTrailUpdateMatchesCoordinatesVelocitiesTimerAndImage()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "SpeedBurner", "native-trails.json")));
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", source.RootElement.GetProperty("romSha1").GetString());
        int updates = 0;
        foreach (var native in source.RootElement.GetProperty("trails").EnumerateArray())
        {
            var random = new Queue<ushort>(native.GetProperty("random").EnumerateArray().Select(n => n.GetUInt16()));
            Assert.Equal(5, random.Count);
            var trail = new X2SpeedBurnerTrailControl();
            trail.Begin(new(FixedSingle.FromSubpixels(native.GetProperty("x").GetInt32()),
                FixedSingle.FromSubpixels(native.GetProperty("y").GetInt32())),
                native.GetProperty("right").GetBoolean(), () => random.Dequeue());
            Assert.Empty(random);
            foreach (var update in native.GetProperty("updates").EnumerateArray())
            {
                trail.Step(update.GetProperty("frame").GetInt64(), 0, 784);
                Assert.True(trail.Alive);
                Assert.Equal(update.GetProperty("x").GetInt32(), trail.Origin.X.RawValue >> 8);
                Assert.Equal(update.GetProperty("y").GetInt32(), trail.Origin.Y.RawValue >> 8);
                Assert.Equal(update.GetProperty("vx").GetInt32(), trail.Velocity.X.RawValue >> 8);
                Assert.Equal(update.GetProperty("vy").GetInt32(), -(trail.Velocity.Y.RawValue >> 8));
                Assert.Equal(update.GetProperty("timer").GetInt32(), trail.Remaining);
                Assert.Equal(update.GetProperty("image").GetInt32(), trail.Image);
                updates++;
            }
        }
        Assert.True(updates >= 100, "The retained reference must cover many consecutive native updates.");
    }

    [Theory]
    [InlineData(false, 145)]
    [InlineData(true, -145)]
    public void InitializationConsumesFiveOrderedDrawsAndRetainsTheStaticNativeImage(bool right, int vx)
    {
        var random = new Queue<ushort>([145, 2, 31, 0, 1]);
        var trail = new X2SpeedBurnerTrailControl();
        trail.Begin((100, 100), right, () => random.Dequeue());
        Assert.Empty(random);
        Assert.Equal(5, trail.Image);
        Assert.Equal(115 * 256, trail.Origin.Y.RawValue >> 8);
        for (int step = 0; step < 12; step++)
        {
            trail.Step(step, 0, 0);
            Assert.Equal(100 * 256 + vx * (step + 1), trail.Origin.X.RawValue >> 8);
            Assert.Equal(5, trail.Image); // No C673 animation call in the dry path.
        }
    }

    [Theory]
    [InlineData(0, 6)]
    [InlineData(1, -6)]
    public void TheFourthRandomDrawSelectsTheNativeVerticalAccelerationBranch(ushort branch, int vy)
    {
        var random = new Queue<ushort>([0, 2, 16, branch, 0]);
        var trail = new X2SpeedBurnerTrailControl();
        trail.Begin((100, 100), true, () => random.Dequeue());
        trail.Step(1, 0, 0);
        Assert.Equal(vy, trail.Velocity.Y.RawValue >> 8);
        Assert.Equal(100 * 256 + vy, trail.Origin.Y.RawValue >> 8);
        Assert.True(trail.Draw);
        trail.Step(2, 0, 0);
        Assert.Equal(2 * vy, trail.Velocity.Y.RawValue >> 8);
        Assert.False(trail.Draw);
    }

    [Fact]
    public void VisibilityDoesNotRetireAnOffscreenTrailBeforeItsThirtyTwoUpdateTimer()
    {
        var trail = new X2SpeedBurnerTrailControl();
        trail.Begin((1000, 100), true, () => 0);
        for (int step = 1; step < 32; step++)
        {
            trail.Step(step, 0, 0);
            Assert.True(trail.Alive);
            Assert.False(trail.Draw);
            Assert.Equal(32 - step, trail.Remaining);
        }
        trail.Step(32, 0, 0);
        Assert.False(trail.Alive);
    }

    [Fact]
    public void SnapshotPreservesTheAccelerationBranchFractionsTimerAndImage()
    {
        var original = new X2SpeedBurnerTrailControl();
        original.Begin((100, 100), true, () => 13);
        for (int i = 0; i < 9; i++) original.Step(i, 0, 0);
        using var bytes = new MemoryStream();
        using var serializer = new BinarySerializer(bytes);
        serializer.WriteObject(original);
        bytes.Position = 0;
        var copy = (X2SpeedBurnerTrailControl)serializer.ReadObject();
        for (int i = 9; i < 35; i++)
        {
            original.Step(i, 0, 0); copy.Step(i, 0, 0);
            Assert.Equal((original.Alive, original.Draw, original.Origin, original.Velocity, original.Remaining, original.Image),
                (copy.Alive, copy.Draw, copy.Origin, copy.Velocity, copy.Remaining, copy.Image));
        }
    }
}
