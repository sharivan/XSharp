using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed.Physics;
using Xunit;

namespace XSharp.Physics.Tests;

public sealed class ObliqueLaunchTests
{
    [Fact]
    public void QuantizedOverloadMatchesFiftyNativeBallisticResults()
    {
        using var fixture = System.Text.Json.JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "aclanda-ballistic-aim.json")));
        short[] directions = fixture.RootElement.GetProperty("coefficients").EnumerateArray().Select(value => value.GetInt16()).ToArray();
        var cases = fixture.RootElement.GetProperty("cases");
        Assert.Equal(50, cases.GetArrayLength());
        foreach (var row in cases.EnumerateArray())
        {
            var velocity = MovementUtil.GetObliqueLaunchVelocity(
                new Vector(row.GetProperty("source_x").GetInt32(), row.GetProperty("source_y").GetInt32()),
                new Vector(row.GetProperty("target_x").GetInt32(), row.GetProperty("target_y").GetInt32()),
                FixedSingle.FromSubpixels(row.GetProperty("speed").GetInt32()), 0.25, directions);
            Assert.True(velocity.X == FixedSingle.FromSubpixels(row.GetProperty("vx").GetInt32()) &&
                velocity.Y == -FixedSingle.FromSubpixels(row.GetProperty("vy").GetInt32()),
                $"Native ballistic case {row.GetProperty("case").GetInt32()}: VX={velocity.X.RawValue >> 8}, VY={velocity.Y.RawValue >> 8}.");
        }
    }

    [Theory]
    [InlineData(120, 0)]
    [InlineData(-120, 0)]
    [InlineData(80, -20)]
    [InlineData(-80, 40)]
    public void ExistingDigLabourStyleOverloadRetainsItsAnalyticTrajectory(int dx, int dy)
    {
        Vector origin = (20, -12), target = origin + new Vector(dx, dy);
        Assert.True(MovementUtil.GetObliqueLaunchVelocity(origin, target, 6, 0.25, out var velocity));
        double vx = velocity.X, vy = velocity.Y;
        double time = dx / vx;
        Assert.True(time > 0);
        Assert.InRange(System.Math.Abs(vx * vx + vy * vy - 36), 0, 0.001);
        Assert.InRange(System.Math.Abs(vy * time + 0.125 * time * time - dy), 0, 0.02);
    }

    [Fact]
    public void ExistingOverloadKeepsItsVerticalAndUnreachableFallbacks()
    {
        Assert.True(MovementUtil.GetObliqueLaunchVelocity((20, 30), (20, 10), 6, 0.25, out var vertical));
        Assert.Equal(new Vector(0, -6), vertical);
        Assert.False(MovementUtil.GetObliqueLaunchVelocity((0, 0), (1000, 0), 6, 0.25, out var fallback));
        Assert.True(fallback.X > 0 && fallback.Y < 0);
    }

    [Fact]
    public void QuantizedOverloadRejectsInvalidTablesAndUnrepresentableDynamics()
    {
        var coefficients = new short[130];
        Assert.Throws<ArgumentException>(() => MovementUtil.GetObliqueLaunchVelocity((0, 0), (10, 10), 5.5, 0.25, new short[129]));
        coefficients[3] = -1;
        Assert.Throws<ArgumentOutOfRangeException>(() => MovementUtil.GetObliqueLaunchVelocity((0, 0), (10, 10), 5.5, 0.25, coefficients));
        coefficients[3] = 0;
        Assert.Throws<ArgumentOutOfRangeException>(() => MovementUtil.GetObliqueLaunchVelocity((0, 0), (10, 10), 0, 0.25, coefficients));
        Assert.Throws<ArgumentOutOfRangeException>(() => MovementUtil.GetObliqueLaunchVelocity((0, 0), (10, 10), 5.5, 0, coefficients));
    }
}
