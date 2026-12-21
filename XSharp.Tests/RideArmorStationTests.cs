using System.Linq;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using Xunit;

namespace XSharp.Tests;

public class RideArmorStationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void MovieShakeKeepsStationClosedAcrossZeroDisplacement(int axis)
    {
        var shake = new XSharp.Engine.X3MovieShake();
        var ram = new byte[8192];
        ram[0x1E89 + axis] = 4;
        ram[0x1E92 + axis] = 3;
        ram[0x1E8E + axis] = ram[0x1E90 + axis] = 1;
        shake.Restore(axis, ram);
        Assert.True(shake.CameraShakeActive);
        shake.AdvancePulse();
        Assert.Equal(XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR, shake.CameraShakeOffset);
        Assert.True(shake.CameraShakeActive);
        shake.AdvancePulse();
        Assert.NotEqual(XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR, shake.CameraShakeOffset);
        ram[0x1E89 + axis] = 0;
        shake.Restore(axis, ram);
        Assert.False(shake.CameraShakeActive);
    }

    [Fact]
    public void NavigationSkipsMissingModulesAndStopsAtEdges()
    {
        for (int mask = 1; mask < 16; mask += 2)
        {
            var owned = (RideArmorModels)mask;
            var rows = new[] { RideArmorModels.Chimera, RideArmorModels.Kangaroo,
                RideArmorModels.Hawk, RideArmorModels.Frog }.Where(bit => (owned & bit) != 0).ToArray();
            for (int i = 0; i < rows.Length; i++)
            {
                Assert.Equal(rows[i == 0 ? i : i - 1], RideArmorStation.Navigate(rows[i], owned, false));
                Assert.Equal(rows[i + 1 == rows.Length ? i : i + 1], RideArmorStation.Navigate(rows[i], owned, true));
            }
        }
    }
}
