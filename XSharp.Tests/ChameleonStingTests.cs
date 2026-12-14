using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ChameleonStingTests
{
    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, -1)]
    public void SpreadMirrorsTheOffsetsAndOnlyTheHorizontalVelocity(bool right, int sign)
    {
        Vector[] offsets = [new(40 * sign, -1), new(34 * sign, -15), new(34 * sign, 12)];
        for (int i = 0; i < 3; i++)
        {
            var ray = new X1ChameleonStingControl();
            ray.Begin(false, i + 1);
            Assert.Equal(offsets[i], X1ChameleonStingControl.Offset(i + 1, right));
            Assert.Equal(new Vector(6 * sign, i == 0 ? 0 : i == 1 ? -3 : 3),
                X1ChameleonStingControl.Travel(i + 1, right));
            Assert.True(ray.CanHit);
            Assert.Equal(10 + i, ray.Image);
            Assert.False(ray.Step());
        }
    }

    [Fact]
    public void EmitterStopsDamageBeforeSpawningItsRaysOnce()
    {
        var emitter = new X1ChameleonStingControl();
        emitter.Begin(false, 0);
        for (int tick = 1; tick <= 22; tick++)
        {
            Assert.Equal(tick == 20, emitter.Step());
            Assert.Equal(tick < 16, emitter.CanHit);
            Assert.Equal(tick == 22, emitter.Finished);
        }
        Assert.False(emitter.Step());
    }

    [Fact]
    public void CloakCyclesColorsAndChangesBlinkCadenceAtBothThresholds()
    {
        var cloak = new X1ChameleonStingControl();
        cloak.Begin(true, 0);
        int[] hidden = [0, 0, 0];
        for (int i = 0; i < 480; i++)
        {
            Assert.False(cloak.Finished);
            Assert.False(cloak.CanHit);
            Assert.Equal(480 - i, cloak.Remaining);
            Assert.Equal(i / 6 % 8, cloak.Palette);
            if (cloak.Hidden) hidden[i < 120 ? 0 : i < 360 ? 1 : 2]++;
            Assert.False(cloak.Step());
        }
        Assert.True(cloak.Finished);
        Assert.False(cloak.Hidden);
        Assert.Equal(new[] { 40, 120, 24 }, hidden);
    }
}
