using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1StormTornadoTests
{
    private static readonly X1ShotgunIceControl.View View = new(0, 0);
    private static readonly Lazy<NativeSpecialWeaponArt> Source = new(() =>
    {
        using var stream = typeof(X1StormTornadoTests).Assembly.GetManifestResourceStream("Weapons/X1/StormTornado.bin");
        Assert.NotNull(stream);
        return new NativeSpecialWeaponArt(stream, OriginalGame.X1, 10);
    });

    [Theory]
    [InlineData(true, 84)]
    [InlineData(false, 85)]
    public void GrowthRunsFromTheNativeScriptBeforeTheFirstEightPixelMove(bool right, int removal)
    {
        int sign = right ? 1 : -1;
        var shot = new X1StormTornadoControl();
        shot.Begin(X1StormTornadoControl.Launch((128, 112), right, false), right, false, false);
        Assert.False(shot.CanDamage);
        Assert.False(shot.Visible);
        int[] widths = [22, 27, 33, 42, 50, 58, 67, 72];
        int[] centers = [-5, -9, -17, -25, -33, -41, -50, -56];
        for (int tick = 1; tick < removal; tick++)
        {
            shot.Step(Source.Value, View, (byte)tick);
            Assert.True(shot.CanDamage);
            Assert.Equal((tick & 1) == 0, shot.Visible);
            int x = 128 + sign * (16 + 8 * System.Math.Max(0, tick-65));
            Assert.Equal(new Vector(x, 112), shot.Origin);
            Assert.Equal(new Vector(8 * sign, 0), shot.Velocity);
            Assert.Equal(tick == removal - 1 ? 4 : tick >= 65 ? 2 : 0, shot.Phase);
            int index = System.Math.Min(7, tick / 8);
            Assert.Equal(index, shot.Shape);
            Assert.Equal(2 * widths[index], shot.Hitbox.Width.Floor());
            Assert.Equal(centers[index], shot.Hitbox.Center.X.Floor());
        }
        shot.Step(Source.Value, View, (byte)removal);
        Assert.False(shot.Alive);
        Assert.False(shot.CanDamage);
        Assert.False(shot.Visible);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ChargedHalvesGrowTogetherHoldThirtyVisitsThenContract(bool lower)
    {
        var shot = new X1StormTornadoControl();
        Vector top = X1StormTornadoControl.Launch((128, 50), false, true);
        Vector origin = lower ? top + (0, 192) : top;
        Assert.Equal(new Vector(128, lower ? 146 : -46), origin);
        shot.Begin(origin, false, true, lower);
        int[] heights = [83, 66, 54, 38, 22, 100, 83, 70, 53, 36, 21];
        int[] centers = [0, 14, 27, 43, 59, -16, -32, -44, -60, -76, -91];
        int[] upperIn = [4, 3, 3, 2, 2, 1, 1, 0, 0, 0, 0, 0, 0];
        int[] lowerIn = [10, 9, 9, 8, 8, 7, 7, 6, 6, 5, 5, 5, 5];
        int[] upperOut = [6, 7, 7, 8, 8, 9, 9, 10, 10, 10, 10];
        int[] lowerOut = [0, 1, 1, 2, 2, 3, 3, 4, 4, 4, 4];
        for (int tick = 1; tick < 55; tick++)
        {
            shot.Step(Source.Value, View, (byte)tick);
            Assert.True(shot.Alive);
            Assert.Equal(origin, shot.Origin);
            Assert.Equal((tick & 1) == 0, shot.Visible);
            Assert.Equal(tick < 13 ? 0 : tick < 43 ? 2 : tick < 54 ? 4 : 6, shot.Phase);
            Assert.Equal(tick is >= 14 and <= 43 ? 43 - tick : 0, shot.Timer);
            int shape = tick <= 13 ? (lower ? lowerIn : upperIn)[tick - 1]
                : tick >= 44 ? (lower ? lowerOut : upperOut)[tick - 44] : 5;
            Assert.Equal(shape, shot.Shape);
            Assert.Equal(centers[shape], shot.Hitbox.Center.Y.Floor());
            Assert.Equal(2 * heights[shape], shot.Hitbox.Height.Floor());
        }
        shot.Step(Source.Value, View, 55);
        Assert.False(shot.Alive);
    }

    [Theory]
    [InlineData(-129, true)]
    [InlineData(-128, false)]
    [InlineData(351, false)]
    [InlineData(352, true)]
    public void TheHorizontalActorAllowsAnExtendedVerticalMargin(int y, bool retiring)
    {
        var shot = new X1StormTornadoControl();
        shot.Begin((128, y), true, false, false);
        shot.Step(Source.Value, View, 1);
        Assert.Equal(retiring, shot.Phase == 4);
    }
}
